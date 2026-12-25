using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufEffectTargetsCollectorBySelfForSpecialTarget : ActorBufEffectTargetsCollectorBySelf
{
	protected ActorBufEffectTargetsCollectorBySelfForSpecialTarget(ActorBufBase p1, int p2, int p3 = 0, int p4 = 0)
		: base(p1, p2, p3, p4)
	{
	}

	protected override IEnumerable<BattleActorChar> _0024UmC()
	{
		List<BattleActorChar> list = m_buf._0024El()._0024rVC();
		foreach (BattleActorChar item in list)
		{
			if (_0024XmC(item))
			{
				yield return item;
			}
		}
	}

	protected abstract bool _0024XmC(BattleActorChar p1);
}
