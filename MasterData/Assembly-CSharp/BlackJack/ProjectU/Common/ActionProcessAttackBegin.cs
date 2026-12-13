using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessAttackBegin : ActionProcess
{
	public bool m_ignoreCastProcess;

	public ActionProcessAttackBegin(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_AttackBegin;
	}
}
