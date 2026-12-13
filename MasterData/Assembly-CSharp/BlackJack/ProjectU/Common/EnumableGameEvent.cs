using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class EnumableGameEvent : GameEventDefault
{
	public readonly List<int> m_param = new List<int>();

	public EnumableGameEvent(GameEventIdDefine _1, int _1 = 0, int _1 = 0, int _1 = 0, int _1 = 0, int _1 = 0, int _1 = 0, List<int> _1 = null)
		: base(_1, _1, _1, _1, _1, _1, _1)
	{
		if (_1 != null)
		{
			m_param.AddRange(_1);
		}
	}
}
