using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBuf : ActorSkillNonNormalAttackBase
{
	public ActorSkillAttachBuf(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		m_owner._0024hAb();
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		List<int> list = _0024ETC();
		if (list.Count == 0)
		{
			return;
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024Qab(skillPipeTarget._0024wgC());
		}
		foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
		{
			foreach (int item in list)
			{
				skillPipeTarget2._0024AHC(item, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
		m_owner._0024hAb();
	}

	protected virtual List<int> _0024ETC()
	{
		return m_conf.FuncParams;
	}
}
