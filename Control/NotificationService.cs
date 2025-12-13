public class NotificationService
{
    private Dictionary<SenderType, ISender> _senders;
    
    public NotificationService(IEnumerable<ISender> senders)
    {
        _senders = new Dictionary<SenderType, ISender>();
        
        foreach (var sender in senders)
        {
            _senders[sender.Type] = sender;
        }
    }
    
    public void Notify(SenderType type, string message, string recipient)
    {
        if (_senders.TryGetValue(type, out ISender sender))
        {
            sender.Send(message, recipient);
        }
        else
        {
            Console.WriteLine($"No sender for type: {type}");
        }
    }
}