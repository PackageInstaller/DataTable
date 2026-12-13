using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillDisperseBuf : ActorSkillNonNormalAttackBase
{
	public ActorSkillDisperseBuf(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		_0024xOC();
		int num = m_conf.FuncParams.get_Item(0);
		BufCategory[] array = new BufCategory[m_conf.FuncParams.Count - 1];
		for (int i = 1; i < m_conf.FuncParams.Count; i++)
		{
			array[i - 1] = (BufCategory)m_conf.FuncParams.get_Item(i);
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024LcC(array, num, _1: true, null, _1: false);
		}
	}
}
