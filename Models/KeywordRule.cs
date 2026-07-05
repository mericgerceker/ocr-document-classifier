namespace OcrDocumentClassifier.Models;

public class KeywordRule
{
    public string Keyword { get; init; } = string.Empty;

    public DocumentType DocumentType { get; init; }

    public int Score { get; init; }
}