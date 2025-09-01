namespace Homework1_WK5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Task1

            //Console.WriteLine("Please Enter A Number:");
            //var number = Convert.ToInt32(Console.ReadLine());
            //if (number % 5 == 0)
            //{
            //    Console.WriteLine("Yes");
            //}
            //else
            //{
            //    Console.WriteLine("No");
            //}

            #endregion


            #region Task2

            //Console.WriteLine("Enter X:");
            //var x = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Enter Y:");
            //var y = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine(x + y);

            //if (x > y)
            //{
            //    Console.WriteLine(x - y);
            //}
            //else
            //{
            //    Console.WriteLine(y - x);
            //}

            //Console.WriteLine(x * y);

            //if (x > y)
            //{
            //    if (y == 0)
            //    {
            //        Console.WriteLine("Not Allowed To Divide By Zero");
            //    }
            //    else
            //    {
            //        Console.WriteLine(x / y);
            //    }
            //}
            //else if (x < y)
            //{
            //    if (x == 0)
            //    {
            //        Console.WriteLine("Not Allowed To Divide By Zero");
            //    }
            //    else
            //    {
            //        Console.WriteLine(y / x);
            //    }
            //}

            #endregion


            #region Task3

            //Console.WriteLine("A:");
            //var a = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("B:");
            //var b = Convert.ToInt32(Console.ReadLine());

            //var c = a;
            //a = b;
            //b = c;

            //Console.WriteLine($"A = {a}");
            //Console.WriteLine($"B = {b}");

            #endregion


            #region Task4

            //Console.WriteLine("Enter A Number:");
            //var i = Convert.ToInt32(Console.ReadLine());

            //var n = 1;
            //while(n < 10)
            //{
            //    Console.WriteLine(i * n);
            //    n++;
            //}


            //Console.WriteLine("Enter A Number:");
            //var i = Convert.ToInt32(Console.ReadLine());

            //for (int j = 1; j < 10; j++) {
            //    Console.WriteLine(i * j);
            //}

            #endregion


            #region Task5

            Console.WriteLine("Enter A Number:");
            var n = Convert.ToInt32(Console.ReadLine());

            while (n > 1)
            {
                n--;
                if (n % 2 == 0)
                {
                    Console.WriteLine(n * n);
                }
            }

            #endregion
        }
    }
}
