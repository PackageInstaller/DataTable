using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class MaxedStaticActorPool : StaticActorPoolBase
{
	public MaxedStaticActorPool(IEnumerable<int> p1)
	{
		foreach (int item in p1)
		{
			IStaticActor staticActor = StaticActor.Builder._0024wOB(item, StaticActorSourceFromType.MaxLevelActorPool);
			if (staticActor != null)
			{
				_0024Lsb(staticActor);
			}
		}
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_Maxed;
	}
}
