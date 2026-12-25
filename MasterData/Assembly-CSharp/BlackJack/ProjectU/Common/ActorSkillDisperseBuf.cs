using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillDisperseBuf : ActorSkillNonNormalAttackBase
{
	public ActorSkillDisperseBuf(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		_0024TuC();
		int p4 = m_conf.FuncParams.get_Item(0);
		BufCategory[] array = new BufCategory[m_conf.FuncParams.Count - 1];
		for (int i = 1; i < m_conf.FuncParams.Count; i++)
		{
			array[i - 1] = (BufCategory)m_conf.FuncParams.get_Item(i);
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024dHC(array, p4, p3: true);
		}
	}
}
