# Azure Serverless Netflix Catalog Manager 🎬☁️

![Azure Functions](https://img.shields.io/badge/Azure_Functions-0062AD?style=for-the-badge&logo=azure-functions&logoColor=white)
![Azure Cosmos DB](https://img.shields.io/badge/Azure_Cosmos_DB-444791?style=for-the-badge&logo=azure-cosmos-db&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)
![JavaScript](https://img.shields.io/badge/javascript-%23F7DF1E.svg?style=for-the-badge&logo=javascript&logoColor=black)
![MIT License](https://img.shields.io/badge/license-MIT-green?style=for-the-badge)

---

## 🚀 Overview

A high-performance, **Full-Stack Serverless** application that transforms a static Netflix clone into a dynamic cloud-hosted catalog system. Developed as part of the **Microsoft AZ-204** certification journey at DIO, this project demonstrates proficiency in cloud architecture, database management, and full-stack integration.

> **Note:** I went beyond the course scope by refactoring the frontend to consume a real-time API hosted on Microsoft Azure instead of using static data.

---

## 🛠️ Architecture & Tech Stack

This project leverages a modern **Cloud-Native** architecture:

* **Backend:** Azure Functions (.NET 8 Isolated) handling CRUD operations and business logic.
* **Database:** Azure Cosmos DB (NoSQL) for high-availability movie metadata storage.
* **Storage:** Azure Storage Accounts for managing media files and assets.
* **Frontend:** HTML5, CSS3, and JavaScript (ES6) using the `fetch` API for dynamic data binding.
* **Development Tools:** Azurite (local storage emulation), Azure Functions Core Tools, .NET SDK 8.0.

---

## ✨ Key Features & Endpoints

- [x] **Dynamic Catalog:** Frontend consumes a dynamic JSON feed directly from Cosmos DB.
- [x] **`fnPostDatabase`**: API endpoint to register new movies and metadata.
- [x] **`fnGetAllMovies`**: High-performance retrieval of the entire catalog.
- [x] **`fnGetMovieDetail`**: Filtering logic to fetch specific movie data by ID.
- [x] **Media Upload**: Integrated function for secure file uploads to Azure Blob Storage.

---

## 🛡️ Security & Best Practices

As a **Cybersecurity student**, I implemented several security layers:
* **Credential Management:** No hardcoded keys; all connection strings are managed via Environment Variables (`local.settings.json`).
* **CORS Configuration:** Strictly defined Cross-Origin Resource Sharing to allow only authorized frontend communication.
* **Data Validation:** Strong-typed class modeling in C# to ensure data integrity and prevent malformed inputs.

---

## 🔧 Installation & Local Setup

1.  **Clone the repository:**
    ```bash
    git clone [https://github.com/GitShiryu/ProjetoNetflix.git](https://github.com/GitShiryu/ProjetoNetflix.git)
    ```
2.  **Configure Local Settings:**
    Update `local.settings.json` with your **Azure Cosmos DB** connection string.
3.  **Run the Backend:**
    ```bash
    func start
    ```
4.  **Launch the Frontend:**
    Open `index.html` in your browser.

---

## 🎓 About the Author

Developed by **Rômulo** as part of his **Analysis and Systems Development** degree and studies for the **Microsoft AZ-204 (Azure Developer Associate)** certification. This project represents the intersection of Cloud Computing, Development, and Security.

---
**Status:** 🚀 Active Development / Portfolio Piece.
