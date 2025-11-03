using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using WorkspaceTrayManager.Interfaces;

namespace TraySpaces.Features.EventHub;

public class EventBus(ILogger<EventBus> logger) : IEventBus
{
    private readonly ILogger<EventBus> _logger = logger;
  private readonly ConcurrentDictionary<Type, List<Delegate>> _subscribers = new();

    public void Publish<TEvent>(TEvent eventData)
    {
        if (_subscribers.TryGetValue(typeof(TEvent), out var handlers))
        {
            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug("[Bus] Publishing {EventType} to {HandlersAmount} handlers", typeof(TEvent).Name, handlers.Count);
            foreach (var handler in handlers)
            {
                try
                {
                    ((Action<TEvent>)handler)(eventData);
                }
                catch (Exception ex)
                {
                    if(_logger.IsEnabled(LogLevel.Error))
                        _logger.LogError("[Bus] Handler threw: {Message}", ex.Message);
                }
            }
        }
        else
        {
            if(_logger.IsEnabled(LogLevel.Warning))
                _logger.LogWarning("[Bus] No subscribers for {EventName}", typeof(TEvent).Name);
        }
    }

    public void Subscribe<TEvent>(Action<TEvent> handler)
    {
        if(_logger.IsEnabled(LogLevel.Debug))
            _logger.LogDebug("[Bus] New subscriber for event {Event}", typeof(TEvent).Name);
    _subscribers.AddOrUpdate(
        typeof(TEvent),
        _ => [handler],
        (_, list) =>
        {
          lock (list)
          {
            list.Add(handler);
            return list;
          }
        });
  }

  public void Unsubscribe<TEvent>(Action<TEvent> handler)
  {
    if (_subscribers.TryGetValue(typeof(TEvent), out var list))
    {
      lock (list)
      {
        list.Remove(handler);
      }
    }
  }
}
