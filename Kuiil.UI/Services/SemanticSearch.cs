using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;

namespace Kuiil.UI.Services;

public class SemanticSearch(
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    VectorStore vectorStore)
{
    public async Task<IReadOnlyList<IngestedChunk>> SearchAsync(string text, string? documentIdFilter, int maxResults)
    {
        var queryEmbedding = await embeddingGenerator.GenerateVectorAsync(text);
        var vectorCollection = vectorStore.GetCollection<Guid, IngestedChunk>(VectorStoreCollections.Chunks);

        var nearest = vectorCollection.SearchAsync(queryEmbedding, top: maxResults, new VectorSearchOptions<IngestedChunk>
        {
            Filter = documentIdFilter is { Length: > 0 } ? record => record.DocumentId == documentIdFilter : null,
        });

        var records = new List<IngestedChunk>();
        await foreach (var result in nearest)
        {
            records.Add(result.Record);
        }

        return records;
    }
}
