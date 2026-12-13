using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorDivineWeapon
{
	bool _0024pGd();

	bool _0024PGd(DivineWeaponEnhanceGroupType _1, int _1, out int _1, bool _1 = true);

	bool _0024qGd(DivineWeaponEnhanceGroupType _1, int _1, out int _1);

	void _0024QGd(int _1, int _1);

	CharacterDivineWeaponEnhanceUnitInfo _0024rGd(int _1);

	ConfigDataDivineWeaponInfo _0024RGd();

	ConfigDataDivineWeaponEnhanceUnitLevelInfo _0024sGd(DivineWeaponEnhanceGroupType _1, int _1);

	bool _0024SGd(int _1, out int _1);

	bool _0024tGd(CharacterDivineWeaponEnhanceUnitInfo _1);

	bool _0024TGd();

	bool _0024uGd(CharacterDivineWeaponEnhanceUnitInfo _1);

	bool _0024UGd();

	bool _0024vGd(int _1);

	CharacterDivineWeaponInfo _0024VGd();

	bool _0024wGd(DivineWeaponEnhanceGroupType _1, int _1);

	bool _0024WGd();

	void _0024xGd(DivineWeaponEnhanceGroupType _1, int _1, int _1);

	void _0024XGd();

	void _0024yGd(int _1);
}
