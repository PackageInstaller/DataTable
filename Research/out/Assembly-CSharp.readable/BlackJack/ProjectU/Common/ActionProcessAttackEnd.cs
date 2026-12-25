using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessAttackEnd : ActionProcess
{
	public ActionProcessAttackEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_AttackEnd;
	}
}
