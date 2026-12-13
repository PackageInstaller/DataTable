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

	public LogicEventDefault(LogicEventCategory _1, LogicEventIDDefine _1, int _1 = 0, int _1 = 0, int _1 = 0, int _1 = 0, int _1 = 0, int _1 = 0)
		: base(_1, _1)
	{
		m_p1 = _1;
		m_p2 = _1;
		m_p3 = _1;
		m_p4 = _1;
		m_p5 = _1;
		m_p6 = _1;
	}
}
