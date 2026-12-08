namespace ParkoloHaz
{
    public class ParkoloKalkulator
    {
        public int CalculateFee(int perc)
        {
            if(perc <= 0)
            {
                throw new ArgumentException("A parkolási időnek pozitívnak kell lennie.");
            }
            int orakSzama = (int)Math.Ceiling(perc / 60.0);

            return orakSzama * 500;
        }
    }
}
