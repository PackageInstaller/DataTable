using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class FengShenStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompFengShenBase _0024Nab;

	public FengShenStaticActorPool(IGamePlayerCompFengShenBase p1)
	{
		_0024Nab = p1;
	}

	public override IEnumerable<IStaticActor> _0024QQd()
	{
		return _0024Nab._0024ruD();
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_FengShen;
	}
}
