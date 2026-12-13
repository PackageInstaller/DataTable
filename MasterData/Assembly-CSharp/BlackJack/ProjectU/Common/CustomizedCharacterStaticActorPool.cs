using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class CustomizedCharacterStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompCustomizedCharacterBase _0024VXA;

	private readonly IGamePlayerCharacterBase _0024wXA;

	public CustomizedCharacterStaticActorPool(IGamePlayerCompCustomizedCharacterBase _1, IGamePlayerCharacterBase _1)
	{
		_0024VXA = _1;
		_0024wXA = _1;
	}

	public override IEnumerable<IStaticActor> _0024Lld()
	{
		if (_0024VXA._0024okD())
		{
			return _0024VXA._0024TkD();
		}
		return _0024wXA._0024AhD();
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_CustomizedCharacter;
	}
}
