using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufKillMe : ActorBufTriggerable
{
	public ActorBufKillMe(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024RJC(8053, this);
		actorSkillBase._0024KdA(SkillDamageType.SkillDamageType_KillMe);
		actorSkillBase._0024ldA(ActorSign.ActorSign_None);
		actorSkillBase._0024sTC(null, new List<BattleActorBase> { m_owner });
	}
}
