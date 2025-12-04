using System;

namespace Module8VectorsColors
{
    struct Vector3D
    {
        public double X, Y, Z;

        public Vector3D(double x, double y, double z){X=x; Y=y; Z=z;}

        public static Vector3D operator +(Vector3D a, Vector3D b) => new Vector3D(a.X+b.X, a.Y+b.Y, a.Z+b.Z);
        public static Vector3D operator -(Vector3D a, Vector3D b) => new Vector3D(a.X-b.X, a.Y-b.Y, a.Z-b.Z);
        public static Vector3D operator *(Vector3D a, double scalar) => new Vector3D(a.X*scalar, a.Y*scalar, a.Z*scalar);

        public override string ToString() => $"({X}, {Y}, {Z})";
    }

    struct DecimalNumber
    {
        public int Value;

        public DecimalNumber(int val){Value=val;}

        public string ToBinary() => Convert.ToString(Value,2);
        public string ToOctal() => Convert.ToString(Value,8);
        public string ToHex() => Convert.ToString(Value,16).ToUpper();
    }

    struct RGBColor
    {
        public byte R, G, B;

        public RGBColor(byte r, byte g, byte b){R=r; G=g; B=b;}

        public string ToHex() => $"#{R:X2}{G:X2}{B:X2}";

        public (double H, double S, double L) ToHSL()
        {
            double r = R/255.0, g=G/255.0, b=B/255.0;
            double max=Math.Max(r,Math.Max(g,b));
            double min=Math.Min(r,Math.Min(g,b));
            double h=0, s, l=(max+min)/2;
            if(max==min) h=0;
            else if(max==r) h = 60*((g-b)/(max-min))%360;
            else if(max==g) h = 60*((b-r)/(max-min)+2);
            else if(max==b) h = 60*((r-g)/(max-min)+4);
            s = max==min?0:(l>0.5?(max-min)/(2.0-max-min):(max-min)/(max+min));
            return (h<0?h+360:h, s, l);
        }

        public (double C, double M, double Y, double K) ToCMYK()
        {
            double r=R/255.0, g=G/255.0, b=B/255.0;
            double k=1-Math.Max(r,Math.Max(g,b));
            double c=(1-r-k)/(1-k);
            double m=(1-g-k)/(1-k);
            double y=(1-b-k)/(1-k);
            if(k==1) return (0,0,0,1);
            return (c,m,y,k);
        }
    }

    class Program
    {
        static void Main()
        {
            Vector3D v1 = new Vector3D(1,2,3);
            Vector3D v2 = new Vector3D(4,5,6);
            Console.WriteLine(v1+v2);
            Console.WriteLine(v1-v2);
            Console.WriteLine(v1*2);

            DecimalNumber d = new DecimalNumber(255);
            Console.WriteLine(d.ToBinary());
            Console.WriteLine(d.ToOctal());
            Console.WriteLine(d.ToHex());

            RGBColor color = new RGBColor(255,0,128);
            Console.WriteLine(color.ToHex());
            var hsl = color.ToHSL();
            Console.WriteLine($"H:{hsl.H}, S:{hsl.S}, L:{hsl.L}");
            var cmyk = color.ToCMYK();
            Console.WriteLine($"C:{cmyk.C}, M:{cmyk.M}, Y:{cmyk.Y}, K:{cmyk.K}");
        }
    }
}
