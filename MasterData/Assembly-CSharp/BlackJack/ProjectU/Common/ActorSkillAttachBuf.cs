using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBuf : ActorSkillNonNormalAttackBase
{
	public ActorSkillAttachBuf(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		m_owner._0024Cab();
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		List<int> list = _0024gSC();
		if (list.Count == 0)
		{
			return;
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024mZA(skillPipeTarget._0024AFC());
		}
		foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
		{
			foreach (int item in list)
			{
				skillPipeTarget2._0024EGC(item, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
		m_owner._0024Cab();
	}

	protected virtual List<int> _0024gSC()
	{
		return m_conf.FuncParams;
	}
}
