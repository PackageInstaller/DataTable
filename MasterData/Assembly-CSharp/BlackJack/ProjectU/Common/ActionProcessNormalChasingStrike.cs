using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalChasingStrike : ActionProcessAttackBase
{
	public ActionProcessNormalChasingStrike(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_NormalChasingStrike;
	}
}
