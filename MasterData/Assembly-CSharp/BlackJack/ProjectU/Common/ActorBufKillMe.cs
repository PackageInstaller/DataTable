using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufKillMe : ActorBufTriggerable
{
	public ActorBufKillMe(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024VIC(8053, this);
		actorSkillBase._0024FdA(SkillDamageType.SkillDamageType_KillMe);
		actorSkillBase._0024gdA(ActorSign.ActorSign_None);
		actorSkillBase._0024SSC(null, new List<BattleActorBase> { m_owner });
	}
}
