using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalChasingStrike : ActionProcessAttackBase
{
	public ActionProcessNormalChasingStrike(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_NormalChasingStrike;
	}
}
