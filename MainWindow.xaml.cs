//using BarcodeLib;
//using PdfSharp;
//using PdfSharp.Drawing;
//using PdfSharp.Pdf;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Windows;
//using System.Windows.Controls;
//using System.Windows.Media;
//using System.Windows.Media.Imaging;

//namespace SRIMEALCARD
//{
//    public class CardData
//    {
//        public string EmployeeName { get; set; }
//        public string DisplayNumber { get; set; }
//        public string BarcodeNumber { get; set; }
//        public bool IsTemporary { get; set; }
//    }

//    public partial class MainWindow : Window
//    {
//        private List<CardData> _cardsToPrint = new List<CardData>();
//        Barcode barcodeGen = new Barcode();

//        public MainWindow(string user)
//        {
//            // Fix encoding for PDFSharp
//            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
//            InitializeComponent();
//            UpdatePreview();
//        }

//        private void Rb_Checked(object sender, RoutedEventArgs e)
//        {
//            // Safety check: wait until UI is ready
//            if (cardBackground == null || txtEmpNumber == null) return;

//            if (rbTemp.IsChecked == true)
//            {
//                // 1. Change Color to Yellow
//                cardBackground.Color = (Color)ColorConverter.ConvertFromString("#FFFACD");
//                txtHint.Visibility = Visibility.Visible;

//                // 2. Logic: Auto-Add "T"
//                if (!txtEmpNumber.Text.StartsWith("T", StringComparison.OrdinalIgnoreCase))
//                {
//                    txtEmpNumber.Text = "T" + txtEmpNumber.Text;
//                    txtEmpNumber.CaretIndex = txtEmpNumber.Text.Length; // Move cursor to end
//                }
//            }
//            else
//            {
//                // 1. Change Color to White
//                cardBackground.Color = Colors.White;
//                txtHint.Visibility = Visibility.Collapsed;

//                // 2. Logic: Auto-Remove "T"
//                if (txtEmpNumber.Text.StartsWith("T", StringComparison.OrdinalIgnoreCase))
//                {
//                    // Remove the first letter "T"
//                    txtEmpNumber.Text = txtEmpNumber.Text.Substring(1);
//                }
//            }
//            UpdatePreview();
//        }

//        private void TxtEmpNumber_TextChanged(object sender, TextChangedEventArgs e)
//        {
//            UpdatePreview();
//        }

//        private void BtnAdd_Click(object sender, RoutedEventArgs e)
//        {
//            if (string.IsNullOrEmpty(txtEmpNumber.Text))
//            {
//                MessageBox.Show("Please enter an Employee Number.");
//                return;
//            }

//            var card = new CardData
//            {
//                EmployeeName = txtName.Text,
//                DisplayNumber = lblPreviewID.Text,
//                BarcodeNumber = lblBarcodeNumber.Text,
//                IsTemporary = rbTemp.IsChecked == true
//            };

//            _cardsToPrint.Add(card);

//            // Add to list (DisplayNumber + Name)
//            string listText = $"{card.DisplayNumber}";
//            if (!string.IsNullOrEmpty(card.EmployeeName))
//            {
//                listText += $" ({card.EmployeeName})";
//            }
//            lstCards.Items.Add(listText);

//            // Reset inputs
//            txtEmpNumber.Clear();
//            txtName.Clear();

//            // Re-apply "T" if Temporary is still selected
//            if (rbTemp.IsChecked == true)
//            {
//                txtEmpNumber.Text = "T";
//                txtEmpNumber.CaretIndex = 1;
//            }

//            txtEmpNumber.Focus();
//        }

//        private void BtnDownload_Click(object sender, RoutedEventArgs e)
//        {
//            if (_cardsToPrint.Count == 0)
//            {
//                MessageBox.Show("No cards in list.");
//                return;
//            }
//            GeneratePDF();
//        }

//        private void UpdatePreview()
//        {
//            if (lblPreviewID == null) return;

