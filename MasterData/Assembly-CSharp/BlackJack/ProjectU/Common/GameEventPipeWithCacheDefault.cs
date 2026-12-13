using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class GameEventPipeWithCacheDefault : GameEventPipeWithCache
{
	protected List<IGameEventPipeListener> m_listenerList = new List<IGameEventPipeListener>();

	protected List<GameEvent> m_cachEvents = new List<GameEvent>();

	public override void _0024IHd(IGameEventPipeListener _1)
	{
		if (_1 != null)
		{
			m_listenerList.Add(_1);
		}
	}

	public override void _0024jHd(IGameEventPipeListener _1)
	{
		if (_1 != null)
		{
			m_listenerList.Remove(_1);
		}
	}

	public override void _0024JHd(GameEvent _1)
	{
		EventCategory eventCategory = _1.m_eventCategory;
		List<IGameEventPipeListener> list = new List<IGameEventPipeListener>();
		list.AddRange(m_listenerList);
		foreach (IGameEventPipeListener item in list)
		{
			if ((item.GetCategoryMask() & eventCategory) != 0)
			{
				item.OnEvent(_1);
			}
		}
	}

	public override void _0024kHd(GameEvent _1)
	{
		m_cachEvents.Add(_1);
	}

	public override void _0024KHd()
	{
		if (m_cachEvents.Count <= 0)
		{
			return;
		}
		foreach (GameEvent cachEvent in m_cachEvents)
		{
			_0024JHd(cachEvent);
		}
		m_cachEvents.Clear();
	}
}
