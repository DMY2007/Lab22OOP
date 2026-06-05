using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Lab22
{
    public partial class MainWindow : Window
    {
        private string currentFileName = "";
        private bool isChanged = false;
        private string language = "uk";

        public MainWindow()
        {
            InitializeComponent();

            cmbFontFamily.ItemsSource = Fonts.SystemFontFamilies.OrderBy(f => f.Source);
            cmbFontSize.ItemsSource = new List<double>()
            {
                8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72
            };

            cmbFontFamily.SelectedItem = new FontFamily("Segoe UI");
            cmbFontSize.Text = "14";

            rtbEditor.Focus();
            UpdateTitle();
            UpdateStatus();
        }

        private void NewWindow_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
        }

        private void Open_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Rich Text Format (*.rtf)|*.rtf|Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (dialog.ShowDialog() == true)
            {
                TextRange range = new TextRange(rtbEditor.Document.ContentStart, rtbEditor.Document.ContentEnd);

                using (FileStream stream = new FileStream(dialog.FileName, FileMode.Open))
                {
                    if (Path.GetExtension(dialog.FileName).ToLower() == ".rtf")
                    {
                        range.Load(stream, DataFormats.Rtf);
                    }
                    else
                    {
                        range.Load(stream, DataFormats.Text);
                    }
                }

                currentFileName = dialog.FileName;
                isChanged = false;
                UpdateTitle();
                UpdateStatus();
            }
        }

        private void Save_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            SaveDocument();
        }

        private void SaveDocument()
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Rich Text Format (*.rtf)|*.rtf|Text files (*.txt)|*.txt|All files (*.*)|*.*";
            dialog.DefaultExt = "rtf";

            if (currentFileName != "")
            {
                dialog.FileName = currentFileName;
            }

            if (dialog.ShowDialog() == true)
            {
                TextRange range = new TextRange(rtbEditor.Document.ContentStart, rtbEditor.Document.ContentEnd);

                using (FileStream stream = new FileStream(dialog.FileName, FileMode.Create))
                {
                    if (Path.GetExtension(dialog.FileName).ToLower() == ".rtf")
                    {
                        range.Save(stream, DataFormats.Rtf);
                    }
                    else
                    {
                        range.Save(stream, DataFormats.Text);
                    }
                }

                currentFileName = dialog.FileName;
                isChanged = false;
                UpdateTitle();
                UpdateStatus();
            }
        }

        private void InsertImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files (*.*)|*.*";

            if (dialog.ShowDialog() == true)
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(dialog.FileName);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                Image image = new Image();
                image.Source = bitmap;
                image.MaxWidth = 500;
                image.Margin = new Thickness(5);

                InlineUIContainer container = new InlineUIContainer(image, rtbEditor.CaretPosition);
                isChanged = true;
                UpdateTitle();
                UpdateStatus();
            }
        }

        private void cmbFontFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFontFamily.SelectedItem != null)
            {
                rtbEditor.Selection.ApplyPropertyValue(
                    Inline.FontFamilyProperty,
                    cmbFontFamily.SelectedItem);
            }
        }

        private void cmbFontSize_TextChanged(object sender, TextChangedEventArgs e)
        {
            double size;

            if (double.TryParse(cmbFontSize.Text.Replace(".", ","), out size))
            {
                rtbEditor.Selection.ApplyPropertyValue(Inline.FontSizeProperty, size);
            }
        }

        private void AlignLeft_Click(object sender, RoutedEventArgs e)
        {
            rtbEditor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Left);
        }

        private void AlignCenter_Click(object sender, RoutedEventArgs e)
        {
            rtbEditor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Center);
        }

        private void AlignRight_Click(object sender, RoutedEventArgs e)
        {
            rtbEditor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Right);
        }

        private void rtbEditor_SelectionChanged(object sender, RoutedEventArgs e)
        {
            object temp;

            temp = rtbEditor.Selection.GetPropertyValue(Inline.FontWeightProperty);
            btnBold.IsChecked = temp != DependencyProperty.UnsetValue && temp.Equals(FontWeights.Bold);

            temp = rtbEditor.Selection.GetPropertyValue(Inline.FontStyleProperty);
            btnItalic.IsChecked = temp != DependencyProperty.UnsetValue && temp.Equals(FontStyles.Italic);

            temp = rtbEditor.Selection.GetPropertyValue(Inline.TextDecorationsProperty);
            btnUnderline.IsChecked = temp != DependencyProperty.UnsetValue && temp.Equals(TextDecorations.Underline);

            temp = rtbEditor.Selection.GetPropertyValue(Inline.FontFamilyProperty);
            if (temp != DependencyProperty.UnsetValue)
            {
                cmbFontFamily.SelectedItem = temp;
            }

            temp = rtbEditor.Selection.GetPropertyValue(Inline.FontSizeProperty);
            if (temp != DependencyProperty.UnsetValue)
            {
                cmbFontSize.Text = temp.ToString();
            }

            UpdateStatus();
        }

        private void rtbEditor_TextChanged(object sender, TextChangedEventArgs e)
        {
            isChanged = true;
            UpdateTitle();
            UpdateStatus();
        }

        private void Ukrainian_Click(object sender, RoutedEventArgs e)
        {
            language = "uk";
            ApplyLanguage();
        }

        private void English_Click(object sender, RoutedEventArgs e)
        {
            language = "en";
            ApplyLanguage();
        }

        private void ApplyLanguage()
        {
            if (language == "uk")
            {
                menuFile.Header = "Файл";
                menuNew.Header = "Нове вікно";
                menuOpen.Header = "Відкрити";
                menuSave.Header = "Зберегти";
                menuExit.Header = "Вихід";

                menuEdit.Header = "Редагування";
                menuFormat.Header = "Формат";
                menuInsert.Header = "Вставка";
                menuImage.Header = "Зображення";
                menuLanguage.Header = "Мова";

                menuLeft.Header = "Ліворуч";
                menuCenter.Header = "По центру";
                menuRight.Header = "Праворуч";

                btnNew.Content = "Нове";
                btnOpen.Content = "Відкрити";
                btnSave.Content = "Зберегти";
                btnLeft.Content = "Ліворуч";
                btnCenter.Content = "Центр";
                btnRight.Content = "Праворуч";
                btnImage.Content = "Зображення";
            }
            else
            {
                menuFile.Header = "File";
                menuNew.Header = "New window";
                menuOpen.Header = "Open";
                menuSave.Header = "Save";
                menuExit.Header = "Exit";

                menuEdit.Header = "Edit";
                menuFormat.Header = "Format";
                menuInsert.Header = "Insert";
                menuImage.Header = "Image";
                menuLanguage.Header = "Language";

                menuLeft.Header = "Left";
                menuCenter.Header = "Center";
                menuRight.Header = "Right";

                btnNew.Content = "New";
                btnOpen.Content = "Open";
                btnSave.Content = "Save";
                btnLeft.Content = "Left";
                btnCenter.Content = "Center";
                btnRight.Content = "Right";
                btnImage.Content = "Image";
            }

            UpdateTitle();
            UpdateStatus();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void UpdateTitle()
        {
            string name;

            if (currentFileName == "")
            {
                name = "Document";
            }
            else
            {
                name = Path.GetFileName(currentFileName);
            }

            if (isChanged)
            {
                Title = "Лабораторна №22 — WPF редактор — " + name + " *";
            }
            else
            {
                Title = "Лабораторна №22 — WPF редактор — " + name;
            }
        }

        private void UpdateStatus()
        {
            TextRange range = new TextRange(rtbEditor.Document.ContentStart, rtbEditor.Document.ContentEnd);
            string text = range.Text;

            int chars = text.Length;
            int lines = text.Split('\n').Length;

            if (language == "uk")
            {
                txtStatus.Text = "Символів: " + chars + "   Рядків: " + lines;
            }
            else
            {
                txtStatus.Text = "Characters: " + chars + "   Lines: " + lines;
            }
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (isChanged)
            {
                MessageBoxResult result = MessageBox.Show(
                    "Документ було змінено. Зберегти його?",
                    "Збереження",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }

                if (result == MessageBoxResult.Yes)
                {
                    SaveDocument();
                }
            }

            base.OnClosing(e);
        }
    }
}