//            string rawInput = txtEmpNumber.Text.Trim();
//            string displayName = rawInput;
//            string barcodeVal = rawInput;

//            if (rbTemp.IsChecked == true)
//            {
//                // If it starts with T, strip it for the barcode (T123 -> 2123)
//                if (rawInput.StartsWith("T", StringComparison.OrdinalIgnoreCase) && rawInput.Length > 1)
//                {
//                    barcodeVal = "2" + rawInput.Substring(1);
//                }
//            }

//            lblPreviewID.Text = string.IsNullOrEmpty(displayName) ? "XXXXX" : displayName;
//            lblBarcodeNumber.Text = string.IsNullOrEmpty(barcodeVal) ? "XXXXX" : barcodeVal;

//            if (!string.IsNullOrEmpty(barcodeVal))
//            {
//                try
//                {
//                    System.Drawing.Image barcodeImage = barcodeGen.Encode(BarcodeLib.TYPE.CODE128, barcodeVal, System.Drawing.Color.Black, System.Drawing.Color.Transparent, 290, 120);
//                    imgBarcodePreview.Source = ConvertToBitmapImage(barcodeImage);
//                }
//                catch
//                {
//                    imgBarcodePreview.Source = null;
//                }
//            }
//        }

//        private void GeneratePDF()
//        {
//            PdfDocument document = new PdfDocument();
//            document.Info.Title = "SRIMEALCARD Output";

//            double cardW = XUnit.FromCentimeter(5.5).Point;
//            double cardH = XUnit.FromCentimeter(7.5).Point;

//            double startX = 40;
//            double startY = 40;
//            double gapX = 20;
//            double gapY = 20;

//            PdfPage page = document.AddPage();
//            page.Size = PageSize.A4;
//            XGraphics gfx = XGraphics.FromPdfPage(page);

//            // Fonts
//            XFont fontHeader = new XFont("Times New Roman", 9, XFontStyle.Regular);
//            XFont fontTitle = new XFont("Times New Roman", 12, XFontStyle.Bold);
//            XFont fontBigNum = new XFont("Times New Roman", 18, XFontStyle.Bold);
//            XFont fontSmallSig = new XFont("Times New Roman", 8, XFontStyle.Regular);
//            XFont fontBarcodeTxt = new XFont("Arial", 8, XFontStyle.Regular);

//            int col = 0;
//            int row = 0;

//            foreach (var card in _cardsToPrint)
//            {
//                double x = startX + (col * (cardW + gapX));
//                double y = startY + (row * (cardH + gapY));

//                // 1. Draw Background
//                XColor bgColor = card.IsTemporary
//                    ? XColor.FromArgb(255, 250, 205) // Yellow
//                    : XColor.FromArgb(255, 255, 255); // White

//                gfx.DrawRectangle(new XSolidBrush(bgColor), x, y, cardW, cardH);
//                gfx.DrawRectangle(new XPen(XColors.Black, 1), x, y, cardW, cardH);

//                // 2. Draw Text
//                double cursorY = y + 20;
//                DrawCenteredText(gfx, "Samson Rubber Industries (Pvt) Ltd.", fontHeader, x, cardW, cursorY);
//                cursorY += 12;
//                DrawCenteredText(gfx, "Jinasena Mawatha, Mahara", fontHeader, x, cardW, cursorY);
//                cursorY += 12;
//                DrawCenteredText(gfx, "Kadawatha", fontHeader, x, cardW, cursorY);

//                cursorY += 25;
//                DrawCenteredText(gfx, "Temporary Card", fontTitle, x, cardW, cursorY);

//                cursorY += 30;
//                DrawCenteredText(gfx, card.DisplayNumber, fontBigNum, x, cardW, cursorY);

//                // 3. Signature Area (BLANK)
//                cursorY += 30;

