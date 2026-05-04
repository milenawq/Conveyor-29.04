using System;

namespace ConsoleApp1;

interface IMechanic
{
    event Action<string> RepairEvent;
    void Repair(Conveyor conveyor);
}

public class MechanicHandler : IMechanic
{
    public event Action<string> RepairEvent;

    public void Repair(Conveyor conveyor)
    {
        RepairEvent?.Invoke("Механік вже починає ремонт, зачекайте...");
        Thread.Sleep(1000);
        RepairEvent?.Invoke("Ремонт завершено!");
    }
}
