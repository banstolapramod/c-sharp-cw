using journalapp.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPDF.Previewer;

namespace journalapp.Services
{
    public class PdfExportService : IPdfExportService
    {
        static PdfExportService()
        {
            // QuestPDF Community License
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<string> ExportEntriesToPdfAsync(List<JournalEntry> entries, DateTime startDate, DateTime endDate)
        {
            try
            {
                var fileName = $"Journal_Export_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.pdf";
                var filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(1, QuestPDF.Infrastructure.Unit.Inch);
                        page.PageColor(QuestPDF.Helpers.Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(11).FontFamily(QuestPDF.Helpers.Fonts.Verdana));

                        page.Header().Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("My Personal Journal").FontSize(24).SemiBold().FontColor(QuestPDF.Helpers.Colors.Blue.Medium);
                                col.Item().Text($"{startDate:D} - {endDate:D}").FontSize(12).Italic();
                            });
                        });

                        page.Content().PaddingVertical(10).Column(column =>
                        {
                            column.Spacing(20);

                            foreach (var entry in entries.OrderBy(e => e.Date))
                            {
                                column.Item().BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2).PaddingBottom(10).Column(innerCol =>
                                {
                                    innerCol.Item().Row(row =>
                                    {
                                        row.RelativeItem().Text(entry.Date.ToString("D")).FontSize(14).SemiBold();
                                        row.AutoItem().Text(entry.PrimaryMood.ToString()).FontSize(10).Italic();
                                    });

                                    if (!string.IsNullOrWhiteSpace(entry.Title))
                                    {
                                        innerCol.Item().Text(entry.Title).FontSize(12).Bold();
                                    }

                                    innerCol.Item().PaddingTop(5).Text(entry.Content);

                                    if (!string.IsNullOrWhiteSpace(entry.Tags))
                                    {
                                        innerCol.Item().PaddingTop(5).Text($"Tags: {entry.Tags}").FontSize(9).FontColor(QuestPDF.Helpers.Colors.Grey.Medium);
                                    }
                                });
                            }
                        });

                        page.Footer().AlignCenter().Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                        });
                    });
                });

                document.GeneratePdf(filePath);

                return $"Exported to: {filePath}";
            }
            catch (Exception ex)
            {
                return $"Error exporting PDF: {ex.Message}";
            }
        }
    }
}
