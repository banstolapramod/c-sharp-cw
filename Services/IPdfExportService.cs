using journalapp.Models;

namespace journalapp.Services
{
    public interface IPdfExportService
    {
        /// <summary>
        /// Exports entries to PDF and returns the absolute file path.
        /// </summary>
        Task<string> ExportEntriesToPdfAsync(List<JournalEntry> entries, DateTime startDate, DateTime endDate);
    }

    public class PdfExportServicePlaceholder : IPdfExportService
    {
        public Task<string> ExportEntriesToPdfAsync(List<JournalEntry> entries, DateTime startDate, DateTime endDate)
        {
            // Placeholder: implement real PDF export later.
            // Return a dummy path or message.
            return Task.FromResult("Export functionality is not yet implemented. Please integrate a PDF library.");
        }
    }
}
