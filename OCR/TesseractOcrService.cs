using Tesseract;

namespace OcrDocumentClassifier.OCR;

public class TesseractOcrService
{
    public string Read(string filePath)
    {
        using var engine = new TesseractEngine("./tessdata", "tur");

        using var image = Pix.LoadFromFile(filePath);

        using var page = engine.Process(image);

        return page.GetText();
    }
}