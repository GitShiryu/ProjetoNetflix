# 🎬 Gerenciador de Catálogos da Netflix com Azure Functions & Banco de Dados

![Azure Functions](https://img.shields.io/badge/Azure_Functions-0062AD?style=for-the-badge&logo=azure-functions&logoColor=white)
![Azure Cosmos DB](https://img.shields.io/badge/Azure_Cosmos_DB-444444?style=for-the-badge&logo=azure-cosmos-db&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

## 📋 Sobre o Projeto

Este projeto foi desenvolvido como parte do bootcamp da **DIO (Digital Innovation One)** com foco na certificação **Microsoft AZ-204**. 

O objetivo foi transformar um frontend estático (Clone da Netflix) em uma aplicação **Full Stack Serverless**, construindo uma API robusta e escalável na nuvem para gerenciar o catálogo de filmes.

## 🚀 Diferenciais & Personalizações

Embora o escopo original do bootcamp focasse na infraestrutura Backend (Azure Functions), tomei a iniciativa de ir além e implementar uma interface visual completa para consumir a API.

* **Integração Front-End + Back-End:** Uni o conhecimento de HTML/CSS (adquirido em cursos da Alura) com a arquitetura Serverless da DIO.
* **Consumo de API Real:** O frontend não usa dados estáticos; ele consome o JSON dinâmico vindo diretamente do Azure Cosmos DB via JavaScript (`fetch`).
* **Adaptação de Código:** Refatorei o projeto original para suportar as imagens e links providos pela minha API na nuvem.

## 🚀 Arquitetura & Tecnologias

O projeto utiliza uma arquitetura **Serverless** moderna hospedada no Microsoft Azure:

* **Azure Functions (.NET 8 Isolated):** Responsável pela lógica de negócios e APIs (CRUD).
* **Azure Cosmos DB (NoSQL):** Banco de dados distribuído para armazenamento dos metadados dos filmes.
* **Azure Storage Account:** Armazenamento de arquivos e mídias.
* **Frontend:** Interface HTML5/CSS3 consumindo a API via JavaScript.

## ⚙️ Funcionalidades Implementadas

A API possui os seguintes endpoints funcionais:

1.  **Salvar Arquivos**: Função para upload e armazenamento de mídias no Azure Storage.
2.  **Salvar no Banco (POST)**: Registra novos filmes e metadados no Cosmos DB.
3.  **Listar Catálogo (GET All)**: Retorna todos os filmes cadastrados para preencher a interface.
4.  **Filtrar Registros (GET Detail)**: Busca detalhes de um filme específico pelo ID.

## 🛡️ Segurança e Configurações

Como parte das boas práticas de desenvolvimento seguro (Cybersecurity):
* As chaves de acesso são gerenciadas via variáveis de ambiente (`local.settings.json`).
* Configuração de **CORS** para permitir a comunicação segura com o Frontend.
* Validação de dados de entrada via Modelagem de Classes (C#).

## 🛠️ Como Rodar Localmente

### Pré-requisitos
* .NET SDK 8.0
* Azure Functions Core Tools
* Azure Cosmos DB Emulator (ou conta Azure ativa)

### Passos
1.  Clone o repositório.
2.  Configure o arquivo `local.settings.json` com sua Connection String do Cosmos DB.
3.  Inicie o backend:
    ```bash
    func start
    ```
4.  Abra o arquivo `index.html` no navegador para visualizar a integração.

---
Desenvolvido por **Rômulo** durante a jornada de estudos para a certificação AZ-204 e Análise e Desenvolvimento de Sistemas.