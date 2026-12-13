using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByArea : ActorBufEffectTargetsCollector
{
	private readonly ActorBufCreateAreaBySelfLocation _0024zH;

	public ActorBufEffectTargetsCollectorByArea(ActorBufCreateAreaBySelfLocation _1, int _1, int _1)
		: base(_1, _1, _1)
	{
		_0024zH = _1;
	}

	public override void _0024RkC()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleGrid item in _0024zH._0024bM())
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
