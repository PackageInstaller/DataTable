using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalAttackFast : ActionProcessAttackBase
{
	public ActionProcessNormalAttackFast(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_NormalAttackFast;
	}
}
