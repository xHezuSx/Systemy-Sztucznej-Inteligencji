using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using SSI_Lab3_Dopasowanie.Core;

namespace SSI_Lab3_Dopasowanie
{
    public class OknoGlowne : Form
    {
        private AlgorytmZachlannegoDopasowania algorytm = new AlgorytmZachlannegoDopasowania();
        private List<BitmapaZnaku> wzorce = BazaZnakow.PobierzWzorce();
        private List<BitmapaZnaku> testowe = BazaZnakow.PobierzTestowe();

        private BitmapaZnaku aktualnyZnakTestowy;
        private List<WynikDopasowania> aktualneWyniki = new List<WynikDopasowania>();

        // Kontrolki UI
        private ComboBox cbZnakTestowy;
        private ComboBox cbMetryka;
        private CheckBox chkPokazOdleglosci;
        private RichTextBox txtRaport;
        private Panel panelWizualizacji;

        // Obszar klikalnej siatki testowej
        private Rectangle obszarSiatkiTestowej;
        private int rozmiarKomorkiTestowej = 42;

        public OknoGlowne()
        {
            Text = "SSI Lab 3 - Rozpoznawanie obrazów (Zachłanne dopasowanie punktu)";
            Size = new Size(1220, 790);
            MinimumSize = new Size(1020, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            aktualnyZnakTestowy = testowe[0].Klonuj();

            InicjalizujKomponenty();
            PrzeliczIOdswiez();
        }

        private void InicjalizujKomponenty()
        {
            Panel panelLewy = new Panel
            {
                Dock = DockStyle.Left,
                Width = 430,
                Padding = new Padding(12),
                BackColor = Color.FromArgb(245, 247, 250)
            };

            // 1. Presety z instrukcji PDF
            GroupBox gbPresety = new GroupBox
            {
                Text = "Presety pod zadania z PDF (Raport 1, 2, 3)",
                Dock = DockStyle.Top,
                Height = 148,
                Padding = new Padding(8)
            };

            DodajPrzyciskPresetu(gbPresety, "Raport 1: znaki_tst{1} dla 3 metryk (9 wyników)", 22, () =>
            {
                UstawZnakTestowy(0, false);
                cbMetryka.SelectedIndex = 0; // Euklidesowa
                PrzeliczIOdswiez();
                PokazPelnyRaport1();
            });

            DodajPrzyciskPresetu(gbPresety, "Raport 2: znaki_tst{1} przesunięty w lewo o 1 (Euklidesowa)", 50, () =>
            {
                cbZnakTestowy.SelectedIndex = 0;
                aktualnyZnakTestowy = testowe[0].Przesun(0, -1);
                aktualnyZnakTestowy.Etykieta = "znaki_tst{1} przesunięty w lewo o 1";
                cbMetryka.SelectedIndex = 0; // Euklidesowa
                PrzeliczIOdswiez();
            });

            DodajPrzyciskPresetu(gbPresety, "Raport 3: znaki_tst{2} oraz znaki_tst{3} (Euklidesowa)", 78, () =>
            {
                UstawZnakTestowy(1, false);
                cbMetryka.SelectedIndex = 0; // Euklidesowa
                PrzeliczIOdswiez();
                PokazPelnyRaport3();
            });

            DodajPrzyciskPresetu(gbPresety, "Przykład ze str. 2 PDF: znaki_tst{2} (Manhattan: -16, -8, -3)", 106, () =>
            {
                UstawZnakTestowy(1, false);
                cbMetryka.SelectedIndex = 1; // Manhattan
                PrzeliczIOdswiez();
            });

            // 2. Sterowanie ręczne i edycja bitmapy
            GroupBox gbSterowanie = new GroupBox
            {
                Text = "Wybór znaku, metryki i przesunięcia",
                Dock = DockStyle.Top,
                Height = 195,
                Padding = new Padding(10)
            };

            gbSterowanie.Controls.Add(new Label { Text = "Znak testowy:", Left = 12, Top = 25, AutoSize = true });
            cbZnakTestowy = new ComboBox { Left = 120, Top = 22, Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var z in testowe) cbZnakTestowy.Items.Add(z.Etykieta);
            cbZnakTestowy.SelectedIndex = 0;
            cbZnakTestowy.SelectedIndexChanged += (s, e) =>
            {
                aktualnyZnakTestowy = testowe[cbZnakTestowy.SelectedIndex].Klonuj();
                PrzeliczIOdswiez();
            };
            gbSterowanie.Controls.Add(cbZnakTestowy);

            gbSterowanie.Controls.Add(new Label { Text = "Metryka:", Left = 12, Top = 57, AutoSize = true });
            cbMetryka = new ComboBox { Left = 120, Top = 54, Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
            cbMetryka.Items.AddRange(new object[]
            {
                "Euklidesowa",
                "Manhattan (taksówkowa)",
                "Czebyszewa"
            });
            cbMetryka.SelectedIndex = 0;
            cbMetryka.SelectedIndexChanged += (s, e) => PrzeliczIOdswiez();
            gbSterowanie.Controls.Add(cbMetryka);

            // Przyciski przesuwania
            gbSterowanie.Controls.Add(new Label { Text = "Przesuń obraz:", Left = 12, Top = 92, AutoSize = true });
            DodajMalyPrzycisk(gbSterowanie, "← Lewo", 120, 88, 64, () => PrzesunZnak(0, -1, "w lewo"));
            DodajMalyPrzycisk(gbSterowanie, "→ Prawo", 188, 88, 66, () => PrzesunZnak(0, 1, "w prawo"));
            DodajMalyPrzycisk(gbSterowanie, "↑ Góra", 258, 88, 64, () => PrzesunZnak(-1, 0, "w górę"));
            DodajMalyPrzycisk(gbSterowanie, "↓ Dół", 326, 88, 64, () => PrzesunZnak(1, 0, "w dół"));

            // Przyciski Reset / Wyczysc
            DodajMalyPrzycisk(gbSterowanie, "Przywróć oryginał", 12, 124, 185, () =>
            {
                aktualnyZnakTestowy = testowe[cbZnakTestowy.SelectedIndex].Klonuj();
                PrzeliczIOdswiez();
            });
            DodajMalyPrzycisk(gbSterowanie, "Wyczyść siatkę (rysuj własny)", 205, 124, 185, () =>
            {
                aktualnyZnakTestowy = new BitmapaZnaku("Własny znak użytkownika", new int[5, 4]);
                PrzeliczIOdswiez();
            });

            chkPokazOdleglosci = new CheckBox
            {
                Text = "Pokaż odległości pikseli na wzorcach (test -> wzorzec)",
                Left = 12,
                Top = 160,
                Width = 375,
                Checked = true
            };
            chkPokazOdleglosci.CheckedChanged += (s, e) => panelWizualizacji.Invalidate();
            gbSterowanie.Controls.Add(chkPokazOdleglosci);

            // 3. Pole raportu
            GroupBox gbRaport = new GroupBox
            {
                Text = "Wyniki liczbowe i raport tekstowy",
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };

            txtRaport = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9.2F),
                ReadOnly = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            gbRaport.Controls.Add(txtRaport);

            panelLewy.Controls.Add(gbRaport);
            panelLewy.Controls.Add(gbSterowanie);
            panelLewy.Controls.Add(gbPresety);

            // Prawy panel wizualizacji
            panelWizualizacji = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            typeof(Panel).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, panelWizualizacji, new object[] { true });

            panelWizualizacji.Paint += PanelWizualizacji_Paint;
            panelWizualizacji.MouseDown += PanelWizualizacji_MouseDown;
            panelWizualizacji.Resize += (s, e) => panelWizualizacji.Invalidate();

            Controls.Add(panelWizualizacji);
            Controls.Add(panelLewy);
        }

