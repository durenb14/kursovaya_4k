using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using SedOffice.Models;
using SedOffice.Services;

namespace SedOffice
{
    public partial class DocumentEditorWindow : Window
    {
        private readonly DocumentItem _item;
        private string _selectedSourceFile = string.Empty;
        private bool _removeFile = false;

        public DocumentEditorWindow(DocumentItem item)
        {
            InitializeComponent();
            _item = item;

            CmbType.ItemsSource = new[] { "Договор", "Приказ", "Служебная записка", "Акт", "Счет" };
            CmbCategory.ItemsSource = new[] { "Входящий", "Исходящий", "Внутренний" };
            CmbStatus.ItemsSource = new[] { "Черновик", "На согласовании", "Утвержден", "Отклонен" };

            TxtNumber.Text = _item.Number;
            TxtTitle.Text = _item.Title;
            CmbType.SelectedItem = _item.DocType;
            CmbCategory.SelectedItem = _item.Category;
            CmbStatus.SelectedItem = _item.Status;
            DpDate.SelectedDate = _item.DateCreated;
            TxtAuthor.Text = _item.Author;
            TxtDesc.Text = _item.Description;
            TxtFilePath.Text = _item.FilePath;
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Filter = "Документы и файлы|*.pdf;*.doc;*.docx;*.xls;*.xlsx;*.txt;*.png;*.jpg|Все файлы (*.*)|*.*"
            };
            if (ofd.ShowDialog() == true)
            {
                _selectedSourceFile = ofd.FileName;
                _removeFile = false;
                TxtFilePath.Text = ofd.FileName;
            }
        }

        private void BtnClearFile_Click(object sender, RoutedEventArgs e)
        {
            _selectedSourceFile = string.Empty;
            _removeFile = true;
            TxtFilePath.Text = string.Empty;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNumber.Text) || string.IsNullOrWhiteSpace(TxtTitle.Text))
            {
                MessageBox.Show("Заполните номер и название документа!", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string number = TxtNumber.Text.Trim();
            string filePathToSave = _removeFile ? string.Empty : _item.FilePath;

            if (!string.IsNullOrWhiteSpace(_selectedSourceFile) && File.Exists(_selectedSourceFile))
            {
                filePathToSave = DocumentStorage.AttachFile(_selectedSourceFile, number);
            }

            _item.Number = number;
            _item.Title = TxtTitle.Text.Trim();
            _item.DocType = CmbType.SelectedItem?.ToString() ?? "Договор";
            _item.Category = CmbCategory.SelectedItem?.ToString() ?? "Внутренний";
            _item.Status = CmbStatus.SelectedItem?.ToString() ?? "Черновик";
            _item.DateCreated = DpDate.SelectedDate ?? DateTime.Now;
            _item.Author = TxtAuthor.Text.Trim();
            _item.Description = TxtDesc.Text.Trim();
            _item.FilePath = filePathToSave;

            DialogResult = true;
        }
    }
}
