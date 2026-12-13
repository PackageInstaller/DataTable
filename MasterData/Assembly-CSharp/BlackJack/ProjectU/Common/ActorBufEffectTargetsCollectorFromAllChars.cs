using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorFromAllChars : ActorBufEffectTargetsCollector
{
	public ActorBufEffectTargetsCollectorFromAllChars(ActorBufBase _1, int _1 = 0, int _1 = 0)
		: base(_1, _1, _1)
	{
	}

	public override void _0024RkC()
	{
		m_srcTargets.Clear();
		foreach (BattleActorChar item in _0024ZlC())
		{
			m_srcTargets.Add(item);
		}
	}

	protected virtual IEnumerable<BattleActorChar> _0024ZlC()
	{
		return m_buf._0024El()._0024qUC();
	}
}
