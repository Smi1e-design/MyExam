namespace ClassDemo;

public class Mathhhhh
{

public double PI=3.14;
public double E=2.71;


  public double Abs(double value)
    {
      return System.Math.Abs(value);
    }
    public float Abs(float a)
    {

        return  System.Math.Abs(a);
    }
    public int Abs(int a)
    {
        return System.Math.Abs(a);
    }
   public double Pow(double a, double b)
   {
    if (b==0)
        {
            return 1;
        }
    return System.Math.Pow(a,b);
   }
   public double Sqrt(int a)
    {
        return System.Math.Sqrt(a);
    }
    public int Max(int a, int b)
    {
        return System.Math.Max(a,b);
    }
   public int Min(int a, int b)
    {
        return System.Math.Min(a,b);
    }

}