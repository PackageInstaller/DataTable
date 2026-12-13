using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBuf : ActorSkillNonNormalAttackBase
{
	public ActorSkillAttachBuf(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		m_owner._0024bab();
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		List<int> list = _0024joC();
		if (list.Count == 0)
		{
			return;
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024KZA(skillPipeTarget._0024EbC());
		}
		foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
		{
			foreach (int item in list)
			{
				skillPipeTarget2._0024jcC(item, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
		m_owner._0024bab();
	}

	protected virtual List<int> _0024joC()
	{
		return m_conf.FuncParams;
	}
}
