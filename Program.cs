using System;
using System.Globalization;

class Program
{
    // Dung InvariantCulture de luon hien thi dau cham thap phan
    static readonly IFormatProvider Fmt = CultureInfo.InvariantCulture;

    static void Main()
    {
        Console.Write("Nhap he so a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Nhap he so b: ");
        double b = double.Parse(Console.ReadLine()!);

        Console.Write("Nhap he so c: ");
        double c = double.Parse(Console.ReadLine()!);

        Console.WriteLine(Solve(a, b, c));
    }

    // ------------------------------------------------------------
    //  Giai va bien luan phuong trinh bac 2: ax^2 + bx + c = 0
    // ------------------------------------------------------------
    static string Solve(double a, double b, double c)
    {
        // ── Truong hop a = 0: phuong trinh bac nhat bx + c = 0 ──
        if (a == 0)
        {
            if (b == 0)
                return c == 0
                    ? "Phuong trinh vo so nghiem."
                    : "Phuong trinh vo nghiem.";

            double x = -c / b;
            return $"Phuong trinh bac nhat, nghiem: x = {x.ToString("F2", Fmt)}";
        }

        // ── a != 0: tinh delta = b^2 - 4ac ──
        double delta = b * b - 4 * a * c;

        if (delta > 0)
        {
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
            return $"Phuong trinh co 2 nghiem phan biet:\n" +
                   $"  x1 = {x1.ToString("F2", Fmt)}\n" +
                   $"  x2 = {x2.ToString("F2", Fmt)}";
        }
        else if (delta == 0)
        {
            double x = -b / (2 * a);
            return $"Nghiem kep: x = {x.ToString("F2", Fmt)}";
        }
        else
        {
            return "Phuong trinh vo nghiem (delta < 0).";
        }
    }
}
