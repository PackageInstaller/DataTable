using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySpecialActorIncludeFacilitie : ActorBufEffectTargetsCollectorBySpecialActor
{
	public ActorBufEffectTargetsCollectorBySpecialActorIncludeFacilitie(ActorBufBase _1, int _1, int _1, int _1 = 0, int _1 = 0)
		: base(_1, _1, _1, _1, _1)
	{
	}

	protected override IEnumerable<BattleActorChar> _0024chC()
	{
		return m_buf._0024El()._0024oqC();
	}
}
