using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillStealBuf : ActorSkillNonNormalAttackBase
{
	public ActorSkillStealBuf(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		m_owner._0024Cab();
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		int num = m_conf.FuncParams.get_Item(0);
		BufCategory[] array = new BufCategory[m_conf.FuncParams.Count - 1];
		for (int i = 1; i < m_conf.FuncParams.Count; i++)
		{
			array[i - 1] = (BufCategory)m_conf.FuncParams.get_Item(i);
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			m_owner._0024rGC(skillPipeTarget, array, num);
		}
		foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024mZA(skillPipeTarget2._0024AFC());
		}
		m_owner._0024Cab();
	}
}
