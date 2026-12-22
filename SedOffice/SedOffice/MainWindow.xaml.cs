using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SedOffice.Models;
using SedOffice.Services;

namespace SedOffice
{
    public partial class MainWindow : Window
    {
        private List<DocumentItem> _allDocs = new();

        public MainWindow()
        {
            InitializeComponent();
            CategoryFilter.ItemsSource = new[] { "Все", "Входящий", "Исходящий", "Внутренний" };
            CategoryFilter.SelectedIndex = 0;
            StatusFilter.ItemsSource = new[] { "Все", "Черновик", "На согласовании", "Утвержден", "Отклонен" };
            StatusFilter.SelectedIndex = 0;

            _allDocs = DocumentStorage.Load();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (DocsGrid == null || SearchBox == null) return;
            string q = SearchBox.Text.Trim().ToLower();
            string cat = CategoryFilter.SelectedItem?.ToString() ?? "Все";
            string st = StatusFilter.SelectedItem?.ToString() ?? "Все";

            var filtered = _allDocs.Where(d =>
                (string.IsNullOrEmpty(q) ||
                 d.Title.ToLower().Contains(q) ||
                 d.Number.ToLower().Contains(q) ||
                 d.Author.ToLower().Contains(q)) &&
                (cat == "Все" || d.Category == cat) &&
                (st == "Все" || d.Status == st))
                .OrderByDescending(d => d.DateCreated)
                .ToList();

            DocsGrid.ItemsSource = filtered;
            TxtTotal.Text = _allDocs.Count.ToString();
            TxtPending.Text = _allDocs.Count(d => d.Status == "На согласовании").ToString();
            TxtApproved.Text = _allDocs.Count(d => d.Status == "Утвержден").ToString();
            TxtRejected.Text = _allDocs.Count(d => d.Status == "Отклонен").ToString();
        }

        private void Filter_Changed(object sender, EventArgs e) => ApplyFilters();

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            int nextId = _allDocs.Count > 0 ? _allDocs.Max(d => d.Id) + 1 : 1;
            var item = new DocumentItem { Id = nextId, Number = $"ДОК-{DateTime.Now.Year}-{nextId:00}" };
            var win = new DocumentEditorWindow(item) { Owner = this };
            if (win.ShowDialog() == true)
            {
                _allDocs.Add(item);
                DocumentStorage.Save(_allDocs);
                ApplyFilters();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DocsGrid.SelectedItem is not DocumentItem selected)
            {
                MessageBox.Show("Выберите документ для редактирования.", "Внимание");
                return;
            }
            var win = new DocumentEditorWindow(selected) { Owner = this };
            if (win.ShowDialog() == true)
            {
                DocumentStorage.Save(_allDocs);
                ApplyFilters();
            }
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            if (DocsGrid.SelectedItem is not DocumentItem selected) return;
            string fullPath = DocumentStorage.ResolveAttachmentPath(selected.FilePath);
            if (string.IsNullOrWhiteSpace(fullPath) || !File.Exists(fullPath))
            {
                MessageBox.Show("К документу не прикреплен файл или он перемещен.", "Информация");
                return;
            }
            Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
        }


        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DocsGrid.SelectedItem is not DocumentItem selected) return;
            if (MessageBox.Show($"Удалить документ «{selected.Title}»?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _allDocs.Remove(selected);
                DocumentStorage.Save(_allDocs);
                ApplyFilters();
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog { Filter = "CSV файлы (*.csv)|*.csv", FileName = "reestr_sed.csv" };
            if (sfd.ShowDialog() == true)
            {
                DocumentStorage.ExportToCsv(sfd.FileName, _allDocs);
                MessageBox.Show("Реестр успешно экспортирован!", "Готово");
            }
        }
    }
}
