using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExtraAction : ActorSkillExtraMove
{
	public ActorSkillExtraAction(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		_0024LeA()._0024tI(m_conf.FuncParams.get_Item(0));
		m_env._0024gQC()._0024Cab();
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		actionProcessAttackBase._0024mZA(m_owner._0024AFC());
		_0024ZtC(actionProcessAttackBase.m_id);
		m_env._0024gQC()._0024Cab();
	}

	protected virtual void _0024ZtC(int _1)
	{
		m_owner._0024YZA(m_owner, _1, 0);
	}
}
