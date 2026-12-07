using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.WarkentinMA.Sprint3.Task4.V30.Lib
{
    public class DataService : ISprint3Task4V30
    {
        public double Calculate(int startValue, int stopValue)
        {
            double res = 0;
            int x;
            int i = 0;
            for (x = startValue; x <= stopValue; x++)
            {
                
                if (x == 0)
                {
                    continue;
                }
                res += Math.Sin(x) / x;
                i++;
            }
            return Math.Round(res, 3);
        }
    }
}
