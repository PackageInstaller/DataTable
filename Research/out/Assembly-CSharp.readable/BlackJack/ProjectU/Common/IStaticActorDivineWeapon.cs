using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorDivineWeapon
{
	bool _0024Tmd();

	bool _0024umd(DivineWeaponEnhanceGroupType p1, int p2, out int p3, bool p4 = true);

	bool _0024Umd(DivineWeaponEnhanceGroupType p1, int p2, out int p3);

	void _0024vmd(int p1, int p2);

	CharacterDivineWeaponEnhanceUnitInfo _0024Vmd(int p1);

	ConfigDataDivineWeaponInfo _0024wmd();

	ConfigDataDivineWeaponEnhanceUnitLevelInfo _0024Wmd(DivineWeaponEnhanceGroupType p1, int p2);

	bool _0024xmd(int p1, out int p2);

	bool _0024Xmd(CharacterDivineWeaponEnhanceUnitInfo p1);

	bool _0024ymd();

	bool _0024Ymd(CharacterDivineWeaponEnhanceUnitInfo p1);

	bool _0024zmd();

	bool _0024Zmd(int p1);

	CharacterDivineWeaponInfo _0024aMd();

	bool _0024AMd(DivineWeaponEnhanceGroupType p1, int p2);

	bool _0024bMd();

	void _0024BMd(DivineWeaponEnhanceGroupType p1, int p2, int p3);

	void _0024cMd();

	void _0024CMd(int p1);
}
