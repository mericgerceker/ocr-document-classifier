using OcrDocumentClassifier.Models;

namespace OcrDocumentClassifier.OCR;

public class DocumentClassifier
{
    private readonly List<KeywordRule> _rules =
    [
        new()
        {
            Keyword = "fatura no",
            DocumentType = DocumentType.Invoice,
            Score = 40
        },
        new()
        {
            Keyword = "vergi no",
            DocumentType = DocumentType.Invoice,
            Score = 30
        },
        new()
        {
            Keyword = "kdv",
            DocumentType = DocumentType.Invoice,
            Score = 20
        },
        new()
        {
            Keyword = "toplam",
            DocumentType = DocumentType.Invoice,
            Score = 10
        },
        new()
        {
            Keyword = "takip no",
            DocumentType = DocumentType.CargoLabel,
            Score = 40
        },
        new()
        {
            Keyword = "gönderici",
            DocumentType = DocumentType.CargoLabel,
            Score = 30
        },
        new()
        {
            Keyword = "alıcı",
            DocumentType = DocumentType.CargoLabel,
            Score = 30
        },
        new()
        {
            Keyword = "unvan",
            DocumentType = DocumentType.BusinessCard,
            Score = 30
        },
        new()
        {
            Keyword = "linkedin.com",
            DocumentType = DocumentType.BusinessCard,
            Score = 40
        },
        new()
        {
            Keyword = "fiş no",
            DocumentType = DocumentType.MarketReceipt,
            Score = 40
        },
        new()
        {
            Keyword = "ödeme tipi",
            DocumentType = DocumentType.MarketReceipt,
            Score = 30
        },
        new()
        {
            Keyword = "nakit",
            DocumentType = DocumentType.MarketReceipt,
            Score = 20
        },
        new()
        {
            Keyword = "kredi kartı",
            DocumentType = DocumentType.MarketReceipt,
            Score = 20
        },
        new()
        {
            Keyword = "para üstü",
            DocumentType = DocumentType.MarketReceipt,
            Score = 20
        },
        new()
        {
            Keyword = "topkdv",
            DocumentType = DocumentType.MarketReceipt,
            Score = 20
        },
        new()
        {
            Keyword = "kasiyer",
            DocumentType = DocumentType.MarketReceipt,
            Score = 15
        },
        new()
        {
            Keyword = "pos",
            DocumentType = DocumentType.MarketReceipt,
            Score = 10
        }
    ];

    public DocumentType Classify(string text)
    {
        var normalizedText = TextNormalizer.Normalize(text);

        var scores = Enum
            .GetValues<DocumentType>()
            .ToDictionary(x => x, _ => 0);

        foreach (var rule in _rules)
        {
            if (normalizedText.Contains(rule.Keyword))
            {
                scores[rule.DocumentType] += rule.Score;
            }
        }

        return scores
            .Where(x => x.Key != DocumentType.Unknown)
            .OrderByDescending(x => x.Value)
            .First().Key;
    }
}