using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GameEventDefault : GameEvent
{
	public int m_p1;

	public int m_p2;

	public int m_p3;

	public int m_p4;

	public int m_p5;

	public int m_p6;

	public GameEventDefault(GameEventIdDefine _1, int _1 = 0, int _1 = 0, int _1 = 0, int _1 = 0, int _1 = 0, int _1 = 0)
		: base(_1)
	{
		m_p1 = _1;
		m_p2 = _1;
		m_p3 = _1;
		m_p4 = _1;
		m_p5 = _1;
		m_p6 = _1;
	}
}
