namespace Ch12_2_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
               int x, y,z;
                string input;

                Console.WriteLine("請輸入第一個字");
                input = Console.ReadLine();
                x = Convert .ToInt32(input);

                Console.WriteLine("請輸入第二個字");
                input = Console.ReadLine();
                y = Convert.ToInt32(input);

                z = x / y;
            }
            catch(DivideByZeroException Ex)
            {
                Console.WriteLine("錯誤訊息");
                Console.WriteLine(Ex.ToString());
            }
            finally
            {
                Console.WriteLine("終於下課");
            }

            Console.ReadLine();







        }
    }
}
