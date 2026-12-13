using System;
using System.Collections.Generic;
using System.IO;

namespace SSI_Lab3_Dopasowanie.Core
{
    public class AlgorytmZachlannegoDopasowania
    {
        // Pseudokod z instrukcji: miara_niepodobienstwa(BA, BB)
        public double MiaraNiepodobienstwa(BitmapaZnaku BA, BitmapaZnaku BB, TypMetryki metryka, out double[,] mapaOdleglosci)
        {
            double miara = 0.0;
            mapaOdleglosci = new double[BA.Wysokosc, BA.Szerokosc];

            // Zabezpieczenie na wypadek pustej bitmapy (brak czarnych pikseli)
            if (BA.PoliczCzarnePiksele() == 0 || BB.PoliczCzarnePiksele() == 0)
            {
                return double.PositiveInfinity;
            }

            // 2. Petla dla kazdego czarnego punktu (pay, pax) w BA
            for (int pay = 0; pay < BA.Wysokosc; pay++)
            {
                for (int pax = 0; pax < BA.Szerokosc; pax++)
                {
                    if (BA.Piksele[pay, pax] != 1)
                    {
                        mapaOdleglosci[pay, pax] = -1; // tlo
                        continue;
                    }

                    // 2.1 odl_min = +nieskonczonosc
                    double odlMin = double.PositiveInfinity;

                    // 2.2 Petla dla kazdego czarnego punktu (pby, pbx) w BB
                    for (int pby = 0; pby < BB.Wysokosc; pby++)
                    {
                        for (int pbx = 0; pbx < BB.Szerokosc; pbx++)
                        {
                            if (BB.Piksele[pby, pbx] != 1) continue;

                            double odlAkt = MiaryOdleglosci.Policz(pay, pax, pby, pbx, metryka);
                            if (odlAkt < odlMin)
                            {
                                odlMin = odlAkt;
                            }
                        }
                    }

                    // 2.3 miara := miara + odl_min
                    mapaOdleglosci[pay, pax] = odlMin;
                    miara += odlMin;
                }
            }

            return miara;
        }

        // Obustronne dopasowanie pary (bitmapaTestowa, wzorzec)
        public WynikDopasowania Porownaj(BitmapaZnaku testowa, BitmapaZnaku wzorzec, TypMetryki metryka)
        {
            double[,] mapaAB;
            double[,] mapaBA;

            double niepodAB = MiaraNiepodobienstwa(testowa, wzorzec, metryka, out mapaAB);
            double niepodBA = MiaraNiepodobienstwa(wzorzec, testowa, metryka, out mapaBA);

            double podobienstwo = -(niepodAB + niepodBA);

            return new WynikDopasowania
            {
                Wzorzec = wzorzec,
                NiepodobienstwoTestDoWzorca = niepodAB,
                NiepodobienstwoWzorcaDoTestu = niepodBA,
                PodobienstwoObustronne = podobienstwo,
                OdleglosciTestDoWzorca = mapaAB,
                OdleglosciWzorcaDoTestu = mapaBA
            };
        }

        // Klasyfikuje znak testowy wzgledem calej bazy wzorcow
        public List<WynikDopasowania> Klasyfikuj(BitmapaZnaku testowa, List<BitmapaZnaku> wzorce, TypMetryki metryka)
        {
            List<WynikDopasowania> wyniki = new List<WynikDopasowania>();

            for (int i = 0; i < wzorce.Count; i++)
            {
                wyniki.Add(Porownaj(testowa, wzorce[i], metryka));
            }

            return wyniki;
        }

        // Zwraca wynik o najwyzszej mierze podobienstwa (najblizszej zeru)
        public WynikDopasowania ZnajdzNajlepszeDopasowanie(List<WynikDopasowania> wyniki)
        {
            if (wyniki == null || wyniki.Count == 0) return null;

            WynikDopasowania najlepszy = wyniki[0];
            for (int i = 1; i < wyniki.Count; i++)
            {
                if (wyniki[i].PodobienstwoObustronne > najlepszy.PodobienstwoObustronne)
                {
                    najlepszy = wyniki[i];
                }
            }
            return najlepszy;
        }

        // Pomocniczy generator tekstu dla aktualnie wybranego znaku i metryki
        public string GenerujRaportSzczegolowy(BitmapaZnaku testowa, List<WynikDopasowania> wyniki, TypMetryki metryka)
        {
            StringWriter sw = new StringWriter();
            sw.WriteLine($"=== ZACHLANNE DOPASOWANIE ({metryka}) ===");
            sw.WriteLine($"Znak testowy: {testowa.Etykieta}");
            sw.WriteLine(testowa.DoTekstu());

            if (testowa.PoliczCzarnePiksele() == 0)
            {
                sw.WriteLine("UWAGA: Bitmapa testowa musi miec co najmniej 1 czarny piksel!");
                return sw.ToString();
            }

            for (int i = 0; i < wyniki.Count; i++)
            {
                WynikDopasowania w = wyniki[i];
                sw.WriteLine($"{w.Wzorzec.Etykieta}:");
                sw.WriteLine($"  niepodobienstwo(test, wzorzec) = {w.NiepodobienstwoTestDoWzorca:F4}");
                sw.WriteLine($"  niepodobienstwo(wzorzec, test) = {w.NiepodobienstwoWzorcaDoTestu:F4}");
                sw.WriteLine($"  podobienstwo obustronne        = {w.PodobienstwoObustronne:F4}\n");
            }

            WynikDopasowania zwyciezca = ZnajdzNajlepszeDopasowanie(wyniki);
            sw.WriteLine($">>> NAJBARDZIEJ PODOBNY: {zwyciezca.Wzorzec.Etykieta} (wynik: {zwyciezca.PodobienstwoObustronne:F4})");

            return sw.ToString();
        }
    }
}