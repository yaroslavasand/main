public class EmailSender : ISender
{
    public SenderType Type => SenderType.Email;
    public string ApiKey { get; set; } 
    public string Subject { get; set; }
    
    public EmailSender(string apiKey, string subject = "Уведомление")
    {
        ApiKey = apiKey;
        Subject = subject;
    }
    
    public void Send(string message, string recipient)
    {
        if (!Validate(recipient))
            throw new ArgumentException($"Invalid email: {recipient}");
        
        Console.WriteLine($"Email to {recipient}: {message}");
    }
    
    public bool Validate(string recipient)
    {
        return !string.IsNullOrEmpty(recipient) && recipient.Contains("@");
    }
}