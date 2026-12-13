using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExtraAction : ActorSkillExtraMove
{
	public ActorSkillExtraAction(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		_0024NeA()._0024tI(m_conf.FuncParams.get_Item(0));
		m_env._0024JmC()._0024bab();
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		actionProcessAttackBase._0024KZA(m_owner._0024EbC());
		_0024dpC(actionProcessAttackBase.m_id);
		m_env._0024JmC()._0024bab();
	}

	protected virtual void _0024dpC(int _1)
	{
		m_owner._0024xZA(m_owner, _1, 0);
	}
}
