using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class LogicEventDefault : LogicEvent
{
	public int m_p1;

	public int m_p2;

	public int m_p3;

	public int m_p4;

	public int m_p5;

	public int m_p6;

	public object m_objP1;

	public object m_objP2;

	public object m_objP3;

	public LogicEventDefault()
	{
	}

	public LogicEventDefault(LogicEventCategory p1, LogicEventIDDefine p2, int p3 = 0, int p4 = 0, int p5 = 0, int p6 = 0, int p7 = 0, int p8 = 0)
		: base(p1, p2)
	{
		m_p1 = p3;
		m_p2 = p4;
		m_p3 = p5;
		m_p4 = p6;
		m_p5 = p7;
		m_p6 = p8;
	}
}
