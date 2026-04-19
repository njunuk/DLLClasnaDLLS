using System.Diagnostics.Metrics;
using System.Linq.Expressions;
using static System.Runtime.InteropServices.JavaScript.JSType;
//classna
public class Message
{
    private string message = "Hello World!";
    public void Show() // я поняв що треба було формс мессаджбокс але вже по консольному буде
    {
        Console.Write(message);
    }
}

public class NumOps
{
    private int num;
    public void SetNum(int x)
    {
        num = x;
    }
    public bool isSimple()
    {
        if (num <= 1) { return false; }
        if (num == 2) { return true; }
        if (num % 2 == 0) { return false; }
        var boundary = (int)Math.Floor(Math.Sqrt(num));
        for (int i = 3; i <= boundary; i += 2)
        {
            if (num % i == 0) return false;
        }
        return true;
    }
    public bool isParne()
    {
        if (num % 2 == 0)
        {
            return true;
        }
        else { return false; }
    }
    public long Factorial()
    {
        if (num < 0) { return  0; }
        long x = 1;
        for (int i = 2; i <= num; i++)
            x *= i;
        return x;
    }
}
public class Drib
{
    private double up;
    private double down;
    public void setDrib(int u, int d)
    {
        up = u;
        down = d;
    }
    public double Result()
    {
        return up / down;
    }
    public void Add(Drib x)
    {
        double oldd = this.down;
        double oldxd = x.down;
        this.down = x.down * this.down;
        x.down = oldd*x.down;                 //meni ostalni operations len robiti
        x.up = x.up * (x.down / oldxd);
        this.up = this.up*(this.down/oldd);
        this.up += x.up;
    }
}
//dz
public class Geometry
{
    public int SquareArea(int side)
    {
        return side * side;
    }
    public int ReactangeArea(int side, int side2)
    {
        return side * side2;
    }
    public int Triangle(int side) //ideal truangle
    {
        return (side*side)/2;
    }
}

public class Textwork
{
    private string text;
    public void SetText(string text)
    {
        this.text = text;
    }
    public bool Palyndrome()
    {
        string txt = text;
        txt.ToLower();
        txt.Replace(" ", "");
        string rtxt = (string)txt.Reverse();
        if(txt == rtxt) { return true; }
        else
        {
            return false;
        }
    }
    public string Reverse()
    {
        string txt = (string)text.Reverse();
        txt.ToLower(); //shob legshe chitati
        return txt;
    }
    public int CountSpecialSymbols()
    {
        int cntr = 0;
        foreach (char x in text)
        {
            if (x == '!' || x == '?' || x == '.')
            {
                cntr += 1;
            }
        }
        return cntr;
    }
}
public class Checker
{
    private string x;
    public void SetX(string x)
    {
        this.x = x;
    }
    public bool Name()
    {
        foreach (char c in x)
        {
            if (char.IsDigit(c))
                return false;
        }
        return true;
    }
    public bool Age()
    {
        try
        {
            int y = int.Parse(x);
        }
        catch
        {
            return false;
        }
        return true;
    }
    public bool Number() //phone bez + 
    {
        try
        {
            int y = int.Parse(x);
        }
        catch
        {
            return false;
        }
        if(x.Length >=7 && x.Length <= 15)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool Email()
    {
        return x.Contains("@") && x.Contains(".");
    }
}
class Program
{
    public static void Main(string[] args)
    {

    }
}