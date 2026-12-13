using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufEffectTargetsCollectorBySelfForSpecialTarget : ActorBufEffectTargetsCollectorBySelf
{
	protected ActorBufEffectTargetsCollectorBySelfForSpecialTarget(ActorBufBase _1, int _1, int _1 = 0, int _1 = 0)
		: base(_1, _1, _1, _1)
	{
	}

	protected override IEnumerable<BattleActorChar> _0024AhC()
	{
		List<BattleActorChar> list = m_buf._0024El()._0024oqC();
		foreach (BattleActorChar item in list)
		{
			if (_0024DhC(item))
			{
				yield return item;
			}
		}
	}

	protected abstract bool _0024DhC(BattleActorChar _1);
}
