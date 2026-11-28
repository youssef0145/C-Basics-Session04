namespace assignment4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print the second price (index 1).
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);

            decimal[] prices = { 25.5m, 40.0m, 33.75m };
            Console.WriteLine(prices[1]);
            #endregion
        }
    }
}
