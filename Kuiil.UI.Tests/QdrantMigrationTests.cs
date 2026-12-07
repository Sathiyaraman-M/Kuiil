using System.Reflection;
using CommunityToolkit.VectorData.Qdrant;
using Kuiil.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.VectorData;
using Qdrant.Client;
using Xunit;

namespace Kuiil.UI.Tests;

public sealed class QdrantMigrationTests
{
    [Fact]
    public void ChunkRecordRetainsItsQdrantSchema()
    {
        Assert.Equal(typeof(Guid), typeof(IngestedChunk).GetProperty(nameof(IngestedChunk.Key))!.PropertyType);
        Assert.NotNull(AttributeFor<IngestedChunk, VectorStoreKeyAttribute>(nameof(IngestedChunk.Key)));
        Assert.Equal(
            new[] { nameof(IngestedChunk.DocumentId), nameof(IngestedChunk.PageNumber), nameof(IngestedChunk.Text) },
            DataProperties<IngestedChunk>());
        Assert.True(AttributeFor<IngestedChunk, VectorStoreDataAttribute>(nameof(IngestedChunk.DocumentId)).IsIndexed);

        var vector = AttributeFor<IngestedChunk, VectorStoreVectorAttribute>(nameof(IngestedChunk.Vector));
        Assert.Equal(768, vector.Dimensions);
        Assert.Equal(DistanceFunction.CosineSimilarity, vector.DistanceFunction);
    }

    [Fact]
    public void DocumentRecordRetainsItsQdrantSchema()
    {
        Assert.Equal(typeof(Guid), typeof(IngestedDocument).GetProperty(nameof(IngestedDocument.Key))!.PropertyType);
        Assert.NotNull(AttributeFor<IngestedDocument, VectorStoreKeyAttribute>(nameof(IngestedDocument.Key)));
        Assert.Equal(
            new[] { nameof(IngestedDocument.SourceId), nameof(IngestedDocument.DocumentId), nameof(IngestedDocument.DocumentVersion) },
            DataProperties<IngestedDocument>());
        Assert.True(AttributeFor<IngestedDocument, VectorStoreDataAttribute>(nameof(IngestedDocument.SourceId)).IsIndexed);

        var vector = AttributeFor<IngestedDocument, VectorStoreVectorAttribute>(nameof(IngestedDocument.Vector));
        Assert.Equal(2, vector.Dimensions);
        Assert.Equal(DistanceFunction.CosineSimilarity, vector.DistanceFunction);
    }

    [Fact]
    public void QdrantConfigurationKeepsTheExistingCollectionNames()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration["ConnectionStrings:vectordb"] = "Endpoint=http://127.0.0.1:6334";
        builder.AddQdrantClient("vectordb");
        builder.Services.AddQdrantVectorStore();

        using var host = builder.Build();
        var vectorStore = host.Services.GetRequiredService<VectorStore>();

        Assert.IsType<QdrantVectorStore>(vectorStore);
        Assert.NotNull(host.Services.GetRequiredService<QdrantClient>());
        Assert.Equal(VectorStoreCollections.Chunks, vectorStore.GetCollection<Guid, IngestedChunk>(VectorStoreCollections.Chunks).Name);
        Assert.Equal(VectorStoreCollections.Documents, vectorStore.GetCollection<Guid, IngestedDocument>(VectorStoreCollections.Documents).Name);
    }

    private static TAttribute AttributeFor<TRecord, TAttribute>(string propertyName)
        where TAttribute : Attribute =>
        typeof(TRecord).GetProperty(propertyName)!.GetCustomAttribute<TAttribute>()!;

    private static string[] DataProperties<TRecord>() =>
        typeof(TRecord).GetProperties()
            .Where(property => property.GetCustomAttribute<VectorStoreDataAttribute>() is not null)
            .Select(property => property.Name)
            .ToArray();
}
