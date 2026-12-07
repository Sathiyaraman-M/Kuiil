using Microsoft.Extensions.VectorData;

namespace Kuiil.UI.Services;

public class IngestedChunk
{
    [VectorStoreKey]
    public required Guid Key { get; set; }

    [VectorStoreData(IsIndexed = true)]
    public required string DocumentId { get; set; }

    [VectorStoreData]
    public int PageNumber { get; set; }

    [VectorStoreData]
    public required string Text { get; set; }

    [VectorStoreVector(768, DistanceFunction = DistanceFunction.CosineSimilarity)] // 384 is the default vector size for the nomic-embed-text:latest embedding model
    public ReadOnlyMemory<float> Vector { get; set; }
}
