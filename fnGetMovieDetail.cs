using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace ProjetoNetflix
{
    public class fnGetMovieDetail
    {
        private readonly ILogger<fnGetMovieDetail> _logger;

        public fnGetMovieDetail(ILogger<fnGetMovieDetail> logger)
        {
            _logger = logger;
        }

        [Function("fnGetMovieDetail")]
        public IActionResult Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "movie/detail/{id}")] HttpRequest req,
            [CosmosDBInput(
                databaseName: "DioFlixDB", 
                containerName: "movies",
                Connection = "CosmoDBConnection",
                Id = "{id}",
                PartitionKey = "{id}")] MovieRequest movie, // O dotnet busca o filme aqui!
                string id)
        {
            _logger.LogInformation($"C# HTTP trigger function processed a request for ID: {id}");

            if (movie == null)
            {
                return new NotFoundObjectResult("Filme não encontrado!");
            }

            // Retorna o filme exatamente como aparece no Data Explorer da Azure
            return new OkObjectResult(movie); 
        }
    }
}