using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ProjetoNetflix
{
  public class fnPostDatabase
  {
    private readonly ILogger<fnPostDatabase> _logger;

    public fnPostDatabase(ILogger<fnPostDatabase> logger)
    {
      _logger = logger;
    }

    [Function("movie")]
    [CosmosDBOutput("DioFlixDB", "movies", Connection = "CosmoDBConnection", CreateIfNotExists = true)]
    public async Task<object> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
      _logger.LogInformation("Recebendo dados do filme...");

      string content = await new StreamReader(req.Body).ReadToEndAsync();
      var movie = JsonConvert.DeserializeObject<MovieRequest>(content);

      // O CONSERTO ESTÁ AQUI: 
      // Atribuímos o ID manualmente para satisfazer a PartitionKey do Cosmos
      movie.id = Guid.NewGuid().ToString();

      return movie;
    }
  }
}