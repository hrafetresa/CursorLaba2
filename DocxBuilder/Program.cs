using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

var inputPath = Path.Combine(Directory.GetCurrentDirectory(), "REPORT_LAB2_VARIANT2.md");
var outputPath = Path.Combine(Directory.GetCurrentDirectory(), "REPORT_LAB2_VARIANT2.docx");

if (!File.Exists(inputPath))
{
    Console.WriteLine($"Markdown file not found: {inputPath}");
    return;
}

var lines = File.ReadAllLines(inputPath);

using var document = WordprocessingDocument.Create(outputPath, WordprocessingDocumentType.Document);
var mainPart = document.AddMainDocumentPart();
mainPart.Document = new Document(new Body());
var body = mainPart.Document.Body!;

foreach (var rawLine in lines)
{
    var line = rawLine.TrimEnd();
    if (string.IsNullOrWhiteSpace(line))
    {
        body.AppendChild(new Paragraph(new Run(new Text(string.Empty))));
        continue;
    }

    if (line.StartsWith("# "))
    {
        body.Append(CreateHeading(line[2..], "Heading1"));
        continue;
    }

    if (line.StartsWith("## "))
    {
        body.Append(CreateHeading(line[3..], "Heading2"));
        continue;
    }

    if (line.StartsWith("### "))
    {
        body.Append(CreateHeading(line[4..], "Heading3"));
        continue;
    }

    if (line.StartsWith("- "))
    {
        body.Append(CreateParagraph($"• {line[2..]}"));
        continue;
    }

    body.Append(CreateParagraph(line));
}

mainPart.Document.Save();
Console.WriteLine($"Created: {outputPath}");

static Paragraph CreateHeading(string text, string styleId)
{
    return new Paragraph(
        new ParagraphProperties(new ParagraphStyleId { Val = styleId }),
        new Run(new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
}

static Paragraph CreateParagraph(string text)
{
    return new Paragraph(
        new Run(new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
}
