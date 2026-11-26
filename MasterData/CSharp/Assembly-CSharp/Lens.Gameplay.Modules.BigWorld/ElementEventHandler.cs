using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class ElementEventHandler
{
	private EventListHandler<ElementEventInfo> m_elementEventHandler = new EventListHandler<ElementEventInfo>();

	private EventListHandler<bool> m_disableBackToCardEventHandler = new EventListHandler<bool>();

	public void BroadCastElementEvent(ElementEventInfo info)
	{
		m_elementEventHandler.Invoke(info);
	}

	public void RegisterElementEventHandler(Action<ElementEventInfo> action)
	{
		m_elementEventHandler.Add(action);
	}

	public void UnRegisterElementEventHandle(Action<ElementEventInfo> action)
	{
		m_elementEventHandler.Remove(action);
	}

	public void BroadCastDisableBackToCardEvent(bool info)
	{
		m_disableBackToCardEventHandler.Invoke(info);
	}

	public void RegisterDisableBackToCardEventHandler(Action<bool> action)
	{
		m_disableBackToCardEventHandler.Add(action);
	}

	public void UnRegisterDisableBackToCardEventHandle(Action<bool> action)
	{
		m_disableBackToCardEventHandler.Remove(action);
	}

	public void Clear()
	{
		m_elementEventHandler.Clear();
	}
}