//                cursorY += 5;
//                DrawCenteredText(gfx, ".............................................", fontSmallSig, x, cardW, cursorY);
//                cursorY += 10;
//                DrawCenteredText(gfx, "Employee Signature", fontSmallSig, x, cardW, cursorY);

//                // 4. Draw Barcode
//                try
//                {
//                    System.Drawing.Image bcImg = barcodeGen.Encode(BarcodeLib.TYPE.CODE128, card.BarcodeNumber, System.Drawing.Color.Black, System.Drawing.Color.Transparent, 300, 80);

//                    using (MemoryStream ms = new MemoryStream())
//                    {
//                        bcImg.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
//                        XImage xImg = XImage.FromStream(ms);

//                        double bcW = cardW - 40;
//                        double bcH = 30;
//                        double bcX = x + 20;
//                        double bcY = y + cardH - 50;

//                        gfx.DrawImage(xImg, bcX, bcY, bcW, bcH);
//                    }
//                }
//                catch { }

//                DrawCenteredText(gfx, card.BarcodeNumber, fontBarcodeTxt, x, cardW, y + cardH - 10);

//                // Grid Logic
//                col++;
//                if (col > 2)
//                {
//                    col = 0;
//                    row++;
//                    if (row > 2)
//                    {
//                        page = document.AddPage();
//                        gfx = XGraphics.FromPdfPage(page);
//                        row = 0; col = 0;
//                    }
//                }
//            }

//            Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();
//            saveFileDialog.Filter = "PDF File (*.pdf)|*.pdf";
//            saveFileDialog.FileName = "SriMealCards_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";

//            if (saveFileDialog.ShowDialog() == true)
//            {
//                try
//                {
//                    document.Save(saveFileDialog.FileName);
//                    MessageBox.Show("Saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show("Error saving file: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
//                }
//            }
//        }

//        private void DrawCenteredText(XGraphics gfx, string text, XFont font, double cardX, double cardWidth, double y)
//        {
//            XSize size = gfx.MeasureString(text, font);
//            double x = cardX + (cardWidth - size.Width) / 2;
//            gfx.DrawString(text, font, XBrushes.Black, x, y);
//        }

//        private BitmapImage ConvertToBitmapImage(System.Drawing.Image img)
//        {
//            using (var memory = new MemoryStream())
//            {
//                img.Save(memory, System.Drawing.Imaging.ImageFormat.Png);
//                memory.Position = 0;
//                var bitmapImage = new BitmapImage();
//                bitmapImage.BeginInit();
//                bitmapImage.StreamSource = memory;
//                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
//                bitmapImage.EndInit();
//                return bitmapImage;
//            }
//        }
//    }
//}




