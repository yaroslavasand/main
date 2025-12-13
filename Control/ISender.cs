public interface ISender
{
    SenderType Type { get; }  
    string ApiKey { get; set; }
    void Send(string message, string recipient);
    bool Validate(string recipient);
}