using System;

abstract class Notification
{
    public abstract void SendNotification();
}

class EmailNotification : Notification
{
    public override void SendNotification()
    {
        Console.WriteLine("Email notification sent successfully.");
    }
}

sealed class ImportantNotification : EmailNotification
{
    public void SendImportantNotification()
    {
        Console.WriteLine("Important notification sent.");
    }
}

class Program8
{
    static void Main()
    {
        EmailNotification email = new EmailNotification();
        email.SendNotification();

        ImportantNotification important = new ImportantNotification();
        important.SendNotification();
        important.SendImportantNotification();
    }
}