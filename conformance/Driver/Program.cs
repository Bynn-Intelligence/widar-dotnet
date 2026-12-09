// The conformance driver: one case a line in, one result a line out. Run by
// the conformance suite's runner/run.py; it calls the generated methods
// themselves through Dispatch.g.cs.
using System.Text.Json;
using System.Text.Json.Nodes;
using Bynn.Widar;

static object? Plain(JsonNode? n) => n is null ? null : JsonSerializer.Deserialize<JsonElement>(n.ToJsonString());

static WidarClient MakeClient(JsonObject c)
{
    var o = new WidarOptions();
    if (c["api_key"] is JsonValue k) o.ApiKey = k.GetValue<string>();
    if (c["base_url"] is JsonValue u) o.BaseUrl = u.GetValue<string>();
    if (c["timeout"] is JsonValue t) o.Timeout = TimeSpan.FromSeconds(t.GetValue<double>());
    if (c["max_retries"] is JsonValue m) o.MaxRetries = m.GetValue<int>();
    if (c["headers"] is JsonObject h) foreach (var kv in h) o.Headers[kv.Key] = kv.Value!.GetValue<string>();
    return new WidarClient(o);
}

static JsonObject Encode(WidarResponse r) => r.IsFile
    ? new JsonObject { ["kind"] = "binary", ["base64"] = Convert.ToBase64String(r.Body), ["content_type"] = r.ContentType, ["file_name"] = r.FileName, ["headers"] = new JsonObject(r.Headers.Select(kv => KeyValuePair.Create(kv.Key, (JsonNode?)JsonValue.Create(kv.Value)))) }
    : new JsonObject { ["kind"] = "json", ["value"] = r.Json?.DeepClone() };

static async Task<JsonObject> Run(JsonObject c)
{
    var client = MakeClient(c["client"] as JsonObject ?? new JsonObject());
    if (c["helper"] is JsonObject h)
    {
        var path = h["path"]!.GetValue<string>();
        switch (h["name"]!.GetValue<string>())
        {
            case "upload_file":
                return new JsonObject { ["kind"] = "json", ["value"] = (await client.UploadFileAsync(path, h["purpose"]?.GetValue<string>() ?? "document")).DeepClone() };
            case "mark_file":
                return Encode(await client.MarkFileAsync(path, (h["params"] as JsonObject)?.ToDictionary(kv => kv.Key, kv => Plain(kv.Value))));
            case "verify_file":
                return Encode(await client.VerifyFileAsync(path, (h["params"] as JsonObject)?.ToDictionary(kv => kv.Key, kv => Plain(kv.Value))));
        }
        throw new ArgumentException("unknown helper");
    }
    var call = (JsonObject)c["call"]!;
    var op = call["operation"]!.GetValue<string>();
    var p = (call["path"] as JsonArray)?.Select(x => x!.GetValue<string>()).ToArray() ?? Array.Empty<string>();
    var parameters = (call["params"] as JsonObject)?.ToDictionary(kv => kv.Key, kv => Plain(kv.Value));
    var repeat = call["repeat"]?.GetValue<int>() ?? 1;
    WidarResponse? r = null;
    for (var i = 0; i < repeat; i++)
    {
        var o = new RequestOptions();
        if (call["options"] is JsonObject opts)
        {
            if (opts["idempotency_key"] is JsonValue key) o.IdempotencyKey = key.GetValue<string>();
            if (opts["headers"] is JsonObject hs) foreach (var kv in hs) o.Headers[kv.Key] = kv.Value!.GetValue<string>();
            if (opts["content_file"] is JsonValue cf)
            {
                o.Content = await File.ReadAllBytesAsync(cf.GetValue<string>());
                o.ContentType = opts["content_type"]?.GetValue<string>();
            }
        }
        r = await Dispatch.Call(client, op, p, parameters, o);
    }
    return Encode(r!);
}

string? line;
while ((line = Console.ReadLine()) is not null)
{
    var c = (JsonObject)JsonNode.Parse(line)!;
    JsonObject output;
    try
    {
        output = await Run(c);
        output["ok"] = true;
    }
    catch (WidarException e)
    {
        var name = e.GetType().Name;
        if (name.EndsWith("Exception")) name = name[..^"Exception".Length] + "Error";
        if (name == "WidarError") name = "WidarError";
        output = new JsonObject
        {
            ["ok"] = false,
            ["error"] = new JsonObject
            {
                ["class"] = name, ["is_base"] = true, ["status"] = e.Status, ["code"] = e.Code, ["message"] = e.Message,
                ["request_id"] = e.RequestId, ["doc_url"] = e.DocUrl, ["retry_after"] = e.RetryAfter,
                ["issues"] = e.Issues?.DeepClone(), ["details"] = e.Details?.DeepClone(),
            },
        };
    }
    catch (ArgumentException e)
    {
        output = new JsonObject { ["ok"] = false, ["error"] = new JsonObject { ["class"] = "ArgumentError", ["message"] = e.Message } };
    }
    output["id"] = c["id"]?.DeepClone();
    Console.Out.WriteLine(output.ToJsonString());
    Console.Out.Flush();
}
