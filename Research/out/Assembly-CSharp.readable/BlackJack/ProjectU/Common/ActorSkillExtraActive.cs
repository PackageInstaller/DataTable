using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExtraActive : ActorSkillNonNormalAttackBase
{
	public ActorSkillExtraActive(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget is BattleActorChar battleActorChar && battleActorChar._0024hJC())
			{
				if (battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
				{
					_0024wdA()._0024oAb(battleActorChar, ProcessImmuneType.ExtraActive);
					return;
				}
				list.Add(skillPipeTarget);
				battleActorChar._0024qI(p1: false, m_owner);
			}
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		if (actionProcessAttackBase != null)
		{
			foreach (BattleActorBase item in list)
			{
				actionProcessAttackBase._0024Qab(item._0024wgC());
			}
		}
		int p4 = actionProcessAttackBase?.m_id ?? 0;
		foreach (BattleActorBase item2 in list)
		{
			_0024cFA(item2 as BattleActorChar, p4);
		}
		m_owner._0024hAb();
	}

	private void _0024cFA(BattleActorChar p1, int p2)
	{
		m_owner._0024DAb(m_owner, p1, p2, 0);
	}
}
