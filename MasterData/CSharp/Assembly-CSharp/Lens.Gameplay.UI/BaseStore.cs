using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;

namespace Lens.Gameplay.UI;

public abstract class BaseStore
{
	public bool IsInitialized { get; private set; }

	public void SetInitialize()
	{
		IsInitialized = true;
	}

	public abstract void Initialize();

	public abstract void Clear();

	public void Reset()
	{
		IsInitialized = false;
	}
}
public abstract class BaseStore<T> : BaseStore, IEventDispatcher<T> where T : Enum
{
	private EventAdapter<T> m_eventAdapter;

	public void Dispatch(T eventEnum, VarList args = null)
	{
		DispatchEvent(eventEnum, args);
	}

	public void RegisterEvent(T eventEnum, IEventDispatcher<T>.Listener listener)
	{
		m_eventAdapter.RegisterEvent(eventEnum, listener);
	}

	public void UnregisterEvent(T eventEnum, IEventDispatcher<T>.Listener listener)
	{
		m_eventAdapter.UnregisterEvent(eventEnum, listener);
	}

	public void ClearEvents()
	{
		m_eventAdapter.ClearEvents();
	}

	public void DispatchEvent(T eventEnum, VarList args = null)
	{
		m_eventAdapter.DispatchEvent(eventEnum, args);
	}
}
