public static class SenderExtensions
{
    public static void Broadcast(this ISender sender, string msg, List<string> recipients)
    {
        foreach (var recipient in recipients)
        {
            sender.Send(msg, recipient);
        }
    }
}