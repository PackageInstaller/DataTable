using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalChasingStrikeFast : ActionProcessAttackBase
{
	public ActionProcessNormalChasingStrikeFast(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_NormalChasingStrikeFast;
	}
}
