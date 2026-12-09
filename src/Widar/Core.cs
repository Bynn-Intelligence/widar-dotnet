using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Bynn.Widar;

/// <summary>One answer: the API's JSON as sent, or a file.</summary>
public sealed class WidarResponse
{
    public int Status { get; init; }
    public string? RequestId { get; init; }
    public string ContentType { get; init; } = "";
    /// <summary>The JSON answer; null for a file or an empty answer.</summary>
    public JsonNode? Json { get; init; }
    /// <summary>The answer's bytes exactly as sent.</summary>
    public byte[] Body { get; init; } = Array.Empty<byte>();
    /// <summary>The file's name when the answer is a file.</summary>
    public string? FileName { get; init; }
    public bool IsFile { get; init; }
    /// <summary>The answer's headers, lower-case names: a marking's ids are in widar-mark-id, widar-manifest-id and widar-timestamp-id.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; init; } = new Dictionary<string, string>();

    /// <summary>A field of the JSON answer: response["status"].</summary>
    public JsonNode? this[string key] => Json?[key];
}

/// <summary>Options of one call.</summary>
public sealed class RequestOptions
{
    /// <summary>The key that makes a write safe to repeat; one is made for every write that has none.</summary>
    public string? IdempotencyKey { get; set; }
    public Dictionary<string, string> Headers { get; } = new();
    public TimeSpan? Timeout { get; set; }
    /// <summary>A file's bytes as the call's body, sent as they are with <see cref="ContentType"/>; the parameters then go in the query. For a marking or a verification.</summary>
    public byte[]? Content { get; set; }
    /// <summary>The media type of <see cref="Content"/>, application/octet-stream when not given.</summary>
    public string? ContentType { get; set; }
}

/// <summary>The settings of a client. Every one is optional.</summary>
public sealed class WidarOptions
{
    /// <summary>The key; WIDAR_API_KEY when not given.</summary>
    public string? ApiKey { get; set; }
    /// <summary>The address; WIDAR_BASE_URL, then https://api.widar.com.</summary>
    public string? BaseUrl { get; set; }
    /// <summary>The time one attempt may take, 60 seconds by default.</summary>
    public TimeSpan? Timeout { get; set; }
    /// <summary>Attempts after the first, 2 by default.</summary>
    public int? MaxRetries { get; set; }
    public Dictionary<string, string> Headers { get; } = new();
    /// <summary>A handler of your own; redirects are never followed whatever it says.</summary>
    public HttpMessageHandler? Handler { get; set; }
}

