# OCR Document Classifier

A sample .NET project demonstrating OCR-based document classification using **Tesseract**, **text normalization**, and **rule-based scoring**.

This project shows how to classify uploaded documents such as invoices, receipts, business cards, and cargo labels without using AI or machine learning models.

## Features

* OCR with Tesseract
* Turkish language support (`tur.traineddata`)
* Text normalization
* Rule-based keyword matching
* Score-based document classification
* Simple and extensible architecture

## Supported Document Types

* Invoice
* Receipt
* Business Card
* Cargo Label

## Technologies

* .NET
* C#
* Tesseract OCR

## Project Structure

```text
OcrDocumentClassifier
│
├── Samples
│   ├── invoice.jpg
│   ├── receipt.jpg
│   ├── business-card.jpg
│   └── cargo-label.jpg
│
├── tessdata
│   └── tur.traineddata
│
├── Models
├── Services
└── Program.cs
```

## Getting Started

1. Clone the repository.
2. Install the required NuGet package.

```bash
dotnet add package Tesseract
```

3. Download the Turkish language model (`tur.traineddata`) and place it under the `tessdata` folder.
4. Run the project.

## Workflow

```text
Document
    │
    ▼
OCR (Tesseract)
    │
    ▼
Text Normalization
    │
    ▼
Score-Based Classification
    │
    ▼
Document Type
```

## Blog Series

This repository accompanies the Medium article:

**[.NET OCR-Based Document Classification — Part 1: Rule-Based Approach](https://medium.com/@mericgerceker/net-ile-ocr-tabanl%C4%B1-dok%C3%BCman-s%C4%B1n%C4%B1fland%C4%B1rma-b%C3%B6l%C3%BCm-1-kural-tabanl%C4%B1-yakla%C5%9F%C4%B1m-070a5e118804)**

The next part will cover **LLM-powered document classification** using the same architecture.
