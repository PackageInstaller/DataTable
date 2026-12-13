using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalDoubleHit : ActionProcessAttackBase
{
	public ActionProcessNormalDoubleHit(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_NormalDoubleHit;
	}
}
