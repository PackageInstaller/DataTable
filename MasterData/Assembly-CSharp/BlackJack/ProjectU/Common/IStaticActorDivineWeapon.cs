using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorDivineWeapon
{
	bool _0024Rld();

	bool _0024sld(DivineWeaponEnhanceGroupType _1, int _1, out int _1, bool _1 = true);

	bool _0024Sld(DivineWeaponEnhanceGroupType _1, int _1, out int _1);

	void _0024tld(int _1, int _1);

	CharacterDivineWeaponEnhanceUnitInfo _0024Tld(int _1);

	ConfigDataDivineWeaponInfo _0024uld();

	ConfigDataDivineWeaponEnhanceUnitLevelInfo _0024Uld(DivineWeaponEnhanceGroupType _1, int _1);

	bool _0024vld(int _1, out int _1);

	bool _0024Vld(CharacterDivineWeaponEnhanceUnitInfo _1);

	bool _0024wld();

	bool _0024Wld(CharacterDivineWeaponEnhanceUnitInfo _1);

	bool _0024xld();

	bool _0024Xld(int _1);

	CharacterDivineWeaponInfo _0024yld();

	bool _0024Yld(DivineWeaponEnhanceGroupType _1, int _1);

	bool _0024zld();

	void _0024Zld(DivineWeaponEnhanceGroupType _1, int _1, int _1);

	void _0024aLd();

	void _0024ALd(int _1);
}
