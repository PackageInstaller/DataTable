using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class EnumableGameEvent : GameEventDefault
{
	public readonly List<int> m_param = new List<int>();

	public EnumableGameEvent(GameEventIdDefine p1, int p2 = 0, int p3 = 0, int p4 = 0, int p5 = 0, int p6 = 0, int p7 = 0, List<int> p8 = null)
		: base(p1, p2, p3, p4, p5, p6, p7)
	{
		if (p8 != null)
		{
			m_param.AddRange(p8);
		}
	}
}
