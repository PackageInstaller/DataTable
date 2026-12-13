using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufKillMe : ActorBufTriggerable
{
	public ActorBufKillMe(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024ZeC(8053, this);
		actorSkillBase._0024idA(SkillDamageType.SkillDamageType_KillMe);
		actorSkillBase._0024IdA(ActorSign.ActorSign_None);
		actorSkillBase._0024VoC(null, new List<BattleActorBase> { m_owner });
	}
}
