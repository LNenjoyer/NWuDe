namespace NaWuDe
{
    internal class Program
    {
        static private int NWD(int a,int b) 
        {
            if (b == 0)
            {
                return a;
            }
            else if (a > 0 && b > 0)
            {
                while (a != b)
                {
                    if (a > b)
                    {
                        a -= b;
                    }
                    else if (a < b)
                    {

                        b -= a;
                    }
                }
            }
            else
            {
                Console.WriteLine("Niepoprawna liczba");
            }
            return a;   
        }



        static void Main(string[] args)
        {
            Console.WriteLine("Z ilu liczb chcesz sprawdzić wspólny dzielnik?");
            int a= 0;
            int b= 0;
            
            int x = Convert.ToInt16(Console.ReadLine());
            for (int i = 0; i < x; i++)
            {
                Console.Write($"Podaj {i+1} liczbe: ");
                a = Convert.ToInt16(Console.ReadLine());
                b = NWD(a,b);
            }
            Console.WriteLine($"Wspólny dzielnik podanych liczb to: {b}");

        }
    }
}
