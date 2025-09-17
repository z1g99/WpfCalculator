namespace WpfCalculator;

public static class Utils
{
    public static decimal Power(int x, int y)
    {
        var result = 1.0m;
        
        if (y == 0) return result;
        
        if (y > 0)
        {
            for (var i = 0; i < y; i++)
            {
                result *= x;
            }
        }
        else
        {
            for (var i = 0; i > y; i--)
            {
                result /= x;
            }
        }

        return result;
    }
    
}