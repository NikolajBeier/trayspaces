using Microsoft.Extensions.Hosting;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Text;
using TraySpaces.Interfaces;
using TraySpaces.Shared.Models;
using WorkspaceTrayManager.Interfaces;

namespace TraySpaces
{
    public class AppLifetimeManager
    {
        public AppLifetimeManager(IWorkspaceHandler ws, ITrayIconHandler tray, IEventBus eventBus, IHostApplicationLifetime lifetime)
        {
            WorkspaceHandler = ws;
            TrayIconHandler = tray;
            EventBus = eventBus;
            _lifetime = lifetime;

            EventBus.Subscribe<ShutdownApplicationEvent>((_) => ShutdownApplication());
        }

        public IWorkspaceHandler WorkspaceHandler { get; }
        public ITrayIconHandler TrayIconHandler { get; }
        public IEventBus EventBus { get; }
        private readonly IHostApplicationLifetime _lifetime;

        private void ShutdownApplication()
        {
            _lifetime.StopApplication();
        }
    }
}
