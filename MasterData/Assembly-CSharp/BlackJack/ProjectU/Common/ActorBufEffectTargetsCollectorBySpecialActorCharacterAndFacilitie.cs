using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySpecialActorCharacterAndFacilitie : ActorBufEffectTargetsCollectorBySpecialActor
{
	public ActorBufEffectTargetsCollectorBySpecialActorCharacterAndFacilitie(ActorBufBase _1, int _1, int _1, int _1 = 0, int _1 = 0)
		: base(_1, _1, _1, _1, _1)
	{
	}

	protected override IEnumerable<BattleActorChar> _0024chC()
	{
		return m_buf._0024El()._0024oqC();
	}

	protected override BattleActorChar _0024ChC(BattleGrid _1)
	{
		BattleActorChar battleActorChar = _1._0024jH();
		if (battleActorChar != null && !battleActorChar._0024QbC() && !battleActorChar._0024sEC())
		{
			return battleActorChar;
		}
		return _1._0024NH();
	}
}
