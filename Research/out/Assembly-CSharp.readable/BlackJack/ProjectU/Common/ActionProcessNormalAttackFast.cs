using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalAttackFast : ActionProcessAttackBase
{
	public ActionProcessNormalAttackFast(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_NormalAttackFast;
	}
}
