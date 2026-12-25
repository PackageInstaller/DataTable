using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GameEventPipeLarge : GameEventPipe
{
	protected Dictionary<EventCategory, List<IGameEventPipeListener>> m_listeners = new Dictionary<EventCategory, List<IGameEventPipeListener>>(EqualityComparer.m_eventCategoryComparer);

	public override void _0024KId(IGameEventPipeListener p1)
	{
		if (p1 == null)
		{
			return;
		}
		int categoryMask = (int)p1.GetCategoryMask();
		foreach (EventCategory item in EventPipeHelper._0024KHb()._0024LHb(categoryMask))
		{
			List<IGameEventPipeListener> list = _0024hHb(item);
			if (!list.Contains(p1))
			{
				list.Add(p1);
			}
		}
	}

	public override void _0024lId(IGameEventPipeListener p1)
	{
		if (p1 == null)
		{
			return;
		}
		int categoryMask = (int)p1.GetCategoryMask();
		foreach (EventCategory item in EventPipeHelper._0024KHb()._0024LHb(categoryMask))
		{
			_0024hHb(item).Remove(p1);
		}
	}

	public override void _0024LId(GameEvent p1)
	{
		int eventCategory = (int)p1.m_eventCategory;
		foreach (EventCategory item in EventPipeHelper._0024KHb()._0024LHb(eventCategory))
		{
			List<IGameEventPipeListener> collection = _0024hHb(item);
			List<IGameEventPipeListener> list = new List<IGameEventPipeListener>(200);
			list.AddRange(collection);
			foreach (IGameEventPipeListener item2 in list)
			{
				item2.OnEvent(p1);
			}
		}
	}

	protected List<IGameEventPipeListener> _0024hHb(EventCategory p1)
	{
		if (!m_listeners.TryGetValue(p1, out var value))
		{
			value = new List<IGameEventPipeListener>();
			m_listeners.Add(p1, value);
		}
		return value;
	}
}
