using System;

namespace SedOffice.Models
{
    public class DocumentItem
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string DocType { get; set; } = "Договор";
        public string Category { get; set; } = "Внутренний";
        public string Status { get; set; } = "Черновик";
        public string Author { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public string Description { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;

        public string HasFileDisplay => string.IsNullOrWhiteSpace(FilePath) ? "Нет" : "Да";
    }
}
