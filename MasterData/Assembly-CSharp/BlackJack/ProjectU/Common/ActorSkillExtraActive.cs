using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExtraActive : ActorSkillNonNormalAttackBase
{
	public ActorSkillExtraActive(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget is BattleActorChar battleActorChar && battleActorChar._0024PeC())
			{
				if (battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
				{
					_0024TdA()._0024iab(battleActorChar, ProcessImmuneType.ExtraActive);
					return;
				}
				list.Add(skillPipeTarget);
				battleActorChar._0024qI(_1: false, m_owner);
			}
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		if (actionProcessAttackBase != null)
		{
			foreach (BattleActorBase item in list)
			{
				actionProcessAttackBase._0024KZA(item._0024EbC());
			}
		}
		int num = actionProcessAttackBase?.m_id ?? 0;
		foreach (BattleActorBase item2 in list)
		{
			_0024YfA(item2 as BattleActorChar, num);
		}
		m_owner._0024bab();
	}

	private void _0024YfA(BattleActorChar _1, int _1)
	{
		m_owner._0024XZA(m_owner, _1, _1, 0);
	}
}
