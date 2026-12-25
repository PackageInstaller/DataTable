using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillPushByVerticalDirection : ActorSkillNonNormalAttackBase
{
	public ActorSkillPushByVerticalDirection(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override IEnumerable<BattleActorBase> _0024AUC()
	{
		Grid2D grid2D = m_owner._0024GGC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			Grid2D grid2D2 = skillPipeTarget._0024GGC();
			if (grid2D2.X == grid2D.X || grid2D2.Y == grid2D.Y)
			{
				yield return skillPipeTarget;
			}
		}
	}
}
