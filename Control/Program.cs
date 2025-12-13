using System;
using System.Collections.Generic;

namespace NotificationCenter
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Notification Center Demo ---" +
                              "\n");
            
            var emailSender = new EmailSender("email_api_key_123", "Важное уведомление");
            var smsSender = new SmsSender("sms_api_key_456");
            var pushSender = new PushSender("push_api_key_789");
            
            
            ISender[] senders = { emailSender, smsSender, pushSender };
            
            
            var notificationService = new NotificationService(senders);
            
            
            
            Console.WriteLine("--- Тест 1: Отправка Email ---");
            notificationService.Notify(global::SenderType.Email, 
                "Добро пожаловать в " +
                "систему!", 
                "user@example.com");
            
            Console.WriteLine("\n--- Тест 2: Отправка SMS ---");
            notificationService.Notify(global::SenderType.Sms,
                "Ваш код подтверждения: 123456",
                "79123456789");
            
            Console.WriteLine("\n--- Тест 3: Отправка Push ---");
            notificationService.Notify(global::SenderType.Push,
                "У вас новое сообщение",
                "device_token_abc123");
            
            Console.WriteLine("\n--- Тест 4: Массовая рассылка ---");
            var recipients = new List<string>
            {
                "alice@mail.com",
                "bob@mail.com",
                "charlie@mail.com"
            };
            
            emailSender.Broadcast("Распродажа этой недели!", recipients);
            
            Console.WriteLine("\nКонец");
            Console.ReadKey();
        }
    }
}