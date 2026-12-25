using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalDoubleHit : ActionProcessAttackBase
{
	public ActionProcessNormalDoubleHit(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_NormalDoubleHit;
	}
}
