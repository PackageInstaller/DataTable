using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExtraMove : ActorSkillNonNormalAttackBase
{
	public ActorSkillExtraMove(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		_0024NeA()._0024rI(m_conf.FuncParams.get_Item(0));
		m_owner._0024bab();
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		actionProcessAttackBase._0024KZA(m_owner._0024EbC());
		m_owner._0024WZA(m_owner, actionProcessAttackBase?.m_id ?? 0, 0);
		m_owner._0024bab();
	}
}
