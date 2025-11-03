namespace WorkspaceTrayManager.Interfaces;

public interface IEventBus
{
  void Publish<TEvent>(TEvent eventData);
  void Subscribe<TEvent>(Action<TEvent> eventHandler);
}
