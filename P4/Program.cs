//p4:تشخیص ترکیبی از اعداد اول برای اعداد فرد غیر اول.
using System;
using System.Collections.Generic;
using System.Threading.Channels;

namespace P4
{
    public class Program
    {
        static void Main()
        {
            Console.WriteLine("Adad Fard Gheyr Aaval ra Vared Konid:");
            int n=Convert.ToInt32(Console.ReadLine());

            List<int> primes = new List<int>();
            for (int i=2;i<n;i++)
            {
                if (IsP(i)) { primes.Add(i); }
                Console.WriteLine("Adad Aval ta "+n+":"+ string.Join(",",primes));
                HashSet<string> result = new HashSet<string>();
            }
            List<string> results= new List<string>();
            for(int i = 0; i < primes.Count; i++)
            {
                int p=primes[i];
                for(int j = 0; j < primes.Count; j++)
                {
                    int q = primes[j];
                    for( int k = 0; k < primes.Count; k++)
                    {
                        int r = primes[k];
                        if (p + (q * r) == n)
                        {
                            HashSet<string> result = new HashSet<string>();
                            string res = $"{n}={p}+({q}*{r})";
                            if (!results.Contains(res)) results.Add(res);
                        }
                    }
                }
            }
            Console.WriteLine($"tamam halat haye momken braye {n}:");
            if (results.Count == 0)
            {
                Console.WriteLine($"Hich tarkibi az aadad aval braye {n} peyda nashod.");
            }
            else
            {
                foreach (var s in results) Console.WriteLine(s); Console.WriteLine(); 
                Console.WriteLine($"\n{results.Count} halat peyda shod.");
            }
            Console.ReadKey();
        }
         static bool IsP(int n)
         {
            if (n < 2) { return false; }

            for(int i = 2; i*i<=n; i++)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }
            return true;
         }
    }
}