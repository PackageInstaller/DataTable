using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class YunShanStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompYunShanBase _0024cab;

	private readonly int _0024Cab;

	public YunShanStaticActorPool(IGamePlayerCompYunShanBase _1, int _1)
	{
		_0024cab = _1;
		_0024Cab = _1;
	}

	public override IEnumerable<IStaticActor> _0024OPd()
	{
		return _0024cab._0024PFe(_0024Cab);
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_YunShan;
	}
}
