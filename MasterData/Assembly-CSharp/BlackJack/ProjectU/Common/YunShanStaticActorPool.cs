using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class YunShanStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompYunShanBase _0024HyA;

	private readonly int _0024iyA;

	public YunShanStaticActorPool(IGamePlayerCompYunShanBase _1, int _1)
	{
		_0024HyA = _1;
		_0024iyA = _1;
	}

	public override IEnumerable<IStaticActor> _0024Lld()
	{
		return _0024HyA._0024SZD(_0024iyA);
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_YunShan;
	}
}
