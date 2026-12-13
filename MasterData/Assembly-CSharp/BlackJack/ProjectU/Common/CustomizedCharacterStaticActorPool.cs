using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class CustomizedCharacterStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompCustomizedCharacterBase _0024MZA;

	private readonly IGamePlayerCharacterBase _0024nZA;

	public CustomizedCharacterStaticActorPool(IGamePlayerCompCustomizedCharacterBase _1, IGamePlayerCharacterBase _1)
	{
		_0024MZA = _1;
		_0024nZA = _1;
	}

	public override IEnumerable<IStaticActor> _0024OPd()
	{
		if (_0024MZA._0024ePD())
		{
			return _0024MZA._0024JPD();
		}
		return _0024nZA._0024QmD();
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_CustomizedCharacter;
	}
}
