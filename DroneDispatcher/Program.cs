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

            // Add a maintenance drone to the fleet
            controller.AddDrone(new MaintenanceDrone("DRN-Fixit"));

            // Attempt to dispatch the fleet
            controller.DispatchAll("Assembly Line B", 20);

            // Run maintenance checks - call this more times than there are repair kits
            // to demonstrate the "out of repair kits" case as well
            for (int i = 0; i < 6; i++)
            {
                controller.PerformMaintenance();
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}