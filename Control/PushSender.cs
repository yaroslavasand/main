public class PushSender : ISender
{
    public SenderType Type => SenderType.Push;
    public string ApiKey { get; set; }
    
    public PushSender(string apiKey)
    {
        ApiKey = apiKey;
    }
    
    public void Send(string message, string recipient)
    {
        if (!Validate(recipient))
            throw new ArgumentException($"Invalid recipient: {recipient}");
        
        string json = $"{{\"to\": \"{recipient}\", \"data\": \"{message}\"}}";
        Console.WriteLine($"Push: {json}");
    }
    
    public bool Validate(string recipient)
    {
        return !string.IsNullOrEmpty(recipient);
    }
}