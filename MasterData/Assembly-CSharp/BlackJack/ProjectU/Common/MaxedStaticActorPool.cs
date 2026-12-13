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
			IStaticActor staticActor = StaticActor.Builder._0024NoB(item, StaticActorSourceFromType.MaxLevelActorPool);
			if (staticActor != null)
			{
				_0024eRb(staticActor);
			}
		}
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_Maxed;
	}
}
