using System.Text;

namespace SSI_Lab3_Dopasowanie.Core
{
    public class BitmapaZnaku
    {
        public string Etykieta;
        public int[,] Piksele; // rozmiar 5x4 (wysokosc x szerokosc), 1 = czarny, 0 = bialy

        public int Wysokosc => Piksele.GetLength(0);
        public int Szerokosc => Piksele.GetLength(1);

        public BitmapaZnaku(string etykieta, int[,] piksele)
        {
            Etykieta = etykieta;
            Piksele = (int[,])piksele.Clone();
        }

        public BitmapaZnaku Klonuj()
        {
            return new BitmapaZnaku(Etykieta, Piksele);
        }

        // Przesuniecie bitmapy o (dy, dx): np. dy = 0, dx = -1 przesuwa obraz o 1 piksel w lewo
        public BitmapaZnaku Przesun(int dy, int dx)
        {
            int[,] nowePiksele = new int[Wysokosc, Szerokosc];

            for (int y = 0; y < Wysokosc; y++)
            {
                for (int x = 0; x < Szerokosc; x++)
                {
                    int staryY = y - dy;
                    int staryX = x - dx;

                    if (staryY >= 0 && staryY < Wysokosc && staryX >= 0 && staryX < Szerokosc)
                    {
                        nowePiksele[y, x] = Piksele[staryY, staryX];
                    }
                    else
                    {
                        nowePiksele[y, x] = 0;
                    }
                }
            }

            return new BitmapaZnaku(Etykieta, nowePiksele);
        }

        public int PoliczCzarnePiksele()
        {
            int licznik = 0;
            for (int y = 0; y < Wysokosc; y++)
            {
                for (int x = 0; x < Szerokosc; x++)
                {
                    if (Piksele[y, x] == 1) licznik++;
                }
            }
            return licznik;
        }

        // Format tekstowy bitmapy do wyswietlenia w raporcie (przydatne w Raporcie 2)
        public string DoTekstu()
        {
            StringBuilder sb = new StringBuilder();
            for (int y = 0; y < Wysokosc; y++)
            {
                for (int x = 0; x < Szerokosc; x++)
                {
                    sb.Append(Piksele[y, x] == 1 ? "1 " : "0 ");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}