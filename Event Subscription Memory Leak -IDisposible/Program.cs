var publisher = NotificationCenter.Instance;

using (var listener = new TemporaryListener(publisher, 1))
{
    listener.Start();

    publisher.SendNotification("System update");
}

public class NotificationCenter
{
    private static readonly NotificationCenter _instance = new();

    public static NotificationCenter Instance => _instance;

    public event Action<string>? NotificationSent;

    public void SendNotification(string message)
    {
        NotificationSent?.Invoke(message);
    }
}

public sealed class TemporaryListener : IDisposable
{
    private readonly NotificationCenter _publisher;
    private readonly int _id;
    private readonly byte[] _buffer;

    private bool _subscribed;
    private bool _disposed;

    public TemporaryListener(
        NotificationCenter publisher,
        int id)
    {
        _publisher = publisher;
        _id = id;
        _buffer = new byte[256 * 1024];
    }

    public void Start()
    {
        if (_disposed)
            throw new ObjectDisposedException(
                nameof(TemporaryListener));

        if (_subscribed)
            return;

        _publisher.NotificationSent += OnNotificationReceived;

        _subscribed = true;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        if (_subscribed)
        {
            _publisher.NotificationSent -= OnNotificationReceived;

            _subscribed = false;
        }

        _disposed = true;
    }

    private void OnNotificationReceived(string message)
    {
        Console.WriteLine(
            $"Listener {_id} received: {message}");
    }
}