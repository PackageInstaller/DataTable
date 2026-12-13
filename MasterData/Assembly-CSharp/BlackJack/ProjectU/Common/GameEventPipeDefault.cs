using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GameEventPipeDefault : GameEventPipe
{
	protected List<IGameEventPipeListener> m_listenerList = new List<IGameEventPipeListener>();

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
		List<IGameEventPipeListener> list = new List<IGameEventPipeListener>(200);
		list.AddRange(m_listenerList);
		foreach (IGameEventPipeListener item in list)
		{
			if ((item.GetCategoryMask() & eventCategory) != 0)
			{
				item.OnEvent(_1);
			}
		}
	}
}
