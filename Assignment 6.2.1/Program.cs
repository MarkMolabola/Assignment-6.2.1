namespace Assignment_6._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //MyStack<int> stack = new MyStack<int>(5);
            MyStack<int> stack = new MyStack<int>();

            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            stack.Push(40);
            stack.Push(50);
            stack.Display();


            Console.WriteLine("Top element: " + stack.Peek());
            
            Console.WriteLine($"Popped element: {stack.Pop()} ");
            Console.WriteLine($"Popped element: {stack.Pop()} ");

            Console.WriteLine("Top element after popping: " + stack.Peek());
            
            stack.Display();


        }
    }
}
