# RecursiveGCD
RecursiveGCD

A simple C# console application that calculates the Greatest Common Divisor (GCD) of two integers using the recursive Euclidean algorithm.

🚀 Features

Calculates GCD recursively

Uses the Euclidean Algorithm

Handles negative numbers

Handles zero inputs

Clean and beginner-friendly implementation

📌 Code Example
```csharp

static int beman(int a, int b)
{
    if (b == 0)
        return a;
    else
        return beman(b, a % b);
}

```
▶️ How It Works

The Euclidean algorithm repeatedly applies:
```csharp
GCD(a, b) = GCD(b, a % b)
```

The process continues until b becomes zero.
The remaining a is the GCD.

📁 Project Structure
```csharp
RecursiveGCD/
 ├── Program.cs
 └── README.md
```
▶️ How to Run
Clone the repository:
```csharp
git clone https://github.com/BEhsaRasouli/RecursiveGCD.git
```
Build and run:
```csharp
dotnet run
```


Or open the project in Visual Studio and run it.

📝 License

This project is licensed under the MIT License.
