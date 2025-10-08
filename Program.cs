namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            //Console.WriteLine();


            string input;

            input = Console.ReadLine();

            int r = Convert.ToInt32(input);



            string input1;

            input1 = Console.ReadLine();

            int k = Convert.ToInt32(input);


            Console.WriteLine(Sum(r, k));



            //分析函式1.回傳值int 2.帶入參數int num1, int num2
            int Sum(int num1, int num2)
            {
                //1.輸入  
                //int num1, int num2


                //2.處理
                int towNum;
                towNum = num1 + num2;

                //3.輸出
                int result;
                result = towNum;

                return result;
            }
        }
    }
}