        private void DodajPrzyciskPresetu(Control parent, string tekst, int top, Action akcja)
        {
            Button btn = new Button
            {
                Text = tekst,
                Left = 10,
                Top = top,
                Width = 382,
                Height = 25,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 8.5F)
            };
            btn.Click += (s, e) => akcja();
            parent.Controls.Add(btn);
        }

        private void DodajMalyPrzycisk(Control parent, string tekst, int left, int top, int width, Action akcja)
        {
            Button btn = new Button
            {
                Text = tekst,
                Left = left,
                Top = top,
                Width = width,
                Height = 27,
                BackColor = Color.White
            };
            btn.Click += (s, e) => akcja();
            parent.Controls.Add(btn);
        }

        private void UstawZnakTestowy(int indeks, bool przelicz = true)
        {
            cbZnakTestowy.SelectedIndex = indeks;
            aktualnyZnakTestowy = testowe[indeks].Klonuj();
            if (przelicz) PrzeliczIOdswiez();
        }

        private void PrzesunZnak(int dy, int dx, string kierunek)
        {
            aktualnyZnakTestowy = aktualnyZnakTestowy.Przesun(dy, dx);
            aktualnyZnakTestowy.Etykieta = $"Zmodyfikowany (przesunięcie {kierunek})";
            PrzeliczIOdswiez();
        }

