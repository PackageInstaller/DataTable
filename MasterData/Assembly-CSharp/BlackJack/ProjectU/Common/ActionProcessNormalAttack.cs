using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalAttack : ActionProcessAttackBase
{
	public ActionProcessNormalAttack(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_NormalAttack;
	}
}
