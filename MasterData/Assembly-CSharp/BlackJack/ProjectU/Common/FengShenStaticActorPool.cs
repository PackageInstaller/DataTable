using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class FengShenStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompFengShenBase _0024qZA;

	public FengShenStaticActorPool(IGamePlayerCompFengShenBase _1)
	{
		_0024qZA = _1;
	}

	public override IEnumerable<IStaticActor> _0024OPd()
	{
		return _0024qZA._0024ptD();
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_FengShen;
	}
}
