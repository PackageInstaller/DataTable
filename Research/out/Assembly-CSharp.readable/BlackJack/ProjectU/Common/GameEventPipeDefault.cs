using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GameEventPipeDefault : GameEventPipe
{
	protected List<IGameEventPipeListener> m_listenerList = new List<IGameEventPipeListener>();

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
		List<IGameEventPipeListener> list = new List<IGameEventPipeListener>(200);
		list.AddRange(m_listenerList);
		foreach (IGameEventPipeListener item in list)
		{
			if ((item.GetCategoryMask() & eventCategory) != 0)
			{
				item.OnEvent(p1);
			}
		}
	}
}