        private void PrzeliczIOdswiez()
        {
            TypMetryki metryka = (TypMetryki)cbMetryka.SelectedIndex;
            aktualneWyniki = algorytm.Klasyfikuj(aktualnyZnakTestowy, wzorce, metryka);
            txtRaport.Text = algorytm.GenerujRaportSzczegolowy(aktualnyZnakTestowy, aktualneWyniki, metryka);
            panelWizualizacji.Invalidate();
        }

        private void PokazPelnyRaport1()
        {
            StringWriter sw = new StringWriter();
            sw.WriteLine("=== RAPORT 1: znaki_tst{1} (9 WYNIKOW) ===");
            BitmapaZnaku tst1 = testowe[0];
            TypMetryki[] metryki = { TypMetryki.Manhattan, TypMetryki.Czebyszewa, TypMetryki.Euklidesowa };

            foreach (var m in metryki)
            {
                sw.WriteLine($"\nMetryka: {m}");
                var wyniki = algorytm.Klasyfikuj(tst1, wzorce, m);
                foreach (var w in wyniki)
                {
                    sw.WriteLine($"  vs {w.Wzorzec.Etykieta,-25} -> {w.PodobienstwoObustronne,8:F4}");
                }
            }
            txtRaport.Text = sw.ToString();
        }

        private void PokazPelnyRaport3()
        {
            StringWriter sw = new StringWriter();
            sw.WriteLine("=== RAPORT 3: znaki_tst{2} i znaki_tst{3} (Euklidesowa) ===");

            for (int t = 1; t <= 2; t++)
            {
                BitmapaZnaku znak = testowe[t];
                var wyniki = algorytm.Klasyfikuj(znak, wzorce, TypMetryki.Euklidesowa);
                var naj = algorytm.ZnajdzNajlepszeDopasowanie(wyniki);

                sw.WriteLine($"\n--- {znak.Etykieta} ---");
                foreach (var w in wyniki)
                {
                    sw.WriteLine($"  vs {w.Wzorzec.Etykieta,-25} -> {w.PodobienstwoObustronne,8:F4}");
                }
                sw.WriteLine($"  >>> Najbardziej podobny: {naj.Wzorzec.Etykieta}");
            }
            txtRaport.Text = sw.ToString();
        }

        // Klikanie myszka w siatke testowa (wlaczanie/wylaczanie czarnych pikseli)
        private void PanelWizualizacji_MouseDown(object sender, MouseEventArgs e)
        {
            if (obszarSiatkiTestowej.Contains(e.Location))
            {
                int x = (e.X - obszarSiatkiTestowej.X) / rozmiarKomorkiTestowej;
                int y = (e.Y - obszarSiatkiTestowej.Y) / rozmiarKomorkiTestowej;

                if (y >= 0 && y < aktualnyZnakTestowy.Wysokosc && x >= 0 && x < aktualnyZnakTestowy.Szerokosc)
                {
                    aktualnyZnakTestowy.Piksele[y, x] = aktualnyZnakTestowy.Piksele[y, x] == 1 ? 0 : 1;
                    aktualnyZnakTestowy.Etykieta = "Edytowany myszką (własny)";
                    PrzeliczIOdswiez();
                }
            }
        }

        // Rysowanie interaktywnej bitmapy testowej oraz 3 kart ze wzorcami
        private void PanelWizualizacji_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = panelWizualizacji.Width;
            int h = panelWizualizacji.Height;

            // --- GORNA SEKCJA: ZNAK TESTOWY + WERDYKT ---
            int startX = 35;
            int startY = 48;
            rozmiarKomorkiTestowej = Math.Clamp((h - 360) / 5, 34, 48);

