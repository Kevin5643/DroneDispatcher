using System;

namespace DroneDispatcher
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Factory Drone Dispatch System Initialized ===");

            FactoryController controller = new FactoryController();

            // Add some standard drones to the fleet
            controller.AddDrone(new StandardDrone("DRN-Alpha"));
            controller.AddDrone(new StandardDrone("DRN-Beta"));
            controller.AddDrone(new StandardDrone("DRN-Gamma"));

            // Attempt to dispatch the fleet
            controller.DispatchAll("Assembly Line B", 20);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}