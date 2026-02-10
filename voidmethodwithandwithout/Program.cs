using static voidmethodwithandwithout.Addition;

namespace voidmethodwithandwithout
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                myclass mc = new myclass();
                mc.display();
                mc.Add(10, 20);
                Console.ReadLine();
            }
        }
    }
}
