using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class CustomizedCharacterStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompCustomizedCharacterBase _0024kab;

	private readonly IGamePlayerCharacterBase _0024Kab;

	public CustomizedCharacterStaticActorPool(IGamePlayerCompCustomizedCharacterBase p1, IGamePlayerCharacterBase p2)
	{
		_0024kab = p1;
		_0024Kab = p2;
	}

	public override IEnumerable<IStaticActor> _0024QQd()
	{
		if (_0024kab._0024gQD())
		{
			return _0024kab._0024LQD();
		}
		return _0024Kab._0024SnD();
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_CustomizedCharacter;
	}
}
