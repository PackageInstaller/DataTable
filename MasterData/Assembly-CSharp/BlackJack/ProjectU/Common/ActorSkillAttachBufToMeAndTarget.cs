using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBufToMeAndTarget : ActorSkillNonNormalAttackBase
{
	public ActorSkillAttachBufToMeAndTarget(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		m_owner._0024hAb();
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		int num = m_conf.FuncParams.get_Item(0);
		int num2 = m_conf.FuncParams.get_Item(1);
		if (num != 0)
		{
			actionProcessAttackBase._0024Qab(m_owner._0024wgC());
			m_owner._0024AHC(num, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
		if (num2 != 0)
		{
			foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
			{
				actionProcessAttackBase._0024Qab(skillPipeTarget._0024wgC());
			}
			foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
			{
				skillPipeTarget2._0024AHC(num2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
		m_owner._0024hAb();
	}
}
