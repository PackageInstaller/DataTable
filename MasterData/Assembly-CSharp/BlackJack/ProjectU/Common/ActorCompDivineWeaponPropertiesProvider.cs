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
		_0024dK._0024MAb(_1);
		_0024PV(_0024dK);
	}

	public void _0024aw(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		_0024dK._0024NAb(_1);
	}
}
