using System;

class Program
{
    // این متد بازگشتی ب.م.م رو حساب می‌کنه
    static int beman(int a, int b)
    {
        if (b == 0)
            return a;
        else
            return beman(b, a % b);   // الگوریتم اقلیدس
    }

    static void Main(string[] args)
    {
        Console.WriteLine("برنامه ب.م.م با روش بازگشتی");
        Console.WriteLine("---------------------------");

        Console.Write("عدد اول رو بده: ");
        int x = int.Parse(Console.ReadLine());

        Console.Write("عدد دوم رو بده: ");
        int y = int.Parse(Console.ReadLine());

        // اگه منفی باشن درستش می‌کنم
        x = Math.Abs(x);
        y = Math.Abs(y);

        // اگه یکی صفر باشه مستقیم جواب می‌دم
        if (x == 0) Console.WriteLine("ب.م.م = " + y);
        else if (y == 0) Console.WriteLine("ب.م.م = " + x);
        else
        {
            int javab = beman(x, y);
            Console.WriteLine("بزرگترین مقسوم علیه مشترک " + x + " و " + y + " میشه " + javab);
        }

        // اینو گذاشتم برنامه یه لحظه وایسه
        Console.WriteLine("\nتموم شد، یه دکمه بزن ببندم...");
        Console.ReadKey();
    }
}