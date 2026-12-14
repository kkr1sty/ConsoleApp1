using System.Reflection.Metadata;

public interface INotifier
{
    void Send(string message); // нет тела {} и нет модификаторов доступа
}

public class EmailNotifier : INotifier
{
    public void Send(string message)
    {
        Console.WriteLine($"EMAIL читателю: {message}");
    }
}

public class SmSNotifier : INotifier
{
    public void Send(string message)
    {
        Console.WriteLine($"SMS читателю: {message}");
    }
}

public class PushNotifier : INotifier
{
    public void Send(string message)
    {
        Console.WriteLine($"PUSH читателю: {message}");
    }
}


public class NotificationService
{
    // Зависимость от АБСТРАКЦИИ (INotifier), а не от конкретной реализации
    public void NotifyReader(INotifier notifier, string message)
    {
        Console.WriteLine("Начинаю процесс уведомления...");
        notifier.Send(message);
        Console.WriteLine("Уведомление отправлено.");
    }
}

class Program
{
        static void Main()
        {
           
            List<INotifier> notifiers = new List<INotifier>
        {
            new EmailNotifier(),
            new SmSNotifier(),
            new PushNotifier()
        };

            NotificationService service = new NotificationService();


            foreach (INotifier notifier in notifiers)
            {
                service.NotifyReader(notifier, "Книга ждёт вас на полке");
            }
        }
    }