using BarcodeLib;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SRIMEALCARD
{
    public class CardData
    {
        public string EmployeeName { get; set; }
        public string DisplayNumber { get; set; }
        public string BarcodeNumber { get; set; }
        public bool IsTemporary { get; set; }
    }

    public partial class MainWindow : Window
    {
        private List<CardData> _cardsToPrint = new List<CardData>();
        Barcode barcodeGen = new Barcode();

        // Store the logged-in user
        private string _currentUser;

        // UPDATED CONSTRUCTOR: Accepts username
        public MainWindow(string username)
        {
            _currentUser = username;

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            InitializeComponent();

            // Show who is logged in on the title bar
            this.Title = $"SRIMEALCARD Generator - Logged in as: {_currentUser}";

            UpdatePreview();
        }

        private void Rb_Checked(object sender, RoutedEventArgs e)
        {
            if (cardBackground == null || txtEmpNumber == null) return;

            if (rbTemp.IsChecked == true)
            {
                cardBackground.Color = (Color)ColorConverter.ConvertFromString("#FFFACD");
                txtHint.Visibility = Visibility.Visible;

                if (!txtEmpNumber.Text.StartsWith("T", StringComparison.OrdinalIgnoreCase))
                {
                    txtEmpNumber.Text = "T" + txtEmpNumber.Text;
                    txtEmpNumber.CaretIndex = txtEmpNumber.Text.Length;
                }
            }
            else
            {
                cardBackground.Color = Colors.White;
                txtHint.Visibility = Visibility.Collapsed;

                if (txtEmpNumber.Text.StartsWith("T", StringComparison.OrdinalIgnoreCase))
                {
                    txtEmpNumber.Text = txtEmpNumber.Text.Substring(1);
                }
            }
            UpdatePreview();
        }

        private void TxtEmpNumber_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdatePreview();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmpNumber.Text))
            {
                MessageBox.Show("Please enter an Employee Number.");
                return;
            }

            var card = new CardData
            {
                EmployeeName = txtName.Text,
                DisplayNumber = lblPreviewID.Text,
                BarcodeNumber = lblBarcodeNumber.Text,
                IsTemporary = rbTemp.IsChecked == true
            };

            _cardsToPrint.Add(card);

            string listText = $"{card.DisplayNumber}";
            if (!string.IsNullOrEmpty(card.EmployeeName))
            {
                listText += $" ({card.EmployeeName})";
            }
            lstCards.Items.Add(listText);

            // ★ LOGGING: Log that a card was added
            Logger.WriteLog(_currentUser, $"Added Card: {card.DisplayNumber} (Temp: {card.IsTemporary})");

            txtEmpNumber.Clear();
            txtName.Clear();

            if (rbTemp.IsChecked == true)
            {
                txtEmpNumber.Text = "T";
                txtEmpNumber.CaretIndex = 1;
            }
            txtEmpNumber.Focus();
        }

        private void BtnDownload_Click(object sender, RoutedEventArgs e)
        {
            if (_cardsToPrint.Count == 0)
            {
                MessageBox.Show("No cards in list.");
                return;
            }
            GeneratePDF();
        }

        private void UpdatePreview()
        {
            if (lblPreviewID == null) return;

            string rawInput = txtEmpNumber.Text.Trim();
            string displayName = rawInput;
            string barcodeVal = rawInput;

            if (rbTemp.IsChecked == true)
            {
                if (rawInput.StartsWith("T", StringComparison.OrdinalIgnoreCase) && rawInput.Length > 1)
                {
                    barcodeVal = "2" + rawInput.Substring(1);
                }
            }

            lblPreviewID.Text = string.IsNullOrEmpty(displayName) ? "XXXXX" : displayName;
            lblBarcodeNumber.Text = string.IsNullOrEmpty(barcodeVal) ? "XXXXX" : barcodeVal;

            if (!string.IsNullOrEmpty(barcodeVal))
            {
                try
                {
                    System.Drawing.Image barcodeImage = barcodeGen.Encode(BarcodeLib.TYPE.CODE128, barcodeVal, System.Drawing.Color.Black, System.Drawing.Color.Transparent, 290, 120);
                    imgBarcodePreview.Source = ConvertToBitmapImage(barcodeImage);
                }
                catch
                {
                    imgBarcodePreview.Source = null;
                }
            }
        }

        private void GeneratePDF()
        {
            PdfDocument document = new PdfDocument();
            document.Info.Title = "SRIMEALCARD Output";

            double cardW = XUnit.FromCentimeter(5.5).Point;
            double cardH = XUnit.FromCentimeter(7.5).Point;

            double startX = 40;
            double startY = 40;
            double gapX = 20;
            double gapY = 20;

            PdfPage page = document.AddPage();
            page.Size = PageSize.A4;
            XGraphics gfx = XGraphics.FromPdfPage(page);

            XFont fontHeader = new XFont("Times New Roman", 9, XFontStyle.Regular);
            XFont fontTitle = new XFont("Times New Roman", 12, XFontStyle.Bold);
            XFont fontBigNum = new XFont("Times New Roman", 18, XFontStyle.Bold);
            XFont fontSmallSig = new XFont("Times New Roman", 8, XFontStyle.Regular);
            XFont fontBarcodeTxt = new XFont("Arial", 8, XFontStyle.Regular);

            int col = 0;
            int row = 0;

            foreach (var card in _cardsToPrint)
            {
                double x = startX + (col * (cardW + gapX));
                double y = startY + (row * (cardH + gapY));

                XColor bgColor = card.IsTemporary
                    ? XColor.FromArgb(255, 250, 205)
                    : XColor.FromArgb(255, 255, 255);

                gfx.DrawRectangle(new XSolidBrush(bgColor), x, y, cardW, cardH);
                gfx.DrawRectangle(new XPen(XColors.Black, 1), x, y, cardW, cardH);

                double cursorY = y + 20;
                DrawCenteredText(gfx, "Samson Rubber Industries (Pvt) Ltd.", fontHeader, x, cardW, cursorY);
                cursorY += 12;
                DrawCenteredText(gfx, "Jinasena Mawatha, Mahara", fontHeader, x, cardW, cursorY);
                cursorY += 12;
                DrawCenteredText(gfx, "Kadawatha", fontHeader, x, cardW, cursorY);

                cursorY += 25;
                DrawCenteredText(gfx, "Temporary Card", fontTitle, x, cardW, cursorY);

                cursorY += 30;
                DrawCenteredText(gfx, card.DisplayNumber, fontBigNum, x, cardW, cursorY);

                cursorY += 30; // Blank signature space

                cursorY += 5;
                DrawCenteredText(gfx, ".............................................", fontSmallSig, x, cardW, cursorY);
                cursorY += 10;
                DrawCenteredText(gfx, "Employee Signature", fontSmallSig, x, cardW, cursorY);

                try
                {
                    System.Drawing.Image bcImg = barcodeGen.Encode(BarcodeLib.TYPE.CODE128, card.BarcodeNumber, System.Drawing.Color.Black, System.Drawing.Color.Transparent, 300, 80);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        bcImg.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        XImage xImg = XImage.FromStream(ms);
                        double bcW = cardW - 40;
                        double bcH = 30;
                        double bcX = x + 20;
                        double bcY = y + cardH - 50;
                        gfx.DrawImage(xImg, bcX, bcY, bcW, bcH);
                    }
                }
                catch { }

                DrawCenteredText(gfx, card.BarcodeNumber, fontBarcodeTxt, x, cardW, y + cardH - 10);

                col++;
                if (col > 2)
                {
                    col = 0;
                    row++;
                    if (row > 2)
                    {
                        page = document.AddPage();
                        gfx = XGraphics.FromPdfPage(page);
                        row = 0; col = 0;
                    }
                }
            }

            Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();
            saveFileDialog.Filter = "PDF File (*.pdf)|*.pdf";
            saveFileDialog.FileName = "SriMealCards_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    document.Save(saveFileDialog.FileName);
                    // ★ LOGGING: Log PDF generation
                    Logger.WriteLog(_currentUser, $"Generated PDF: {saveFileDialog.FileName}");

                    MessageBox.Show("Saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    Logger.WriteLog(_currentUser, $"ERROR Saving PDF: {ex.Message}");
                    MessageBox.Show("Error saving file: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DrawCenteredText(XGraphics gfx, string text, XFont font, double cardX, double cardWidth, double y)
        {
            XSize size = gfx.MeasureString(text, font);
            double x = cardX + (cardWidth - size.Width) / 2;
            gfx.DrawString(text, font, XBrushes.Black, x, y);
        }

        private BitmapImage ConvertToBitmapImage(System.Drawing.Image img)
        {
            using (var memory = new MemoryStream())
            {
                img.Save(memory, System.Drawing.Imaging.ImageFormat.Png);
                memory.Position = 0;
                var bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                return bitmapImage;
            }
        }
    }
}