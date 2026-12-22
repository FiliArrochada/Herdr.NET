using System.Text.Json;
using HerdrNet.Model;
using HerdrNet.Serialization;

namespace HerdrNet;

/// <summary>Opaque JSON documents the core keeps, with optimistic versions.</summary>
public sealed class DocumentsClient
{
    static readonly JsonElement Null = JsonDocument.Parse("null").RootElement.Clone();
    readonly HerdrConnection _connection;

    internal DocumentsClient(HerdrConnection connection) => _connection = connection;

    /// <summary>Reads a document; version 0 and a JSON null when never written.</summary>
    public Task<DocGetResult> GetAsync(string name, CancellationToken cancellationToken = default) =>
        GetAsync(name, on: null, cancellationToken);

    /// <summary>
    /// Reads a document on another machine (<paramref name="on"/>, as <c>machine.list</c> names it; null for
    /// this core); version 0 and a JSON null when never written there.
    /// </summary>
    public Task<DocGetResult> GetAsync(string name, string? on, CancellationToken cancellationToken = default) =>
        _connection.CallAsync(HerdrMethods.DocGet, new DocGetParams(name, on), HerdrJsonContext.Default.DocGetParams, HerdrJsonContext.Default.DocGetResult, cancellationToken);

    /// <summary>
    /// Writes a document if <paramref name="version"/> is still current; null deletes it. A stale write
    /// throws <see cref="HerdrRpcException"/> with kind <c>conflict</c>: read again, then retry.
    /// </summary>
    public Task<DocSetResult> SetAsync(string name, JsonElement? value, ulong version, CancellationToken cancellationToken = default) =>
        SetAsync(name, value, version, on: null, cancellationToken);

    /// <summary>
    /// Writes a document on another machine (<paramref name="on"/>; null for this core) if
    /// <paramref name="version"/> is still current there; as <see cref="SetAsync(string, JsonElement?, ulong, CancellationToken)"/>.
    /// </summary>
    public Task<DocSetResult> SetAsync(string name, JsonElement? value, ulong version, string? on, CancellationToken cancellationToken = default) =>
        _connection.CallAsync(HerdrMethods.DocSet, new DocSetParams(name, value ?? Null, version, on), HerdrJsonContext.Default.DocSetParams, HerdrJsonContext.Default.DocSetResult, cancellationToken);
}
