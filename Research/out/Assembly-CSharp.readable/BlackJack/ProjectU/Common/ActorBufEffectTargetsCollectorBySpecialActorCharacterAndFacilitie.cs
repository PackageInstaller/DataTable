using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySpecialActorCharacterAndFacilitie : ActorBufEffectTargetsCollectorBySpecialActor
{
	public ActorBufEffectTargetsCollectorBySpecialActorCharacterAndFacilitie(ActorBufBase p1, int p2, int p3, int p4 = 0, int p5 = 0)
		: base(p1, p2, p3, p4, p5)
	{
	}

	protected override IEnumerable<BattleActorChar> _0024wmC()
	{
		return m_buf._0024El()._0024rVC();
	}

	protected override BattleActorChar _0024WmC(BattleGrid p1)
	{
		BattleActorChar battleActorChar = p1._0024JH();
		if (battleActorChar != null && !battleActorChar._0024iGC() && !battleActorChar._0024kkC())
		{
			return battleActorChar;
		}
		return p1._0024oH();
	}
}
