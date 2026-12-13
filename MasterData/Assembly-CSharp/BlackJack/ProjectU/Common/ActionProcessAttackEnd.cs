using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessAttackEnd : ActionProcess
{
	public ActionProcessAttackEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_AttackEnd;
	}
}
