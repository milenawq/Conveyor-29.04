using System;

namespace ConsoleApp1;

public class Loader
{
    public event Action<string> OnMessage;

    public void Load(Conveyor conveyor)
    {
        OnMessage?.Invoke("Завантажувач привіз матеріали");
        conveyor.AddMaterials(5);
    }
}
