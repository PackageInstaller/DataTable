using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalChasingStrikeFast : ActionProcessAttackBase
{
	public ActionProcessNormalChasingStrikeFast(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_NormalChasingStrikeFast;
	}
}
