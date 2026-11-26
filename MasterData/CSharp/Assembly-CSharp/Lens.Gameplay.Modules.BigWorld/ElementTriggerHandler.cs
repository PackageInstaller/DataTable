using System;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class ElementTriggerHandler
{
	[BlackList]
	public EventListHandler<ElementTriggerDataBase> m_triggerEventElementHandler = new EventListHandler<ElementTriggerDataBase>();

	public void BroadElementTriggerEvent(ElementTriggerDataBase triggerDataBase)
	{
		m_triggerEventElementHandler.Invoke(triggerDataBase);
	}

	public void RemoveElementTriggerHandle(Action<ElementTriggerDataBase> action)
	{
		m_triggerEventElementHandler.Remove(action);
	}

	public void RegisterElementTriggerHandler(Action<ElementTriggerDataBase> action)
	{
		m_triggerEventElementHandler.Add(action);
	}

	public void Clear()
	{
		m_triggerEventElementHandler?.Clear();
	}
}
