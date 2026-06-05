using System;

class Square
{
    public int A { get; set; }

    public Square()
    {
        A = 1;
    }

    public Square(int a)
    {
        A = a >= 0 ? a : 0;
    }

    public override string ToString()
    {
        return $"Square: A = {A}";
    }

    public static Square operator ++(Square s)
    {
        return new Square(s.A + 1);
    }

    public static Square operator --(Square s)
    {
        return new Square(Math.Max(0, s.A - 1));
    }

    public static Square operator +(Square s, int value)
    {
        return new Square(s.A + value);
    }

    public static Square operator -(Square s, int value)
    {
        return new Square(Math.Max(0, s.A - value));
    }

    public static Square operator *(Square s, int value)
    {
        return new Square(s.A * value);
    }

    public static Square operator /(Square s, int value)
    {
        return new Square(value == 0 ? 0 : s.A / value);
    }

    public static bool operator >(Square a, Square b) => a.A > b.A;
    public static bool operator <(Square a, Square b) => a.A < b.A;
    public static bool operator >=(Square a, Square b) => a.A >= b.A;
    public static bool operator <=(Square a, Square b) => a.A <= b.A;

    public static bool operator ==(Square a, Square b)
    {
        return a.A == b.A;
    }

    public static bool operator !=(Square a, Square b)
    {
        return a.A != b.A;
    }

    public override bool Equals(object obj)
    {
        if (obj is Square s)
            return A == s.A;

        return false;
    }

    public override int GetHashCode()
    {
        return A.GetHashCode();
    }

    public static bool operator true(Square s)
    {
        return s.A != 0;
    }

    public static bool operator false(Square s)
    {
        return s.A == 0;
    }

    public static implicit operator Rectangle(Square s)
    {
        return new Rectangle(s.A, s.A);
    }

    public static implicit operator int(Square s)
    {
        return s.A;
    }
}

class Rectangle
{
    public int A { get; set; }
    public int B { get; set; }

    public Rectangle()
    {
        A = 1;
        B = 1;
    }

    public Rectangle(int a, int b)
    {
        A = a >= 0 ? a : 0;
        B = b >= 0 ? b : 0;
    }

    public override string ToString()
    {
        return $"Rectangle: A = {A}, B = {B}";
    }

    public static Rectangle operator ++(Rectangle r)
    {
        return new Rectangle(r.A + 1, r.B + 1);
    }

    public static Rectangle operator --(Rectangle r)
    {
        return new Rectangle(
            Math.Max(0, r.A - 1),
            Math.Max(0, r.B - 1));
    }

    public static Rectangle operator +(Rectangle r, int value)
    {
        return new Rectangle(r.A + value, r.B + value);
    }

    public static Rectangle operator -(Rectangle r, int value)
    {
        return new Rectangle(
            Math.Max(0, r.A - value),
            Math.Max(0, r.B - value));
    }

    public static Rectangle operator *(Rectangle r, int value)
    {
        return new Rectangle(r.A * value, r.B * value);
    }

    public static Rectangle operator /(Rectangle r, int value)
    {
        if (value == 0)
            return new Rectangle();

        return new Rectangle(r.A / value, r.B / value);
    }

    public static bool operator >(Rectangle a, Rectangle b)
    {
        return a.A * a.B > b.A * b.B;
    }

    public static bool operator <(Rectangle a, Rectangle b)
    {
        return a.A * a.B < b.A * b.B;
    }

    public static bool operator >=(Rectangle a, Rectangle b)
    {
        return a.A * a.B >= b.A * b.B;
    }

    public static bool operator <=(Rectangle a, Rectangle b)
    {
        return a.A * a.B <= b.A * b.B;
    }

    public static bool operator ==(Rectangle a, Rectangle b)
    {
        return a.A == b.A && a.B == b.B;
    }

    public static bool operator !=(Rectangle a, Rectangle b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        if (obj is Rectangle r)
            return A == r.A && B == r.B;

        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(A, B);
    }

    public static bool operator true(Rectangle r)
    {
        return r.A != 0 && r.B != 0;
    }

    public static bool operator false(Rectangle r)
    {
        return r.A == 0 || r.B == 0;
    }

    public static explicit operator Square(Rectangle r)
    {
        return new Square(Math.Min(r.A, r.B));
    }

    public static explicit operator int(Rectangle r)
    {
        return r.A * r.B;
    }
}

class Program
{
    static void Main()
    {
        Square s = new Square(5);
        Rectangle r = new Rectangle(4, 6);

        Console.WriteLine(s);
        Console.WriteLine(r);

        Rectangle r2 = s;
        Square s2 = (Square)r;

        Console.WriteLine(r2);
        Console.WriteLine(s2);

        int squareValue = s;
        int rectangleValue = (int)r;

        Console.WriteLine(squareValue);
        Console.WriteLine(rectangleValue);
    }
}