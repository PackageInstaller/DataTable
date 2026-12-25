using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByArea : ActorBufEffectTargetsCollector
{
	private readonly ActorBufCreateAreaBySelfLocation _0024ZH;

	public ActorBufEffectTargetsCollectorByArea(ActorBufCreateAreaBySelfLocation p1, int p2, int p3)
		: base(p1, p2, p3)
	{
		_0024ZH = p1;
	}

	public override void _0024plC()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleGrid item in _0024ZH._0024bM())
		{
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar != null && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		_0024zo(list);
	}
}
