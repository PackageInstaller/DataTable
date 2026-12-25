using System.Collections.Generic;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class ActorCompDivineWeaponPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly CharacterDivineWeaponPropertiesProvider _0024DK;

	public ActorCompDivineWeaponPropertiesProvider(ICommonActorCompOwner p1, List<CharacterDivineWeaponEnhanceUnitInfo> p2)
		: base(p1)
	{
		_0024DK = new CharacterDivineWeaponPropertiesProvider();
		_0024DK._0024tbb(p2);
		_0024QV(_0024DK);
	}

	public void _0024bw(CharacterDivineWeaponEnhanceUnitInfo p1)
	{
		_0024DK._0024ubb(p1);
	}
}
