using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExtraMove : ActorSkillNonNormalAttackBase
{
	public ActorSkillExtraMove(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		_0024LeA()._0024rI(m_conf.FuncParams.get_Item(0));
		m_owner._0024Cab();
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		actionProcessAttackBase._0024mZA(m_owner._0024AFC());
		m_owner._0024yZA(m_owner, actionProcessAttackBase?.m_id ?? 0, 0);
		m_owner._0024Cab();
	}
}
