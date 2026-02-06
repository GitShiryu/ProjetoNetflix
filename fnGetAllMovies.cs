using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Cosmos;

namespace ProjetoNetflix
{
    public class fnGetAllMovies
    {
        private readonly ILogger<fnGetAllMovies> _logger;
        private readonly CosmosClient _cosmosClient;

        public fnGetAllMovies(ILogger<fnGetAllMovies> logger, CosmosClient cosmosClient)
        {
            _logger = logger;
            _cosmosClient = cosmosClient;
        }

        [Function("all")]
        // O HttpTrigger está aqui! Ele aceita apenas o método "get"
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request to list all movies.");

            var container = _cosmosClient.GetContainer("DioFlixDB", "movies");
            
            // Query SQL para trazer tudo do banco
            var query = "SELECT * FROM c";
            var queryDefinition = new QueryDefinition(query);
            var resultIterator = container.GetItemQueryIterator<MovieRequest>(queryDefinition);
            
            var results = new List<MovieRequest>();
            while (resultIterator.HasMoreResults)
            {
                var response = await resultIterator.ReadNextAsync();
                results.AddRange(response.ToList());
            }

            // Retorna a lista completa para o Postman
            return new OkObjectResult(results);
        }
    }
}