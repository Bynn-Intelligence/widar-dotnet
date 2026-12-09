using System.Net.Http.Headers;
using System.Text.Json.Nodes;

namespace Bynn.Widar;

/// <summary>The base of every error the SDK throws. <see cref="Status"/> is null when no answer came.</summary>
public class WidarException : Exception
{
    public int? Status { get; }
    public string? Code { get; }
    public string? RequestId { get; }
    public string? DocUrl { get; }
    public JsonArray? Issues { get; }
    public JsonObject? Details { get; }
    /// <summary>The wait the API asked for, in seconds; null when none.</summary>
    public double? RetryAfter { get; }

    public WidarException(string message, int? status = null, string? code = null, string? requestId = null, string? docUrl = null,
        JsonArray? issues = null, JsonObject? details = null, double? retryAfter = null, Exception? inner = null)
        : base(message, inner)
    {
        Status = status;
        Code = code;
        RequestId = requestId;
        DocUrl = docUrl;
        Issues = issues;
        Details = details;
        RetryAfter = retryAfter;
    }

    internal sealed record Fields(string Message, int? Status, string? Code, string? RequestId, string? DocUrl, JsonArray? Issues, JsonObject? Details, double? RetryAfter);

    internal WidarException(Fields f) : this(f.Message, f.Status, f.Code, f.RequestId, f.DocUrl, f.Issues, f.Details, f.RetryAfter) { }

    internal static double? RetryAfterOf(HttpResponseHeaders h)
    {
        if (h.TryGetValues("retry-after-ms", out var ms) && double.TryParse(ms.First(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var m)) return m / 1000.0;
        if (h.TryGetValues("retry-after", out var ra) && double.TryParse(ra.First(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var s)) return s;
        return null;
    }

    internal static WidarException FromResponse(int status, HttpResponseHeaders headers, byte[] body)
    {
        string? requestId = headers.TryGetValues("x-request-id", out var r) ? r.First() : headers.TryGetValues("x-widar-request-id", out var r2) ? r2.First() : null;
        var retryAfter = RetryAfterOf(headers);
        JsonObject? err = null;
        try
        {
            if (body.Length > 0 && JsonNode.Parse(body) is JsonObject o && o["error"] is JsonObject e) err = e;
        }
        catch (System.Text.Json.JsonException) { }
        var f = err is null
            ? new Fields($"The API answered {status} with no error body.", status, null, requestId, null, null, null, retryAfter)
            : new Fields(
                err["message"] is JsonValue mv && mv.TryGetValue<string>(out var msg) ? msg : "",
                status,
                err["code"] is JsonValue cv && cv.TryGetValue<string>(out var code) ? code : null,
                requestId,
                err["doc_url"] is JsonValue dv && dv.TryGetValue<string>(out var doc) ? doc : null,
                err["issues"] as JsonArray is { } issues ? (JsonArray)issues.DeepClone() : null,
                err["details"] as JsonObject is { } details ? (JsonObject)details.DeepClone() : null,
                retryAfter);
        return status switch
        {
            400 => new BadRequestException(f),
            401 => new AuthenticationException(f),
            402 => new InsufficientCreditException(f),
            403 => new PermissionDeniedException(f),
            404 => new NotFoundException(f),
            409 => new ConflictException(f),
            413 => new RequestTooLargeException(f),
            422 => new ValidationException(f),
            429 => new RateLimitException(f),
            503 => new ServiceUnavailableException(f),
            >= 500 => new ServerException(f),
            _ => new WidarException(f),
        };
    }
}

/// <summary>400: the call is not well formed.</summary>
public sealed class BadRequestException : WidarException { internal BadRequestException(Fields f) : base(f) { } }
/// <summary>401: no key, or a key the API does not accept.</summary>
public sealed class AuthenticationException : WidarException { internal AuthenticationException(Fields f) : base(f) { } }
/// <summary>402: the workspace has nothing left to pay with.</summary>
public sealed class InsufficientCreditException : WidarException { internal InsufficientCreditException(Fields f) : base(f) { } }
/// <summary>403: the key or its workspace may not make this call.</summary>
public sealed class PermissionDeniedException : WidarException { internal PermissionDeniedException(Fields f) : base(f) { } }
/// <summary>404: no such object in this workspace and mode.</summary>
public sealed class NotFoundException : WidarException { internal NotFoundException(Fields f) : base(f) { } }
/// <summary>409: the object is not in a state that allows the call.</summary>
public sealed class ConflictException : WidarException { internal ConflictException(Fields f) : base(f) { } }
/// <summary>413: the body or the file is too large.</summary>
public sealed class RequestTooLargeException : WidarException { internal RequestTooLargeException(Fields f) : base(f) { } }
/// <summary>422: a value does not fit; Issues says which.</summary>
public sealed class ValidationException : WidarException { internal ValidationException(Fields f) : base(f) { } }
/// <summary>429: too many calls; wait RetryAfter seconds.</summary>
public sealed class RateLimitException : WidarException { internal RateLimitException(Fields f) : base(f) { } }
/// <summary>503: not now; wait RetryAfter seconds.</summary>
public sealed class ServiceUnavailableException : WidarException { internal ServiceUnavailableException(Fields f) : base(f) { } }
/// <summary>Any other 5xx.</summary>
public sealed class ServerException : WidarException { internal ServerException(Fields f) : base(f) { } }
/// <summary>The API could not be reached; no answer came.</summary>
public class APIConnectionException : WidarException { public APIConnectionException(string message, Exception? inner = null) : base(message, inner: inner) { } }
/// <summary>No answer came within the timeout.</summary>
public sealed class APITimeoutException : APIConnectionException { public APITimeoutException(string message, Exception? inner = null) : base(message, inner) { } }
