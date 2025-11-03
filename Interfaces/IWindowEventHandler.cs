using TraySpaces.Features.WindowEvents.Types;
using TraySpaces.Shared.Models;

namespace WorkspaceTrayManager.Interfaces;

public interface IWindowEventHandler
{

}

public interface IEventParser
{
    public void ParseEvent(string eventData);
}
