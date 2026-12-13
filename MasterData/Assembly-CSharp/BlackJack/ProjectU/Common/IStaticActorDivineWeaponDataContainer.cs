using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorDivineWeaponDataContainer : ICommonActorDivineWeaponDataContainer
{
	void _0024VMd(DivineWeaponEnhanceGroupType _1, int _1);

	void _0024wMd(int _1, int _1);

	void _0024WMd(DivineWeaponEnhanceGroupType _1, int _1, int _1);

	CharacterDivineWeaponInfo _0024xMd();

	CharacterDivineWeaponEnhanceUnitInfo _0024XMd(DivineWeaponEnhanceGroupType _1, int _1);

	CharacterDivineWeaponEnhanceUnitInfo _0024yMd(int _1);

	void _0024YMd();

	bool _0024zMd(int _1, out int _1, out DivineWeaponEnhanceGroupType _1);
}
