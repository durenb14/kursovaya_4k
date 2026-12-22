using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using SedOffice.Models;

namespace SedOffice.Services
{
    public static class DocumentStorage
    {
        private static readonly string BaseDir = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string FilePath = Path.Combine(BaseDir, "documents.json");
        private static readonly string AttachmentsDir = Path.Combine(BaseDir, "Attachments");

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static List<DocumentItem> Load()
        {
            if (!File.Exists(FilePath))
            {
                var demo = new List<DocumentItem>
                {
                    new DocumentItem
                    {
                        Id = 1, Number = "ДОГ-2026-01",
                        Title = "Договор поставки оборудования",
                        DocType = "Договор", Category = "Входящий",
                        Status = "Утвержден", Author = "Иванов И.И.",
                        DateCreated = DateTime.Now.AddDays(-10),
                        Description = "Поставка серверного оборудования для офиса."
                    },
                    new DocumentItem
                    {
                        Id = 2, Number = "ПР-2026-14",
                        Title = "Приказ о графике отпусков",
                        DocType = "Приказ", Category = "Внутренний",
                        Status = "На согласовании", Author = "Петрова А.С.",
                        DateCreated = DateTime.Now.AddDays(-3),
                        Description = "Утверждение графика на следующий квартал."
                    },
                    new DocumentItem
                    {
                        Id = 3, Number = "СЗ-2026-08",
                        Title = "Служебная записка о закупке ПО",
                        DocType = "Служебная записка", Category = "Внутренний",
                        Status = "Черновик", Author = "Сидоров П.К.",
                        DateCreated = DateTime.Now.AddDays(-1),
                        Description = "Обоснование продления лицензий."
                    }
                };
                Save(demo);
                return demo;
            }

            string json = File.ReadAllText(FilePath, Encoding.UTF8);
            return JsonSerializer.Deserialize<List<DocumentItem>>(json, Options)
                   ?? new List<DocumentItem>();
        }

        public static void Save(List<DocumentItem> items)
        {
            string json = JsonSerializer.Serialize(items, Options);
            File.WriteAllText(FilePath, json, Encoding.UTF8);
        }

        public static string AttachFile(string sourcePath, string docNumber)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
                return string.Empty;

            Directory.CreateDirectory(AttachmentsDir);

            string safeNum = string.Concat(docNumber.Split(Path.GetInvalidFileNameChars()));
            string origName = Path.GetFileNameWithoutExtension(sourcePath);
            string ext = Path.GetExtension(sourcePath);
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fileName = $"{safeNum}_{stamp}_{origName}{ext}";
            string destFull = Path.Combine(AttachmentsDir, fileName);

            File.Copy(sourcePath, destFull, overwrite: true);
            return Path.Combine("Attachments", fileName);
        }

        public static string ResolveAttachmentPath(string relativeOrFullPath)
        {
            if (string.IsNullOrWhiteSpace(relativeOrFullPath))
                return string.Empty;
            if (Path.IsPathRooted(relativeOrFullPath))
                return relativeOrFullPath;
            return Path.Combine(BaseDir, relativeOrFullPath);
        }

        public static void ExportToCsv(string path, IEnumerable<DocumentItem> items)
        {
            var sb = new StringBuilder();
            sb.AppendLine("ID;Номер;Название;Тип;Категория;Статус;Автор;Дата;Описание;Файл");
            foreach (var d in items)
            {
                string desc = d.Description.Replace(";", ",").Replace("\n", " ");
                sb.AppendLine($"{d.Id};{d.Number};{d.Title};{d.DocType};{d.Category};" +
                              $"{d.Status};{d.Author};{d.DateCreated:dd.MM.yyyy};{desc};{d.FilePath}");
            }
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }
    }
}
