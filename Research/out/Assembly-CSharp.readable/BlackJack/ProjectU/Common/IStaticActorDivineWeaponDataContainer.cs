using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorDivineWeaponDataContainer : ICommonActorDivineWeaponDataContainer
{
	void _0024XNd(DivineWeaponEnhanceGroupType p1, int p2);

	void _0024yNd(int p1, int p2);

	void _0024YNd(DivineWeaponEnhanceGroupType p1, int p2, int p3);

	CharacterDivineWeaponInfo _0024zNd();

	CharacterDivineWeaponEnhanceUnitInfo _0024ZNd(DivineWeaponEnhanceGroupType p1, int p2);

	CharacterDivineWeaponEnhanceUnitInfo _0024aod(int p1);

	void _0024Aod();

	bool _0024bod(int p1, out int p2, out DivineWeaponEnhanceGroupType p3);
}
