using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Azure.Storage.Blobs; // Necessário para mexer com Blobs
using Azure.Storage.Blobs.Models; // Necessário para definir permissão pública

namespace fnPostDataStorage
{
    public class Function1
    {
        private readonly ILogger<Function1> _logger;

        public Function1(ILogger<Function1> logger)
        {
            _logger = logger;
        }

        [Function("dataStorage")]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
        {
            _logger.LogInformation("Processando a imagem no Storage");

            try
            {
                // 1. Validação do cabeçalho
                if (!req.Headers.TryGetValue("file-type", out var fileTypeHeader))
                {
                    return new BadRequestObjectResult("O cabeçalho 'file-type' é obrigatório");
                }

                var fileType = fileTypeHeader.ToString();

                // 2. Lendo o formulário enviado
                var form = await req.ReadFormAsync();
                var file = form.Files["file"];

                if (file == null || file.Length == 0)
                {
                    return new BadRequestObjectResult("O arquivo não foi enviado");
                }

                // 3. Conectando no Banco (Azurite Local)
                string connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
                var containerClient = new BlobContainerClient(connectionString, fileType);

                // Cria a "pasta" (container) se ela não existir
                await containerClient.CreateIfNotExistsAsync();
                
                // Define permissão pública (para podermos ver a imagem depois)
                await containerClient.SetAccessPolicyAsync(PublicAccessType.BlobContainer);

                // 4. Salvando o arquivo
                string blobName = file.FileName;
                var blob = containerClient.GetBlobClient(blobName);

                using (var stream = file.OpenReadStream())
                {
                    await blob.UploadAsync(stream, true);
                }

                _logger.LogInformation($"Arquivo {file.FileName} armazenado com sucesso");

                // 5. Retorna o link do arquivo salvo
                return new OkObjectResult(new 
                {
                    Message = "Arquivo armazenado com sucesso",
                    BlobUri = blob.Uri
                });
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult("Erro ao processar a requisição: " + ex.Message);
            }
        }
    }
}