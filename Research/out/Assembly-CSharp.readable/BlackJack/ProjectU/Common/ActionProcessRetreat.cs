using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessRetreat : ActionProcess
{
	public bool m_isHaveEffect;

	public int m_effectId;

	public ActionProcessRetreat(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_Retreat;
	}
}
