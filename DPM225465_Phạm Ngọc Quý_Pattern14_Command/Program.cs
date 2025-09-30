using System;
namespace DPM225465_Phạm_Ngọc_Quý_Pattern14_Command
{
    /// <summary>
    /// Command Design Pattern
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            // Create receiver, command, and invoker
            Receiver receiver = new Receiver();
            Command command = new ConcreteCommand(receiver);
            Invoker invoker = new Invoker();
            // Set and execute command
            invoker.SetCommand(command);
            invoker.ExecuteCommand();
            // Wait for user
            Console.ReadKey();
        }
    }
}

