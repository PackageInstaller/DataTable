using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class LogicEventPipeDefault : LogicEventPipe
{
	protected List<ILogicEventListener> m_listenerList = new List<ILogicEventListener>();

	public override void _0024ApC(ILogicEventListener _1)
	{
		m_listenerList.Add(_1);
	}

	public override void _0024bpC(ILogicEventListener _1)
	{
		m_listenerList.Remove(_1);
	}

	public override void _0024BpC(LogicEvent _1)
	{
		LogicEventCategory eventCategory = _1.m_eventCategory;
		foreach (ILogicEventListener listener in m_listenerList)
		{
			if ((listener._0024wOC() & eventCategory) != 0)
			{
				listener._0024WOC(_1);
			}
		}
	}
}
