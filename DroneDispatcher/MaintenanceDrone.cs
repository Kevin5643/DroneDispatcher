using System;

namespace DroneDispatcher
{
    public class MaintenanceDrone : BaseDrone
    {
        public int RepairKits { get; private set; }

        public MaintenanceDrone(string id) : base(id, 10)
        {
            RepairKits = 5;
        }

        public void PerformRepair()
        {
            if (RepairKits == 0)
            {
                Console.WriteLine("Error: Out of repair kits.");
                return;
            }

            RepairKits--;
            Console.WriteLine($"Drone {DroneID} performed a repair. Repair kits remaining: {RepairKits}");
        }
    }
}
