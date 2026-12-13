using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class LogicEventPipeLarge : LogicEventPipe
{
	protected List<ILogicEventListener>[] m_listeners = new List<ILogicEventListener>[32];

	public LogicEventPipeLarge()
	{
		for (int i = 0; i < m_listeners.Length; i++)
		{
			m_listeners[i] = new List<ILogicEventListener>();
		}
	}

	public override void _0024ApC(ILogicEventListener _1)
	{
		int num = (int)_1._0024wOC();
		m_listeners[num].Add(_1);
	}

	public override void _0024bpC(ILogicEventListener _1)
	{
		int num = (int)_1._0024wOC();
		m_listeners[num].Remove(_1);
	}

	public override void _0024BpC(LogicEvent _1)
	{
		int eventCategory = (int)_1.m_eventCategory;
		foreach (ILogicEventListener item in m_listeners[eventCategory])
		{
			item._0024WOC(_1);
		}
	}
}
