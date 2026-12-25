using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class LogicEventPipeDefault : LogicEventPipe
{
	protected List<ILogicEventListener> m_listenerList = new List<ILogicEventListener>();

	public override void _0024zPC(ILogicEventListener p1)
	{
		m_listenerList.Add(p1);
	}

	public override void _0024ZPC(ILogicEventListener p1)
	{
		m_listenerList.Remove(p1);
	}

	public override void _0024aqC(LogicEvent p1)
	{
		LogicEventCategory eventCategory = p1.m_eventCategory;
		foreach (ILogicEventListener listener in m_listenerList)
		{
			if ((listener._0024UPC() & eventCategory) != 0)
			{
				listener._0024vPC(p1);
			}
		}
	}
}
