using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class FengShenStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompFengShenBase _0024zXA;

	public FengShenStaticActorPool(IGamePlayerCompFengShenBase _1)
	{
		_0024zXA = _1;
	}

	public override IEnumerable<IStaticActor> _0024Lld()
	{
		return _0024zXA._0024zND();
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_FengShen;
	}
}
