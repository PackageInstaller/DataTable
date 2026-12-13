using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySpecialActorCharacterAndFacilitie : ActorBufEffectTargetsCollectorBySpecialActor
{
	public ActorBufEffectTargetsCollectorBySpecialActorCharacterAndFacilitie(ActorBufBase _1, int _1, int _1, int _1 = 0, int _1 = 0)
		: base(_1, _1, _1, _1, _1)
	{
	}

	protected override IEnumerable<BattleActorChar> _0024YlC()
	{
		return m_buf._0024El()._0024QUC();
	}

	protected override BattleActorChar _0024zlC(BattleGrid _1)
	{
		BattleActorChar battleActorChar = _1._0024JH();
		if (battleActorChar != null && !battleActorChar._0024MFC() && !battleActorChar._0024ojC())
		{
			return battleActorChar;
		}
		return _1._0024oH();
	}
}
