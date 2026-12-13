using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBufToMeAndTarget : ActorSkillNonNormalAttackBase
{
	public ActorSkillAttachBufToMeAndTarget(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		m_owner._0024Cab();
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		int num = m_conf.FuncParams.get_Item(0);
		int num2 = m_conf.FuncParams.get_Item(1);
		if (num != 0)
		{
			actionProcessAttackBase._0024mZA(m_owner._0024AFC());
			m_owner._0024EGC(num, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
		if (num2 != 0)
		{
			foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
			{
				actionProcessAttackBase._0024mZA(skillPipeTarget._0024AFC());
			}
			foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
			{
				skillPipeTarget2._0024EGC(num2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
		m_owner._0024Cab();
	}
}
