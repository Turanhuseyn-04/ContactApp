using MiniApp.Controllers;
using MiniApp.Models;
using MiniApp.Services;

ContactController contactController = new();
while (true)
{
    Console.WriteLine("1 - Create 2 - GetAll");
    Operation: string operationstr = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(operationstr))
    {
        Console.WriteLine("Input required:");
        goto Operation;
    }
    bool isCorrect = int.TryParse(operationstr, out int operation);
    if(!isCorrect)
    {
        Console.WriteLine("Wrong input format");
    }
    switch (operation)
    {
        case 1:
            contactController.ExecuteCreate();
            break;
        case 2:
            contactController.ExecuteGetAll();
            break;
        default:
            Console.WriteLine("Operation required");
            break;
    }
}
