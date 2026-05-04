using System;
namespace ConsoleApp1;

class Program
{
    static void Main()
    {
        var conveyor = new Conveyor();
        var loader = new Loader();
        var mechanic = new MechanicHandler();

        conveyor.OnMessage += Console.WriteLine;
        loader.OnMessage += Console.WriteLine;
        mechanic.RepairEvent += Console.WriteLine;

        conveyor.NoMaterials += () => loader.Load(conveyor);

        conveyor.Broken += () => mechanic.Repair(conveyor);

        conveyor.Start();

    }
}