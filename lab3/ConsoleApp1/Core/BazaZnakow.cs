using System.Collections.Generic;

namespace SSI_Lab3_Dopasowanie.Core
{
    public static class BazaZnakow
    {
        public static List<BitmapaZnaku> PobierzWzorce()
        {
            return new List<BitmapaZnaku>
            {
                new BitmapaZnaku("Wzorzec 1 (znaki_wz{1})", new int[,]
                {
                    { 0, 0, 0, 1 },
                    { 0, 0, 1, 1 },
                    { 0, 1, 0, 1 },
                    { 0, 0, 0, 1 },
                    { 0, 0, 0, 1 }
                }),
                new BitmapaZnaku("Wzorzec 2 (znaki_wz{2})", new int[,]
                {
                    { 0, 1, 1, 1 },
                    { 1, 0, 0, 1 },
                    { 0, 0, 1, 0 },
                    { 0, 1, 0, 0 },
                    { 1, 1, 1, 1 }
                }),
                new BitmapaZnaku("Wzorzec 3 (znaki_wz{3})", new int[,]
                {
                    { 1, 1, 1, 0 },
                    { 0, 0, 0, 1 },
                    { 1, 1, 1, 1 },
                    { 0, 0, 0, 1 },
                    { 1, 1, 1, 0 }
                })
            };
        }

        public static List<BitmapaZnaku> PobierzTestowe()
        {
            return new List<BitmapaZnaku>
            {
                new BitmapaZnaku("Test 1 (znaki_tst{1})", new int[,]
                {
                    { 0, 0, 0, 0 },
                    { 0, 0, 1, 1 },
                    { 0, 1, 1, 1 },
                    { 0, 0, 0, 1 },
                    { 0, 0, 0, 1 }
                }),
                new BitmapaZnaku("Test 2 (znaki_tst{2})", new int[,]
                {
                    { 1, 1, 1, 1 },
                    { 0, 0, 0, 1 },
                    { 1, 1, 1, 1 },
                    { 0, 0, 1, 1 },
                    { 1, 1, 1, 1 }
                }),
                new BitmapaZnaku("Test 3 (znaki_tst{3})", new int[,]
                {
                    { 1, 1, 1, 1 },
                    { 0, 0, 0, 1 },
                    { 0, 0, 1, 0 },
                    { 1, 1, 0, 0 },
                    { 1, 1, 1, 1 }
                })
            };
        }
    }
}