/// <summary>The hand-written core: configuration, the request, retries and uploads.</summary>
public abstract class WidarCore
{
    public const string Version = "1.0.0";
    public const string DefaultBaseUrl = "https://api.widar.com";
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60);
    public const int DefaultMaxRetries = 2;
    private const double MaxWait = 60.0;
    private static readonly Dictionary<string, string> ContentTypes = new()
    {
        [".pdf"] = "application/pdf", [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg", [".png"] = "image/png",
        [".gif"] = "image/gif", [".webp"] = "image/webp", [".avif"] = "image/avif", [".heic"] = "image/heic",
        [".heif"] = "image/heif", [".tif"] = "image/tiff", [".tiff"] = "image/tiff", [".mp3"] = "audio/mpeg",
        [".m4a"] = "audio/mp4", [".wav"] = "audio/wav", [".flac"] = "audio/flac", [".ogg"] = "audio/ogg",
        [".mp4"] = "video/mp4", [".mov"] = "video/quicktime", [".webm"] = "video/webm", [".txt"] = "text/plain",
        [".md"] = "text/markdown", [".c2pa"] = "application/c2pa",
        [".dng"] = "image/x-adobe-dng",
        [".jxl"] = "image/jxl",
        [".svg"] = "image/svg+xml",
        [".aac"] = "audio/aac",
        [".opus"] = "audio/opus",
        [".avi"] = "video/x-msvideo",
        [".markdown"] = "text/markdown",
        [".epub"] = "application/epub+zip",
        [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        [".pptx"] = "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        [".odt"] = "application/vnd.oasis.opendocument.text",
        [".ods"] = "application/vnd.oasis.opendocument.spreadsheet",
        [".odp"] = "application/vnd.oasis.opendocument.presentation",
        [".odg"] = "application/vnd.oasis.opendocument.graphics",
        [".oxps"] = "application/oxps",
    };

    private readonly string? _apiKey;
    private readonly string _baseUrl;
    private readonly TimeSpan _timeout;
    private readonly int _maxRetries;
    private readonly Dictionary<string, string> _headers;
    private readonly HttpClient _http;

    protected WidarCore(WidarOptions? options)
    {
        var o = options ?? new WidarOptions();
        _apiKey = Blank(o.ApiKey) ?? Blank(Environment.GetEnvironmentVariable("WIDAR_API_KEY"));
        _baseUrl = CheckBaseUrl(Blank(o.BaseUrl) ?? Blank(Environment.GetEnvironmentVariable("WIDAR_BASE_URL")) ?? DefaultBaseUrl);
        _timeout = o.Timeout ?? DefaultTimeout;
        if (_timeout <= TimeSpan.Zero) throw new ArgumentException("timeout must be above 0");
        _maxRetries = o.MaxRetries ?? DefaultMaxRetries;
        if (_maxRetries < 0) throw new ArgumentException("maxRetries must be 0 or more");
        _headers = new Dictionary<string, string>(o.Headers);
        var handler = o.Handler ?? new SocketsHttpHandler { AllowAutoRedirect = false };
        if (handler is SocketsHttpHandler sh) sh.AllowAutoRedirect = false;
        else if (handler is HttpClientHandler ch) ch.AllowAutoRedirect = false;
        else throw new ArgumentException("the handler must be a SocketsHttpHandler or an HttpClientHandler, so redirects can be refused");
        _http = new HttpClient(handler) { Timeout = System.Threading.Timeout.InfiniteTimeSpan };
    }

    private static string? Blank(string? s) => string.IsNullOrEmpty(s) ? null : s;

    private static bool IsLoopback(string host) => host is "localhost" or "127.0.0.1" or "::1" or "[::1]";

    /// <summary>What stands in for an address that cannot be read, so cannot be cut.</summary>
    internal const string Withheld = "[address withheld]";

    // An address's scheme, authority and path, at its start.
    private static readonly Regex Address = new(@"\A([A-Za-z][A-Za-z0-9+.-]*)://([^/?#]*)([^?#]*)", RegexOptions.CultureInvariant);

    // A character no address holds: a space or a control character, a quote, a backslash (an escape in quoted text), and the others RFC 3986 leaves out.
    private static readonly Regex Unreadable = new(@"[\x00-\x20\x7f""<>\\^`{|}]", RegexOptions.CultureInvariant);

    private static readonly Regex UserInfo = new(@"\A[A-Za-z0-9._~%!$&'()*+,;=:-]*\z", RegexOptions.CultureInvariant);
    private static readonly Regex Host = new(@"\A(?:\[[A-Za-z0-9:._~%-]*\]|[A-Za-z0-9._~%!$&'()*+,;=-]*)(?::[0-9]*)?\z", RegexOptions.CultureInvariant);
    private static readonly Regex PathChars = new(@"\A[A-Za-z0-9._~%!$&'()*+,;=:@/-]*\z", RegexOptions.CultureInvariant);

    // An address in an error's text: one already withheld; one in double quotes, read whole, escapes and all; one with a user,
    // read to its last @ before its path, spaces and all; or one written as it is, up to a space, a quote or an angle bracket.
    private static readonly Regex UrlInText = new(
        @"[A-Za-z][A-Za-z0-9+.-]*://\[address withheld\]"
        + @"|""[A-Za-z][A-Za-z0-9+.-]*://(?:[^""\\]|\\.)*"""
        + @"|[A-Za-z][A-Za-z0-9+.-]*://[^/?#""'<>\r\n]*@[^\s""'<>]*"
        + @"|[A-Za-z][A-Za-z0-9+.-]*://[^\s""'<>]*",
        RegexOptions.CultureInvariant);

    /// <summary>One address cut to its scheme, host and path: never its user, query or fragment. An address that does not read as one (a space, a control character or a second @ in it, a host or path no address has) is withheld but for its scheme, since what in it is a user or a query cannot be told.</summary>
    internal static string RedactUrl(string raw)
    {
        var m = Address.Match(raw ?? "");
        if (!m.Success) return Withheld;
        var scheme = m.Groups[1].Value;
        var authority = m.Groups[2].Value;
        var cut = scheme + "://" + Withheld;
        if (Unreadable.IsMatch(raw!)) return cut;
        var at = authority.LastIndexOf('@');
        if (at >= 0)
        {
            if (!UserInfo.IsMatch(authority[..at])) return cut;
            authority = authority[(at + 1)..];
        }
        if (!Host.IsMatch(authority) || !PathChars.IsMatch(m.Groups[3].Value)) return cut;
        return scheme + "://" + authority + m.Groups[3].Value;
    }

    /// <summary>The text with every address in it cut as <see cref="RedactUrl"/> cuts it: a signed address's query (its signature), fragment and user never reach an error.</summary>
    internal static string RedactUrls(string text) =>
        UrlInText.Replace(text, m => m.Value.StartsWith('"') ? "\"" + RedactUrl(m.Value[1..^1]) + "\"" : RedactUrl(m.Value));

    internal static string CheckBaseUrl(string raw)
    {
        if (!Uri.TryCreate(raw, UriKind.Absolute, out var u)) throw new ArgumentException($"baseUrl is not an address: {RedactUrl(raw)}");
        if (u.Scheme == "https" || (u.Scheme == "http" && IsLoopback(u.Host))) return raw.TrimEnd('/');
        throw new ArgumentException($"baseUrl must be https (http only on this machine), got {RedactUrl(raw)}");
    }

    private static string Segment(string v) => Uri.EscapeDataString(v);

    private static string QueryValue(object? v) => v switch
    {
        bool b => b ? "true" : "false",
        string s => s,
        JsonElement e => e.ValueKind switch
        {
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.String => e.GetString() ?? "",
            JsonValueKind.Array => string.Join(",", e.EnumerateArray().Select(x => QueryValue(x))),
            _ => e.GetRawText(),
        },
        JsonNode n => QueryValue(JsonSerializer.Deserialize<JsonElement>(n.ToJsonString())),
        System.Collections.IDictionary d => JsonSerializer.Serialize(d),
        System.Collections.IEnumerable list => string.Join(",", list.Cast<object?>().Select(QueryValue)),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => v?.ToString() ?? "",
    };

    private static bool IsNull(object? v) => v is null || (v is JsonElement e && e.ValueKind == JsonValueKind.Null);

    /// <summary>Calls one operation of the API by its id, "systems.get".</summary>
    public async Task<WidarResponse> RequestAsync(string operation, IReadOnlyList<string>? path = null, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (!Operations.All.TryGetValue(operation, out var op)) throw new ArgumentException($"no operation {operation}");
        path ??= Array.Empty<string>();
        if (path.Count != op.PathParams.Length) throw new ArgumentException($"{operation} takes {op.PathParams.Length} path parameters, got {path.Count}");
        var o = options ?? new RequestOptions();
        var read = op.Method is "GET" or "DELETE";
        if (o.Content is not null && read) throw new ArgumentException($"a {op.Method} call takes no content");
        var p = op.Path;
        for (var i = 0; i < path.Count; i++)
        {
            if (string.IsNullOrEmpty(path[i])) throw new ArgumentException($"{op.PathParams[i]} is required");
            // a dot segment is folded away by URL parsers and a slash reaches
            // another route under the same key; no id holds either
            if (path[i] == "." || path[i] == ".." || path[i].IndexOfAny(new[] { '/', '\\' }) >= 0) throw new ArgumentException($"{op.PathParams[i]} is not an id: \"{path[i]}\"");
            p = p.Replace("{" + op.PathParams[i] + "}", Segment(path[i]));
        }
        var url = new StringBuilder(_baseUrl).Append(p);
        var headers = new Dictionary<string, string> { ["User-Agent"] = $"widar-dotnet/{Version}" };
        if (_apiKey is not null) headers["Authorization"] = $"Bearer {_apiKey}";
        byte[]? body = null;
        if (read || o.Content is not null)
        {
            var pairs = (parameters ?? new Dictionary<string, object?>()).Where(kv => !IsNull(kv.Value)).Select(kv => Segment(kv.Key) + "=" + Segment(QueryValue(kv.Value))).ToList();
            if (pairs.Count > 0) url.Append('?').Append(string.Join("&", pairs));
            if (o.Content is not null)
            {
                body = o.Content;
                headers["Content-Type"] = o.ContentType ?? "application/octet-stream";
            }
        }
        else
        {
            body = JsonSerializer.SerializeToUtf8Bytes(parameters ?? new Dictionary<string, object?>());
            headers["Content-Type"] = "application/json";
        }
        if (op.Method != "GET") headers["Idempotency-Key"] = o.IdempotencyKey ?? Guid.NewGuid().ToString();
        foreach (var kv in _headers) headers[kv.Key] = kv.Value;
        foreach (var kv in o.Headers) headers[kv.Key] = kv.Value;
        var answer = await SendAsync(new HttpMethod(op.Method), url.ToString(), headers, body, o.Timeout ?? _timeout, cancellationToken).ConfigureAwait(false);
        return Parse(answer);
    }

    private sealed record Answer(int Status, HttpResponseHeaders Headers, HttpContentHeaders? ContentHeaders, byte[] Body);

    private async Task<Answer> AttemptAsync(HttpMethod method, string url, Dictionary<string, string> headers, byte[]? body, TimeSpan timeout, CancellationToken ct)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(timeout);
        using var req = new HttpRequestMessage(method, url);
        if (body is not null) req.Content = new ByteArrayContent(body);
        foreach (var kv in headers)
        {
            if (kv.Key.StartsWith("Content-", StringComparison.OrdinalIgnoreCase))
            {
                req.Content ??= new ByteArrayContent(Array.Empty<byte>());
                req.Content.Headers.Remove(kv.Key);
                req.Content.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
            }
            else
            {
                req.Headers.Remove(kv.Key);
                req.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
            }
        }
        try
        {
            using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseContentRead, cts.Token).ConfigureAwait(false);
            var data = await resp.Content.ReadAsByteArrayAsync(cts.Token).ConfigureAwait(false);
            return new Answer((int)resp.StatusCode, resp.Headers, resp.Content.Headers, data);
        }
        catch (OperationCanceledException e) when (!ct.IsCancellationRequested)
        {
            throw new APITimeoutException($"No answer within {timeout.TotalSeconds} seconds.", e);
        }
        catch (HttpRequestException e)
        {
            throw new APIConnectionException($"Could not reach the API: {RedactUrls(e.Message)}", e);
        }
    }

    private static bool ShouldRetry(Answer a)
    {
        var mark = a.Headers.TryGetValues("x-widar-should-retry", out var v) ? v.First().ToLowerInvariant() : "";
        if (mark == "true") return true;
        if (mark == "false") return false;
        return a.Status == 408 || a.Status == 429 || a.Status >= 500;
    }

    private static TimeSpan WaitOf(HttpResponseHeaders? h, int attempt)
    {
        if (h is not null)
        {
            if (h.TryGetValues("retry-after-ms", out var ms) && double.TryParse(ms.First(), NumberStyles.Float, CultureInfo.InvariantCulture, out var m))
                return TimeSpan.FromSeconds(Math.Clamp(m / 1000.0, 0, MaxWait));
            if (h.TryGetValues("retry-after", out var ra))
            {
                var raw = ra.First();
                if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var s)) return TimeSpan.FromSeconds(Math.Clamp(s, 0, MaxWait));
                if (DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var at))
                    return TimeSpan.FromSeconds(Math.Clamp((at - DateTimeOffset.UtcNow).TotalSeconds, 0, MaxWait));
            }
        }
        var b = Math.Min(0.5 * Math.Pow(2, attempt), 8);
        return TimeSpan.FromSeconds(b * (0.5 + Random.Shared.NextDouble() * 0.5));
    }

    private async Task<Answer> SendAsync(HttpMethod method, string url, Dictionary<string, string> headers, byte[]? body, TimeSpan timeout, CancellationToken ct)
    {
        for (var attempt = 0; ; attempt++)
        {
            Answer? a = null;
            WidarException failure;
            bool retry;
            try
            {
                a = await AttemptAsync(method, url, headers, body, timeout, ct).ConfigureAwait(false);
                if (a.Status is >= 200 and < 300) return a;
                failure = WidarException.FromResponse(a.Status, a.Headers, a.Body);
                retry = ShouldRetry(a);
            }
            catch (APIConnectionException e)
            {
                failure = e;
                retry = true;
            }
            if (retry && attempt < _maxRetries)
            {
                await Task.Delay(WaitOf(a?.Headers, attempt), ct).ConfigureAwait(false);
                continue;
            }
            throw failure;
        }
    }

    private static WidarResponse Parse(Answer a)
    {
        var requestId = a.Headers.TryGetValues("x-request-id", out var r) ? r.First() : null;
        var kind = (a.ContentHeaders?.ContentType?.MediaType ?? "").ToLowerInvariant();
        if (a.Status == 204 || a.Body.Length == 0) return new WidarResponse { Status = a.Status, RequestId = requestId, ContentType = kind };
        if (kind == "application/json" || kind.EndsWith("+json", StringComparison.Ordinal))
        {
            try
            {
                return new WidarResponse { Status = a.Status, RequestId = requestId, ContentType = kind, Body = a.Body, Json = JsonNode.Parse(a.Body) };
            }
            catch (JsonException e)
            {
                throw new WidarException($"The API answered {a.Status} with a body that is not JSON.", a.Status, inner: e);
            }
        }
        var disposition = a.ContentHeaders?.ContentDisposition;
        var name = disposition?.FileName?.Trim('"');
        var headers = new Dictionary<string, string>();
        foreach (var h in a.Headers) headers[h.Key.ToLowerInvariant()] = string.Join(", ", h.Value);
        if (a.ContentHeaders is not null) foreach (var h in a.ContentHeaders) headers[h.Key.ToLowerInvariant()] = string.Join(", ", h.Value);
        return new WidarResponse { Status = a.Status, RequestId = requestId, ContentType = kind == "" ? "application/octet-stream" : kind, Body = a.Body, IsFile = true, FileName = name, Headers = headers };
    }

    private static string ContentTypeOf(string path) => ContentTypes.TryGetValue(Path.GetExtension(path).ToLowerInvariant(), out var t) ? t : "application/octet-stream";

    private static async Task<byte[]> ReadAsync(string path, CancellationToken ct)
    {
        try
        {
            return await File.ReadAllBytesAsync(path, ct).ConfigureAwait(false);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new ArgumentException($"cannot read {path}: {e.Message}");
        }
    }

    /// <summary>
    /// Marks, signs and timestamps one file (markings.create): its bytes sent as they are, the
    /// parameters (system among them) in the query. Answers the marked file, its ids in
    /// <see cref="WidarResponse.Headers"/> (widar-mark-id, widar-manifest-id, widar-timestamp-id).
    /// </summary>
    public async Task<WidarResponse> MarkFileAsync(string path, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => await RequestAsync("markings.create", null, parameters, await WithFileAsync(path, options, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Verifies one file (verifications.create): its bytes sent as they are, the parameters in the query.</summary>
    public async Task<WidarResponse> VerifyFileAsync(string path, IDictionary<string, object?>? parameters = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => await RequestAsync("verifications.create", null, parameters, await WithFileAsync(path, options, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private static async Task<RequestOptions> WithFileAsync(string path, RequestOptions? options, CancellationToken ct)
    {
        var o = new RequestOptions { IdempotencyKey = options?.IdempotencyKey, Timeout = options?.Timeout, Content = await ReadAsync(path, ct).ConfigureAwait(false), ContentType = options?.ContentType ?? ContentTypeOf(path) };
        if (options is not null) foreach (var kv in options.Headers) o.Headers[kv.Key] = kv.Value;
        return o;
    }

    /// <summary>Uploads one file and answers its upload: "upload_id" to name in a marking batch (purpose document, the default), a check of a large file (verification) or a long audio or video marking (marking).</summary>
    public async Task<JsonObject> UploadFileAsync(string path, string purpose = "document", CancellationToken cancellationToken = default)
    {
        var data = await ReadAsync(path, cancellationToken).ConfigureAwait(false);
        var file = new Dictionary<string, object?>
        {
            ["file_name"] = Path.GetFileName(path),
            ["content_type"] = ContentTypeOf(path),
            ["byte_size"] = data.LongLength,
            ["checksum"] = Convert.ToBase64String(MD5.HashData(data)),
            ["sha256"] = Convert.ToBase64String(SHA256.HashData(data)),
        };
        var answer = await RequestAsync("uploads.create", null, new Dictionary<string, object?> { ["purpose"] = purpose, ["files"] = new[] { file } }, null, cancellationToken).ConfigureAwait(false);
        if (answer.Json?["uploads"]?[0] is not JsonObject upload) throw new ServerException(new WidarException.Fields("The upload answer holds no upload.", answer.Status, null, answer.RequestId, null, null, null, null));
        await PutAsync(upload, data, cancellationToken).ConfigureAwait(false);
        return upload;
    }

    private async Task PutAsync(JsonObject upload, byte[] data, CancellationToken ct)
    {
        var url = upload["url"]?.GetValue<string>() ?? "";
        if (!Uri.TryCreate(url, UriKind.Absolute, out var u) || !(u.Scheme == "https" || (u.Scheme == "http" && IsLoopback(u.Host))))
            throw new WidarException("The upload address is not https; nothing was sent.", code: "upload_failed");
        var headers = new Dictionary<string, string>();
        if (upload["headers"] is JsonObject h) foreach (var kv in h) headers[kv.Key] = kv.Value?.GetValue<string>() ?? "";
        for (var attempt = 0; ; attempt++)
        {
            Answer? a = null;
            WidarException failure;
            bool retry;
            try
            {
                a = await AttemptAsync(HttpMethod.Put, url, headers, data, _timeout, ct).ConfigureAwait(false);
                if (a.Status is >= 200 and < 300) return;
                failure = new WidarException($"The storage refused the file ({a.Status}).", a.Status, "upload_failed");
                retry = a.Status >= 500 || a.Status == 429;
            }
            catch (APIConnectionException e)
            {
                failure = new WidarException($"Could not reach the storage: {RedactUrls(e.Message)}", code: "upload_failed", inner: e);
                retry = true;
            }
            if (retry && attempt < _maxRetries)
            {
                await Task.Delay(WaitOf(a?.Headers, attempt), ct).ConfigureAwait(false);
                continue;
            }
            throw failure;
        }
    }
}

/// <summary>A group of operations, client.Systems.</summary>
public abstract class Resource
{
    private readonly WidarCore _core;

    protected Resource(WidarCore core) => _core = core;

    protected Task<WidarResponse> CallAsync(string operation, string[] path, IDictionary<string, object?>? parameters, RequestOptions? options, CancellationToken ct)
        => _core.RequestAsync(operation, path, parameters, options, ct);
}
