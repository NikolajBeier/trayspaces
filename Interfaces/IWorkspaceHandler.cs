using System;
using System.Collections.Generic;
using System.Text;

namespace TraySpaces.Interfaces
{
    public interface IWorkspaceHandler
    {
        Dictionary<int, Workspace> GetWorkspaces();
        Workspace? GetWorkspace(int index);
        Workspace? GetWorkspace(Guid guid);
    }
}
