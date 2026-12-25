using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class GameEventPipeWithCacheDefault : GameEventPipeWithCache
{
	protected List<IGameEventPipeListener> m_listenerList = new List<IGameEventPipeListener>();

	protected List<GameEvent> m_cachEvents = new List<GameEvent>();

	public override void _0024KId(IGameEventPipeListener p1)
	{
		if (p1 != null)
		{
			m_listenerList.Add(p1);
		}
	}

	public override void _0024lId(IGameEventPipeListener p1)
	{
		if (p1 != null)
		{
			m_listenerList.Remove(p1);
		}
	}

	public override void _0024LId(GameEvent p1)
	{
		EventCategory eventCategory = p1.m_eventCategory;
		List<IGameEventPipeListener> list = new List<IGameEventPipeListener>();
		list.AddRange(m_listenerList);
		foreach (IGameEventPipeListener item in list)
		{
			if ((item.GetCategoryMask() & eventCategory) != 0)
			{
				item.OnEvent(p1);
			}
		}
	}

	public override void _0024mId(GameEvent p1)
	{
		m_cachEvents.Add(p1);
	}

	public override void _0024MId()
	{
		if (m_cachEvents.Count <= 0)
		{
			return;
		}
		foreach (GameEvent cachEvent in m_cachEvents)
		{
			_0024LId(cachEvent);
		}
		m_cachEvents.Clear();
	}
}
