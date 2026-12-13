using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessShieldBroken : ActionProcess
{
	public int m_brokenStage;

	public int m_hpChange;

	public ActionProcessShieldBroken(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ShieldBroken;
	}
}
