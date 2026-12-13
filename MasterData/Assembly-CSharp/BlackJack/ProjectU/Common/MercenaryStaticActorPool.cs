using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class MercenaryStaticActorPool : StaticActorPoolBase
{
	public MercenaryStaticActorPool(int _1, IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = StaticActor.Builder._0024TnB(item, _1, StaticActorSourceFromType.Mercenary);
			if (staticActor != null)
			{
				_0024bRb(staticActor);
				continue;
			}
			DebugUtility._0024Pdb("MercenaryStaticActorPool BuildCustomNpcInfo fail charId:{0}", item);
		}
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_Mercenary;
	}
}
