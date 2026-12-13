using System.Collections.Generic;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class ActorCompDivineWeaponPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly CharacterDivineWeaponPropertiesProvider _0024dK;

	public ActorCompDivineWeaponPropertiesProvider(ICommonActorCompOwner _1, List<CharacterDivineWeaponEnhanceUnitInfo> _1)
		: base(_1)
	{
		_0024dK = new CharacterDivineWeaponPropertiesProvider();
		_0024dK._0024oAb(_1);
		_0024pV(_0024dK);
	}

	public void _0024ZV(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		_0024dK._0024pAb(_1);
	}
}
