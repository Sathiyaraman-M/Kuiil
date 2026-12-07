var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("kuiil-postgres")
    .WithImageTag("17.6")
    .WithDataVolume("kuiil-postgres-data")
    .AddDatabase("kuiil", "kuiil");

var booksApi = builder.AddProject<Projects.Kuiil_Books>("kuiil-books")
    .WithReference(postgres)
    .WaitFor(postgres);

var vectorDB = builder.AddQdrant("vectordb")
    .WithDataVolume("kuiil-vectordb-data");

builder.AddProject<Projects.Kuiil_UI>("kuiil-ui")
    .WithReference(vectorDB)
    .WithReference(booksApi)
    .WaitFor(vectorDB)
    .WaitFor(booksApi);

await builder.Build().RunAsync();
