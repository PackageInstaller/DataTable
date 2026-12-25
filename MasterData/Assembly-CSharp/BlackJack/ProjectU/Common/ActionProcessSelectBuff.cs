using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSelectBuff : ActionProcess
{
	public int m_level;

	public bool m_isLevelUp;

	public List<int> m_bufList = new List<int>();

	public ActionProcessSelectBuff(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SelectBuff;
	}
}
