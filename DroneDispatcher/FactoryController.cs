using System;
using System.Collections.Generic;

namespace DroneDispatcher
{
    public class FactoryController
    {
        private List<BaseDrone> droneFleet;
        private CsvLogger logger;

        public FactoryController()
        {
            droneFleet = new List<BaseDrone>();
            logger = new CsvLogger();
        }

        public void AddDrone(BaseDrone drone)
        {
            droneFleet.Add(drone);
        }

        public void DispatchAll(string targetLocation, int distance)
        {
            Console.WriteLine($"\n--- Dispatching Fleet to {targetLocation} ---");

            for (int droneNumber = 0; droneNumber < droneFleet.Count; droneNumber++)
            {
                BaseDrone currentDrone = droneFleet[droneNumber];
                currentDrone.FlyTo(targetLocation, distance);
                logger.LogDispatch(currentDrone.DroneID, targetLocation);
            }
        }

        public void PerformMaintenance()
        {
            Console.WriteLine("\n--- Running Maintenance Checks ---");

            foreach (BaseDrone drone in droneFleet)
            {
                if (drone is MaintenanceDrone maintenanceDrone)
                {
                    maintenanceDrone.PerformRepair();
                }
            }
        }
    }
}