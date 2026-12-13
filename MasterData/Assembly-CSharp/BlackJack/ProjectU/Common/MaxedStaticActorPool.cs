using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class MaxedStaticActorPool : StaticActorPoolBase
{
	public MaxedStaticActorPool(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = StaticActor.Builder._0024SnB(item, StaticActorSourceFromType.MaxLevelActorPool);
			if (staticActor != null)
			{
				_0024bRb(staticActor);
			}
		}
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_Maxed;
	}
}
