using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBufToMeAndTarget : ActorSkillNonNormalAttackBase
{
	public ActorSkillAttachBufToMeAndTarget(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		m_owner._0024bab();
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		int num = m_conf.FuncParams.get_Item(0);
		int num2 = m_conf.FuncParams.get_Item(1);
		if (num != 0)
		{
			actionProcessAttackBase._0024KZA(m_owner._0024EbC());
			m_owner._0024jcC(num, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
		if (num2 != 0)
		{
			foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
			{
				actionProcessAttackBase._0024KZA(skillPipeTarget._0024EbC());
			}
			foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
			{
				skillPipeTarget2._0024jcC(num2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
		m_owner._0024bab();
	}
}
