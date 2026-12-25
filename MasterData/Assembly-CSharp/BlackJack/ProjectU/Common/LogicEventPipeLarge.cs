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

	public override void _0024zPC(ILogicEventListener p1)
	{
		int num = (int)p1._0024UPC();
		m_listeners[num].Add(p1);
	}

	public override void _0024ZPC(ILogicEventListener p1)
	{
		int num = (int)p1._0024UPC();
		m_listeners[num].Remove(p1);
	}

	public override void _0024aqC(LogicEvent p1)
	{
		int eventCategory = (int)p1.m_eventCategory;
		foreach (ILogicEventListener item in m_listeners[eventCategory])
		{
			item._0024vPC(p1);
		}
	}
}
