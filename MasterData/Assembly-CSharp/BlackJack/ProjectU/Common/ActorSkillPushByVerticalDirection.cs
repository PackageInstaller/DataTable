using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillPushByVerticalDirection : ActorSkillNonNormalAttackBase
{
	public ActorSkillPushByVerticalDirection(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override IEnumerable<BattleActorBase> _0024ATC()
	{
		Grid2D grid2D = m_owner._0024lFC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			Grid2D grid2D2 = skillPipeTarget._0024lFC();
			if (grid2D2.X == grid2D.X || grid2D2.Y == grid2D.Y)
			{
				yield return skillPipeTarget;
			}
		}
	}
}
