using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExtraActive : ActorSkillNonNormalAttackBase
{
	public ActorSkillExtraActive(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget is BattleActorChar battleActorChar && battleActorChar._0024lIC())
			{
				if (battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
				{
					_0024rdA()._0024Jab(battleActorChar, ProcessImmuneType.ExtraActive);
					return;
				}
				list.Add(skillPipeTarget);
				battleActorChar._0024qI(_1: false, m_owner);
			}
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		if (actionProcessAttackBase != null)
		{
			foreach (BattleActorBase item in list)
			{
				actionProcessAttackBase._0024mZA(item._0024AFC());
			}
		}
		int num = actionProcessAttackBase?.m_id ?? 0;
		foreach (BattleActorBase item2 in list)
		{
			_0024WfA(item2 as BattleActorChar, num);
		}
		m_owner._0024Cab();
	}

	private void _0024WfA(BattleActorChar _1, int _1)
	{
		m_owner._0024zZA(m_owner, _1, _1, 0);
	}
}
