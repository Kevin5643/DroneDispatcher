using DroneDispatcher;

namespace DroneDispatcher.Tests
{
    [TestClass]
    public class MaintenanceDroneTests
    {
        [TestMethod]
        public void Constructor_SetsExpectedInitialState()
        {
            // Arrange & Act
            MaintenanceDrone drone = new MaintenanceDrone("DRN-Fixit");

            // Assert
            Assert.AreEqual("DRN-Fixit", drone.DroneID);
            Assert.AreEqual(10, drone.Speed);
            Assert.AreEqual(100, drone.BatteryLevel);
            Assert.AreEqual(5, drone.RepairKits);
        }

        [TestMethod]
        public void PerformRepair_WithKitsAvailable_ReducesRepairKitsByOne()
        {
            // Arrange
            MaintenanceDrone drone = new MaintenanceDrone("DRN-Fixit");

            // Act
            drone.PerformRepair();

            // Assert
            Assert.AreEqual(4, drone.RepairKits);
        }

        [TestMethod]
        public void PerformRepair_CalledMoreTimesThanAvailableKits_DoesNotDropBelowZero()
        {
            // Arrange
            MaintenanceDrone drone = new MaintenanceDrone("DRN-Fixit");

            // Act - drone only has 5 repair kits, call PerformRepair 8 times
            for (int i = 0; i < 8; i++)
            {
                drone.PerformRepair();
            }

            // Assert
            Assert.AreEqual(0, drone.RepairKits);
        }

        [TestMethod]
        public void FactoryController_PerformMaintenance_OnlyAffectsMaintenanceDrones()
        {
            // Arrange
            FactoryController controller = new FactoryController();
            MaintenanceDrone maintenanceDrone = new MaintenanceDrone("DRN-Fixit");
            controller.AddDrone(new StandardDrone("DRN-Alpha"));
            controller.AddDrone(maintenanceDrone);

            // Act
            controller.PerformMaintenance();

            // Assert
            Assert.AreEqual(4, maintenanceDrone.RepairKits);
        }
    }
}
