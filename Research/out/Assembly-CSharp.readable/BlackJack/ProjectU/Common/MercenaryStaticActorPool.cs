using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class MercenaryStaticActorPool : StaticActorPoolBase
{
	public MercenaryStaticActorPool(int p1, IEnumerable<int> p2)
	{
		foreach (int item in p2)
		{
			IStaticActor staticActor = StaticActor.Builder._0024xOB(item, p1, StaticActorSourceFromType.Mercenary);
			if (staticActor != null)
			{
				_0024Lsb(staticActor);
				continue;
			}
			DebugUtility._0024WDb("MercenaryStaticActorPool BuildCustomNpcInfo fail charId:{0}", item);
		}
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_Mercenary;
	}
}
