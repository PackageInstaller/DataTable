using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorDivineWeaponDataContainer : ICommonActorDivineWeaponDataContainer
{
	void _0024Sid(DivineWeaponEnhanceGroupType _1, int _1);

	void _0024tid(int _1, int _1);

	void _0024Tid(DivineWeaponEnhanceGroupType _1, int _1, int _1);

	CharacterDivineWeaponInfo _0024uid();

	CharacterDivineWeaponEnhanceUnitInfo _0024Uid(DivineWeaponEnhanceGroupType _1, int _1);

	CharacterDivineWeaponEnhanceUnitInfo _0024vid(int _1);

	void _0024Vid();

	bool _0024wid(int _1, out int _1, out DivineWeaponEnhanceGroupType _1);
}
