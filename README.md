# QuadraticEquation — Giai Phuong Trinh Bac 2 (C#)

[![GitHub](https://img.shields.io/badge/GitHub-QuadraticEquation-blue?logo=github)](https://github.com/phmthnh/QuadraticEquation)

🔗 **Repo:** https://github.com/phmthnh/QuadraticEquation

Ung dung console C# giai va bien luan phuong trinh bac 2: **ax² + bx + c = 0**

Su dung cau truc `if-else if-else` day du va `Math.Sqrt()`.

## Tinh nang

- Xu ly truong hop `a = 0` (phuong trinh bac nhat `bx + c = 0`)
- Khi `a != 0`, tinh delta `Δ = b² - 4ac`:
  - `Δ > 0`: 2 nghiem phan biet
  - `Δ = 0`: nghiem kep
  - `Δ < 0`: vo nghiem
- Ket qua hien thi dau **cham** thap phan (`InvariantCulture`)

## Chay chuong trinh

```bash
dotnet run
```

## Test Cases

| a | b  | c | Ket qua                              |
|---|----|---|---------------------------------------|
| 1 | -3 | 2 | x1 = 2.00, x2 = 1.00                 |
| 1 | -2 | 1 | Nghiem kep: x = 1.00                  |
| 1 |  1 | 1 | Phuong trinh vo nghiem (delta < 0)    |
| 0 |  2 |-6 | Phuong trinh bac nhat, nghiem: x = 3.00|

## Logic chinh

```csharp
// Truong hop a = 0
if (a == 0)
{
    // bx + c = 0
}

// a != 0: tinh delta
double delta = b * b - 4 * a * c;

if (delta > 0)
{
    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
}
else if (delta == 0)
{
    double x = -b / (2 * a);  // Nghiem kep
}
else
{
    // Vo nghiem
}
```

## Yeu cau

- .NET 8 SDK tro len: https://aka.ms/dotnet/download

## Cau truc

```
QuadraticEquation/
├── Program.cs                  # Source code chinh
├── QuadraticEquation.csproj    # Project file
└── README.md
```
