using System;
using System.Threading;
namespace ConsoleApp1;

public class Conveyor
{
    public int materials {get; private set;} = 10;
    private Random random = new Random();
    public event Action<string> OnMessage;
    public event Action NoMaterials;
    public event Action Broken;

    public void Start()
    {
        while (true)
        {
            Thread.Sleep(700);
            if (materials <= 0)
            {
                OnMessage?.Invoke($"Конвеєр зупинено. Закінчились матеріали.");
                NoMaterials?.Invoke();
                continue;
            }

            if (random.Next(0, 10) == 0) 
            {
                OnMessage?.Invoke($"Конвеєр зламався.");
                Broken?.Invoke();
                continue;
            }

            materials--;
            OnMessage?.Invoke($"Деталь виготовлено. Залишилось матеріалів: {materials}");
            
        }
    }
    public void AddMaterials(int amount)
    {
        materials += amount;
        OnMessage?.Invoke($"Додано матеріали: +{amount}");
    }

}
