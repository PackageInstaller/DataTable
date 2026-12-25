using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExtraAction : ActorSkillExtraMove
{
	public ActorSkillExtraAction(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		BattleActorChar battleActorChar = _0024qeA();
		bool flag = battleActorChar._0024Ibd();
		battleActorChar._0024tI(m_conf.FuncParams.get_Item(0));
		m_env._0024ERC()._0024hAb();
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		actionProcessAttackBase._0024Qab(m_owner._0024wgC());
		if (!flag)
		{
			_0024ZuC(actionProcessAttackBase.m_id);
		}
		m_env._0024ERC()._0024hAb();
	}

	protected virtual void _0024ZuC(int p1)
	{
		m_owner._0024dAb(m_owner, p1, 0);
	}
}
