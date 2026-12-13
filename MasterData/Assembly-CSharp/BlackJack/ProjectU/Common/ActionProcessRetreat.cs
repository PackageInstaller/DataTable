using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessRetreat : ActionProcess
{
	public bool m_isHaveEffect;

	public int m_effectId;

	public ActionProcessRetreat(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Retreat;
	}
}
