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

	public GameEventDefault(GameEventIdDefine p1, int p2 = 0, int p3 = 0, int p4 = 0, int p5 = 0, int p6 = 0, int p7 = 0)
		: base(p1)
	{
		m_p1 = p2;
		m_p2 = p3;
		m_p3 = p4;
		m_p4 = p5;
		m_p5 = p6;
		m_p6 = p7;
	}
}
