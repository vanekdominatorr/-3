using System;

// Подсистема: BIOS
class BIOS
{
    public void Execute()
    {
        Console.WriteLine("[BIOS]: Выполнение POST...");
    }
}

// Подсистема: Проверка оборудования
class HardwareChecks
{
    public void CheckMemory()
    {
        Console.WriteLine("[Hardware]: Проверка оперативной памяти...");
    }

    public void CheckDrives()
    {
        Console.WriteLine("[Hardware]: Проверка жестких дисков...");
    }
}

// Подсистема: Операционная система
class OperatingSystem
{
    public void Load()
    {
        Console.WriteLine("[OS]: Загрузка операционной системы...");
    }
}

// Фасад: ComputerFacade
class ComputerFacade
{
    private BIOS bios;
    private HardwareChecks hardware;
    private OperatingSystem os;

    public ComputerFacade()
    {
        bios = new BIOS();
        hardware = new HardwareChecks();
        os = new OperatingSystem();
    }

    public void Start()
    {
        Console.WriteLine("--- Запуск компьютера через Фасад ---");
        bios.Execute();
        hardware.CheckMemory();
        hardware.CheckDrives();
        os.Load();
        Console.WriteLine("--- Компьютер успешно запущен ---");
    }
}

// Клиентский код
class Program
{
    static void Main(string[] args)
    {
        ComputerFacade computer = new ComputerFacade();
        computer.Start();
    }
}