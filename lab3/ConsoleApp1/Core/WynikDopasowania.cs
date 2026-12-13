namespace SSI_Lab3_Dopasowanie.Core
{
    public class WynikDopasowania
    {
        public BitmapaZnaku Wzorzec;
        public double NiepodobienstwoTestDoWzorca;  // miara_niepodobienstwa(BA, BB)
        public double NiepodobienstwoWzorcaDoTestu; // miara_niepodobienstwa(BB, BA)
        public double PodobienstwoObustronne;       // -(BA->BB + BB->BA)
        public double[,] OdleglosciTestDoWzorca;    // minimalne odleglosci dla kazdego czarnego piksela BA
        public double[,] OdleglosciWzorcaDoTestu;   // minimalne odleglosci dla kazdego czarnego piksela BB
    }
}