using System;

namespace Azur.Gameplay.UI;

public interface IModuleEventSystem<in T> : IUISystem where T : Enum
{
	void OnModuleEvent(UIEntity sender, T eve, BaseModuleEventArgs args = null);
}
public interface IModuleEventSystem<in T, in T1> : IUISystem where T : Enum where T1 : unmanaged
{
	void OnModuleEvent(UIEntity sender, T eve, T1 args);
}
