using System;

namespace dateadd
{
    public class InputData
    {
        public DateTime Date { get; set; }
        public string Operation { get; set; }
        public string Unit { get; set; }
        public int Value { get; set; }

        public const string Days = "days";
        public const string Months = "months";
        public const string Add = "add";
        public const string Minus = "minus";
        public void CollectInputs()
        {
            Date = GetDate();
            Operation = GetOperation();
            Unit = GetUnit();
            Value = GetValue(Unit);
        }
        private DateTime GetDate()
        {
            DateTime date;
            while (true)
            {

                Console.WriteLine("Enter date in DD-MM-YYYY format:");
                var input = Console.ReadLine();

                if (DateTime.TryParseExact(input, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                {
                    return parsedDate;
                }

                Console.WriteLine("INVALID FORMAT!!! Try Again in dd-MM-yyyy Format");
            }
        
        }
        private static string GetOperation()
        {
            while (true)
            {
                Console.Write("Do you want to add or minus? : ");
                var operation = Console.ReadLine();

                if (operation == "add" || operation == "minus")
                {
                    return operation;
                }
                Console.WriteLine("INVALID INPUT!!! \n Enter 'add' or 'minus'");
            }
        }
        private static string GetUnit()
        {
            while (true)
            {
                Console.Write("Days or Months?: ");
                var unit = Console.ReadLine();
                if (unit == Days || unit == Months)
                {
                    return unit;
                }
                Console.WriteLine("INVALID INPUT!!! \n Enter 'days' or 'months'");
            }
        }
        private static int GetValue(string unit)
        {
            int value;
            while (true)
            {
                Console.Write($"Enter the number of {unit}: ");
                if (int.TryParse(Console.ReadLine(), out value) && value >= 0)
                {
                    return value;
                }
                Console.WriteLine("INVALID INPUT!!! \n Please enter a valid non-negative integer.");
            }
        }
        public DateTime CalculateDate(InputData input)
        {
            {
                if (input.Operation == Add)
                {
                    if (input.Unit == Days)
                    {
                        return input.Date.AddDays(input.Value);
                    }
                    else
                    {
                        return input.Date.AddMonths(input.Value);
                    }
                }
                else
                {
                    if (input.Unit == Days)
                    {
                        return input.Date.AddDays(input.Value);
                    }
                    else
                    {
                        return input.Date.AddMonths(input.Value);
                    }
                }
            }
        }
        public void DisplayResult(DateTime result)
        {
            var NewDate = result.ToString("dd/MM/yyyy");
            Console.WriteLine($"Resulting date: {NewDate}");
        }


    }
}
