# Smart AI Chatbot for Enterprise Knowledge Management — Flow & Architecture

This document explains the flow and architecture of the PoC.

---

## 1. Overview

The Smart AI Chatbot aims to provide enterprise employees with quick, contextual answers by combining:

- Structured knowledge (predefined items in SQLite)
- Unstructured knowledge (PDF/Word documents stored locally, simulating Blob Storage)
- AI-generated responses using OpenAI (optional)

It demonstrates the **Retrieval-Augmented Generation (RAG)** pattern in a minimal, runnable .NET 9 Web API.

---

## 2. Architecture

```
  +------------------------+
  |   Employee / Client    |
  |  (UI or API call)     |
  +-----------+------------+
              |
              v
      +--------------------+
      |   ChatController    |
      | /api/chat/ask       |<---------------------------+
      | /api/chat/upload    |                            |
      +--------------------+                            |
              |                                       (file upload)
              v
        +-----------+                                   |
        | RagService|                                   |
        +-----------+                                   |
           /    \                                      |
 Structured /      \ Unstructured                     |
 Lookup      Index / Search                             |
   |           |                                       |
   v           v                                       |
+------+    +-----------------+                         |
|SQL   |    | LocalBlobStorage|                         |
|DB    |    +-----------------+                         |
+------+    | PdfDocumentProc |                         |
            +-----------------+                         |
                      |                                   |
                      v                                   |
             +-----------------+                         |
             |  OpenAiService  | ------------------------+
             +-----------------+
```

**Layers & Responsibilities:**

- **Controller Layer:** Receives HTTP requests (`/ask`, `/upload`) and calls `RagService`.
- **Service Layer (`RagService`):** Implements RAG logic:
  1. Check structured knowledge.
  2. If not found, search unstructured document chunks.
  3. Embed & rank chunks using OpenAI embeddings.
  4. Generate AI answer (or fallback simple response).
- **Repositories:** `KnowledgeRepository` handles SQLite data.
- **Document Storage & Processing:** `LocalBlobStorage` saves files; `PdfDocumentProcessor` extracts text chunks.
- **OpenAI Service:** Optionally generates embeddings and answers; falls back to naive summaries if API key not set.

---

## 3. Flow of a Query (`/api/chat/ask`)

1. Employee sends POST request:
   ```json
   {
     "question": "What are the leave policies?",
     "userRole": "HR"
   }
   ```
2. `ChatController` calls `RagService.AskAsync(question, userRole)`
3. `RagService` first tries **structured lookup**:
   - Maps question to key (`leave_policy`) and searches SQLite.
   - If found and role matches, returns structured content.
4. If structured knowledge not found:
   - Ensure **document chunks are indexed** in memory.
   - Query is embedded via `OpenAiService.EmbedAsync`.
   - Compute cosine similarity with document embeddings.
   - Select top-N relevant chunks.
   - Generate final answer using `OpenAiService.GenerateAnswerAsync` (or fallback).
5. Returns the answer to the client.

---

## 4. Flow of Document Upload (`/api/chat/upload`)

1. Employee/Admin uploads a PDF/Word file.
2. `ChatController` calls `RagService.UploadAndIndexAsync(stream, filename)`
3. `RagService`:
   - Saves file to `LocalBlobStorage`
   - Records metadata in `KnowledgeRepository` (SQLite `DocumentRecords`)
   - Processes the document via `PdfDocumentProcessor` to extract chunks
   - Embeds chunks using `OpenAiService` and adds to in-memory vector store
4. Document is now searchable in RAG queries.

---

## 5. Key Components

| Component | Purpose |
|-----------|---------|
| `ChatController` | Receives HTTP requests and triggers RAG logic |
| `RagService` | Core orchestration: structured lookup + unstructured search + AI generation |
| `KnowledgeRepository` | SQLite storage for structured knowledge and document records |
| `LocalBlobStorage` | Simulates Azure Blob storage locally for document files |
| `PdfDocumentProcessor` | Extracts text chunks from PDF documents |
| `OpenAiService` | Generates embeddings and answers (or fallback summary) |
| `In-memory Vector Store` | Stores document embeddings for fast similarity search |

---

## 6. Security & Access Control

- RBAC logic is simplified for this PoC.
- We have used JWT token and role based access.
- Only Admin can upload the files 

---

## 7. Extensibility

- **Azure Swap:** Replace `LocalBlobStorage` with `AzureBlobStorage`, SQLite with Azure SQL.
- **Embeddings/AI:** Swap `OpenAiService` with Azure OpenAI endpoints.
- **Chunking:** Improve document chunking with overlaps for better RAG performance.
- **Logging & Monitoring:** Integrate with App Insights.

---

## 8. Quick Demo Steps

1. Run project: `dotnet run`
2. Login :
  ```curl
    curl -X 'POST' \
    'https://localhost:7025/login' \
    -H 'accept: */*' \
    -H 'Content-Type: application/json' \
    -d '{
    "userName": "admin",
    "password": "admin123"
  }'
  ```
3. Upload a PDF:
   ```curl
   curl -X 'POST' \
    'https://localhost:7025/api/Chat/ask' \
    -H 'accept: */*' \
    -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9' \
    -H 'Content-Type: application/json' \
    -d '{
    "question": "total leaves",
    "userRole": "admin"}'
   ```
<img width="1455" height="642" alt="image" src="https://github.com/user-attachments/assets/be7c0e16-7119-4c25-9d65-fc4616eebf1d" />

   
4. Ask a question:
   ```curl
    curl -X 'POST' \
    'https://localhost:7025/api/Chat/upload' \
    -H 'accept: */*' \
    -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5G4' \
    -H 'Content-Type: multipart/form-data' \
    -F 'File=@sample.pdf;type=application/pdf'
   ```
  <img width="731" height="267" alt="image" src="https://github.com/user-attachments/assets/06437a43-0562-42b4-9a76-78421c0b6e97" />

   
  <img width="1415" height="602" alt="image" src="https://github.com/user-attachments/assets/99ae4092-fbd8-478c-87bc-4f1c25cdaafe" />

   
5. Observe response. If `OPENAI_API_KEY` set, AI summary returned; otherwise simple fallback.

### Please Note : default Id and Passwords -> admin : admin123, user : user123, hr : hr123 #


