using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCastSkill : ActionProcessAttackBase
{
	public ActionProcessCastSkill(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CastSkill;
	}
}
