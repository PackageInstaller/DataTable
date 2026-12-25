using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorFromAllChars : ActorBufEffectTargetsCollector
{
	public ActorBufEffectTargetsCollectorFromAllChars(ActorBufBase p1, int p2 = 0, int p3 = 0)
		: base(p1, p2, p3)
	{
	}

	public override void _0024plC()
	{
		m_srcTargets.Clear();
		foreach (BattleActorChar item in _0024xmC())
		{
			m_srcTargets.Add(item);
		}
	}

	protected virtual IEnumerable<BattleActorChar> _0024xmC()
	{
		return m_buf._0024El()._0024QVC();
	}
}
