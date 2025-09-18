var builder = WebApplication.CreateBuilder(args);

builder.AddGraphQL()
    .InitializeOnStartup()
    .AddPoCTypes();

var app = builder.Build();

app.MapGraphQL("/graphql", schemaName: null);
app.MapGraphQLSchema("/graphql/schema");

app.Run();