using Assignment6._3._1;

var callQueue = new LinkedQueue<Customer>();

Console.WriteLine("Incoming calls...");

Customer[] incomingCalls =
{
    new Customer("Chris", "123-4141"),
    new Customer("John", "123-1234"),
    new Customer("Jason", "123-1313")
};

foreach (Customer caller in incomingCalls)
{
    callQueue.Enqueue(caller);
    Console.WriteLine($"{caller} was added to queue.");
}

Console.WriteLine($"\nNext call in queue: {callQueue.Peek()}");
Console.WriteLine("\nAnswering calls...");

while (!callQueue.IsEmpty())
{
    Customer currentCall = callQueue.Dequeue();
    Console.WriteLine($"Now answering: {currentCall}");
    Console.WriteLine($"{callQueue.Count} currently in queue.");
}

Console.WriteLine("\nAll incoming calls are answered. Great job");