            using (Font fNagl = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 8.5f))
            {
                g.DrawString("Bitmapa testowa (kliknij piksele, aby edytować):", fNagl, Brushes.Black, startX, 16);
                g.DrawString(aktualnyZnakTestowy.Etykieta, fSub, Brushes.DimGray, startX, startY + 5 * rozmiarKomorkiTestowej + 6);
            }

            obszarSiatkiTestowej = new Rectangle(startX, startY, 4 * rozmiarKomorkiTestowej, 5 * rozmiarKomorkiTestowej);
            RysujSiatke(g, aktualnyZnakTestowy, startX, startY, rozmiarKomorkiTestowej, null);

            // Ramka werdyktu obok siatki testowej
            int werdyktX = obszarSiatkiTestowej.Right + 35;
            int werdyktW = Math.Max(220, w - werdyktX - 30);
            Rectangle rectWerdykt = new Rectangle(werdyktX, startY, werdyktW, obszarSiatkiTestowej.Height);

            WynikDopasowania najlepszy = algorytm.ZnajdzNajlepszeDopasowanie(aktualneWyniki);
            bool pustaMapa = aktualnyZnakTestowy.PoliczCzarnePiksele() == 0;

            Color tloWerdyktu = pustaMapa ? Color.FromArgb(254, 242, 242) : Color.FromArgb(240, 253, 244);
            Color ramkaWerdyktu = pustaMapa ? Color.FromArgb(220, 38, 38) : Color.FromArgb(22, 163, 74);

            using (Brush bTlo = new SolidBrush(tloWerdyktu))
            using (Pen pRamka = new Pen(ramkaWerdyktu, 2f))
            using (Font fTyt = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font fWyn = new Font("Segoe UI", 14f, FontStyle.Bold))
            using (Font fOpis = new Font("Segoe UI", 9.5f))
            {
                g.FillRectangle(bTlo, rectWerdykt);
                g.DrawRectangle(pRamka, rectWerdykt);

                if (pustaMapa)
                {
                    g.DrawString("Brak czarnych pikseli!", fTyt, Brushes.DarkRed, werdyktX + 18, startY + 25);
                    g.DrawString("Kliknij na siatkę po lewej, aby\nzaznaczyć co najmniej jeden piksel.", fOpis, Brushes.Black, werdyktX + 18, startY + 55);
                }
                else if (najlepszy != null)
                {
                    g.DrawString("ROZPOZNANA KLASA:", fTyt, Brushes.DarkGreen, werdyktX + 18, startY + 20);
                    g.DrawString(najlepszy.Wzorzec.Etykieta, fWyn, Brushes.Black, werdyktX + 18, startY + 48);
                    g.DrawString($"Podobieństwo obustronne: {najlepszy.PodobienstwoObustronne:F4}", fOpis, Brushes.Black, werdyktX + 18, startY + 90);
                    g.DrawString($"Metryka: {(TypMetryki)cbMetryka.SelectedIndex}", fOpis, Brushes.DimGray, werdyktX + 18, startY + 115);
                    g.DrawString($"niepod.(test→wz) = {najlepszy.NiepodobienstwoTestDoWzorca:F3} | niepod.(wz→test) = {najlepszy.NiepodobienstwoWzorcaDoTestu:F3}",
                        new Font("Segoe UI", 8.5f), Brushes.DimGray, werdyktX + 18, startY + 142);
                }
            }

            // --- DOLNA SEKCJA: 3 KARTY WZORCOW ---
            int kartyY = obszarSiatkiTestowej.Bottom + 45;
            int dostepnaSzer = w - 70;
            int odstep = 18;
            int kartaW = Math.Max(180, (dostepnaSzer - 2 * odstep) / 3);
            int kartaH = Math.Max(260, h - kartyY - 25);

            using (Font fSekcja = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            {
                g.DrawString("Porównanie ze znakami wzorcowymi (zielona ramka = najlepsze dopasowanie):", fSekcja, Brushes.Black, startX, kartyY - 26);
            }

            for (int i = 0; i < aktualneWyniki.Count; i++)
            {
                WynikDopasowania wynik = aktualneWyniki[i];
                bool czyZwyciezca = !pustaMapa && wynik == najlepszy;

                int kx = startX + i * (kartaW + odstep);
                Rectangle kartaRect = new Rectangle(kx, kartyY, kartaW, kartaH);

                using (Brush bKarta = new SolidBrush(czyZwyciezca ? Color.FromArgb(240, 253, 244) : Color.FromArgb(250, 250, 252)))
                using (Pen pKarta = new Pen(czyZwyciezca ? Color.FromArgb(22, 163, 74) : Color.LightGray, czyZwyciezca ? 2.5f : 1.2f))
                {
                    g.FillRectangle(bKarta, kartaRect);
                    g.DrawRectangle(pKarta, kartaRect);
                }

                using (Font fNaglKarty = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                using (Font fInfo = new Font("Consolas", 8.5f))
                {
                    g.DrawString(wynik.Wzorzec.Etykieta, fNaglKarty, czyZwyciezca ? Brushes.DarkGreen : Brushes.Black, kx + 10, kartyY + 10);

                    int komorkaWz = Math.Clamp(Math.Min((kartaW - 30) / 4, (kartaH - 125) / 5), 24, 38);
                    int siatkaWzX = kx + (kartaW - 4 * komorkaWz) / 2;
                    int siatkaWzY = kartyY + 38;

                    double[,] nakladka = (!pustaMapa && chkPokazOdleglosci.Checked) ? wynik.OdleglosciTestDoWzorca : null;
                    RysujSiatke(g, wynik.Wzorzec, siatkaWzX, siatkaWzY, komorkaWz, nakladka);

                    int infoY = siatkaWzY + 5 * komorkaWz + 12;
                    if (!pustaMapa)
                    {
                        g.DrawString($"test → wzorzec: {wynik.NiepodobienstwoTestDoWzorca:F3}", fInfo, Brushes.DimGray, kx + 12, infoY);
                        g.DrawString($"wzorzec → test: {wynik.NiepodobienstwoWzorcaDoTestu:F3}", fInfo, Brushes.DimGray, kx + 12, infoY + 18);
                        g.DrawString($"Podobieństwo:   {wynik.PodobienstwoObustronne:F3}", new Font("Consolas", 9f, FontStyle.Bold),
                            czyZwyciezca ? Brushes.DarkGreen : Brushes.Black, kx + 12, infoY + 38);
                    }
                }
            }
        }

        private void RysujSiatke(Graphics g, BitmapaZnaku bitmapa, int x0, int y0, int rozmiar, double[,] odleglosciNakladki)
        {
            using (Pen pRamka = new Pen(Color.FromArgb(160, 160, 160), 1f))
            using (Brush bCzarny = new SolidBrush(Color.FromArgb(30, 41, 59)))
            using (Brush bBialy = new SolidBrush(Color.White))
            using (Font fLiczba = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            {
                for (int y = 0; y < bitmapa.Wysokosc; y++)
                {
                    for (int x = 0; x < bitmapa.Szerokosc; x++)
                    {
                        Rectangle cell = new Rectangle(x0 + x * rozmiar, y0 + y * rozmiar, rozmiar, rozmiar);
                        bool czarny = bitmapa.Piksele[y, x] == 1;

                        g.FillRectangle(czarny ? bCzarny : bBialy, cell);
                        g.DrawRectangle(pRamka, cell);

                        // Jesli wlaczono podglad odleglosci, pokazujemy minimalna odleglosc czarnych pikseli testu do tego wzorca
                        if (odleglosciNakladki != null && odleglosciNakladki[y, x] >= 0)
                        {
                            double odl = odleglosciNakladki[y, x];
                            string txt = Math.Abs(odl - Math.Round(odl)) < 0.001 ? $"{odl:0}" : $"{odl:0.0}";
                            Color kolorTekstu = odl == 0 ? Color.FromArgb(74, 222, 128) : Color.FromArgb(239, 68, 68);

                            using (Brush bTxt = new SolidBrush(kolorTekstu))
                            {
                                SizeF sz = g.MeasureString(txt, fLiczba);
                                g.DrawString(txt, fLiczba, bTxt,
                                    cell.X + (cell.Width - sz.Width) / 2,
                                    cell.Y + (cell.Height - sz.Height) / 2);
                            }
                        }
                    }
                }
            }
        }
    }
}