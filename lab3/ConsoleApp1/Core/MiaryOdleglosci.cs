using System;

namespace SSI_Lab3_Dopasowanie.Core
{
    public enum TypMetryki
    {
        Euklidesowa = 0,
        Manhattan = 1,
        Czebyszewa = 2
    }

    public static class MiaryOdleglosci
    {
        public static double Policz(int pay, int pax, int pby, int pbx, TypMetryki metryka)
        {
            int dy = Math.Abs(pay - pby);
            int dx = Math.Abs(pax - pbx);

            switch (metryka)
            {
                case TypMetryki.Manhattan:
                    return dy + dx;

                case TypMetryki.Czebyszewa:
                    return Math.Max(dy, dx);

                case TypMetryki.Euklidesowa:
                default:
                    return Math.Sqrt(dy * dy + dx * dx);
            }
        }
    }
}