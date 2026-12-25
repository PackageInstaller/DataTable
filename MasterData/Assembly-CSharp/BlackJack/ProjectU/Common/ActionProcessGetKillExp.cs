using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessGetKillExp : ActionProcess
{
	public int m_exp;

	public int m_score;

	public bool m_isUpgrade;

	public Grid2D m_location;

	public bool m_isFlush;

	public ActionProcessGetKillExp(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_GetKillExp;
	}
}
