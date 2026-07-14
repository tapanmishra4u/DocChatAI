# Project 12: Enterprise AI ChatBot (Multi-Doc RAG)

## **Overview**
A sophisticated AI system capable of ingesting vast amounts of unstructured data (PDFs, Word docs, Web pages) and providing accurate answers based solely on that provided context.

## **Key Technologies**

### **1. Kernel Memory (RAG Orchestrator)**
Uses **Microsoft Kernel Memory** to handle the complex pipeline of:
- **Extraction**: Reading text from various file formats.
- **Chunking**: Breaking documents into optimal sizes for LLM context windows.
- **Embedding**: Converting text into high-dimensional vectors.
- **Indexing**: Storing vectors in a vector database for semantic retrieval.

### **2. Multi-Document Context**
Unlike basic chatbots, this system can correlate information across multiple uploaded documents. If one document mentions a project name and another mentions the budget, the AI can combine these facts to answer "What is the budget for Project X?".

### **3. Enterprise Scenarios**
- **Internal Knowledge Base**: Upload HR policies, technical manuals, and project specs to create a 24/7 expert assistant.
- **Legal/Audit**: Ingest thousands of contracts to find specific clauses or liabilities in seconds.

---
## **Endpoints**
- `POST /api/docchat/upload`: Ingests a file into the vector memory.
- `GET /api/docchat/ask`: Performs a semantic search and generates an answer.
