using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class YunShanStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompYunShanBase _0024Zab;

	private readonly int _0024aAb;

	public YunShanStaticActorPool(IGamePlayerCompYunShanBase p1, int p2)
	{
		_0024Zab = p1;
		_0024aAb = p2;
	}

	public override IEnumerable<IStaticActor> _0024QQd()
	{
		return _0024Zab._0024ahe(_0024aAb);
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_YunShan;
	}
}
