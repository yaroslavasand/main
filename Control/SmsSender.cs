public class SmsSender : ISender
{
    public SenderType Type => SenderType.Sms;
    public string ApiKey { get; set; }
    
    public SmsSender(string apiKey)
    {
        ApiKey = apiKey;
    }
    
    public void Send(string message, string recipient)
    {
        if (!Validate(recipient))
            throw new ArgumentException($"Invalid phone: {recipient}");
        
        if (message.Length > 140)
            message = message.Substring(0, 137) + "...";
        
        Console.WriteLine($"SMS to {recipient}: {message}");
    }
    
    public bool Validate(string recipient)
    {
        return !string.IsNullOrEmpty(recipient) && 
               recipient.All(char.IsDigit) && 
               recipient.Length >= 10;
    }
}