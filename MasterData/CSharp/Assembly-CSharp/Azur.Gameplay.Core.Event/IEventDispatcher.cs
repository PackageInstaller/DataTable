using System;

namespace Azur.Gameplay.Core.Event;

public interface IEventDispatcher<T> where T : Enum
{
	public delegate void Listener(T id, VarList args);

	void RegisterEvent(T eventEnum, Listener listener);

	void UnregisterEvent(T eventEnum, Listener listener);

	void ClearEvents();

	void DispatchEvent(T eventEnum, VarList varList = null);
}
