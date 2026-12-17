// Write a C# program to implement a stack by using array with push and pop operations

using Assignment6._2._1;

myStack stack = new myStack(5);

stack.Push(1);
stack.Push(2);
stack.Push(3);
stack.Push(4);
stack.Push(5);

Console.WriteLine("Current stack: ");
for (int i = 0; i <= stack.top; i++)
{
    Console.Write(stack.stackArray[i] + " ");
}
Console.WriteLine();

Console.WriteLine(stack.Pop());
Console.WriteLine(stack.Peek());
Console.WriteLine(stack.Pop());
Console.WriteLine(stack.Peek());

Console.WriteLine("Current stack: ");
for (int i = 0; i <= stack.top; i++)
{
    Console.Write(stack.stackArray[i] + " ");
}