using System;
namespace upg6._13
{
    class Program
    {
        static int Räknap(string kortpåhand)
        {
            int poäng = 0;

            string[] kort = kortpåhand.Split(" ");

            for(int i = 0; i < kort.Length; i++)
            {
                bool första = true;
                for(int j = 0; j < i; j++)
                {
                    if (kort[i] == kort[j])
                    {
                        första = false;
                        break;
                    }
                }

                if (första == false)
                {
                    continue;
                }

                int antal = 1;

                for (int j = 0; j < kort.Length;  j++)
                {
                    if (kort[i]==kort[j])
                    {
                        antal++;
                    }
                }

                int V = int.Parse(kort[i]);

                int delP = V;

                for(int j = 0; j > antal; j++)
                {
                    delP *= antal;
                }

                poäng += delP;

            }
            return poäng;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Vilka poäng vill du beräkna? Separera med mellanslag.");
            string P = (Console.ReadLine());
            Console.WriteLine(Räknap(P));
        }
    }
}