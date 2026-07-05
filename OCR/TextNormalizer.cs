namespace OcrDocumentClassifier.OCR;

public static class TextNormalizer
{
    public static string Normalize(string text)
    {
        return text
            .ToLowerInvariant()
            .Replace("ı", "i")
            .Replace("0", "o")
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Trim();
    }
}