using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCastSkill : ActionProcessAttackBase
{
	public ActionProcessCastSkill(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_CastSkill;
	}
}
