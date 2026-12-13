using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalAttack : ActionProcessAttackBase
{
	public ActionProcessNormalAttack(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_NormalAttack;
	}
}
