using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExtraMove : ActorSkillNonNormalAttackBase
{
	public ActorSkillExtraMove(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		_0024qeA()._0024rI(m_conf.FuncParams.get_Item(0));
		m_owner._0024hAb();
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		actionProcessAttackBase._0024Qab(m_owner._0024wgC());
		m_owner._0024CAb(m_owner, actionProcessAttackBase?.m_id ?? 0, 0);
		m_owner._0024hAb();
	}
}
