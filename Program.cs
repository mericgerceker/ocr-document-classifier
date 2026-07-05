using OcrDocumentClassifier.OCR;

var ocr = new TesseractOcrService();

var filePath = Path.Combine(
    AppContext.BaseDirectory,
    "Samples",
    "invoice.jpg");

string text = ocr.Read(filePath);

Console.WriteLine("OCR Çıktısı");
Console.WriteLine("----------------------");
Console.WriteLine(text);

var classifier = new DocumentClassifier();

var documentType = classifier.Classify(text);

Console.WriteLine();
Console.WriteLine($"Belge Türü : {documentType}");