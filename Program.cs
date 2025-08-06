using System;

namespace dateadd
{
    internal class Program
    {
        static void Main()

        {
            var input = new InputData();
            input.CollectInputs();
            var result = input.CalculateDate(input);
            input.DisplayResult(result);
        }

       
    }
}