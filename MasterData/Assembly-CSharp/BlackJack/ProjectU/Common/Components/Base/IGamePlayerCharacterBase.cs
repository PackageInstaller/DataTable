using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCharacterBase
{
	bool _0024PHD(int _1, out int _1);

	void _0024qHD(int _1, InnerForceRefinedInfo _1);

	bool _0024QHD(int _1, int _1, out int _1);

	void _0024rHD(int _1, int _1, bool _1);

	bool _0024RHD(int _1, int _1, out int _1);

	bool _0024sHD(int _1, int _1, out int _1);

	void _0024SHD(int _1, int _1);

	CharacterInfo _0024yGD(int _1);

	IStaticActor _0024ahD(int _1);

	IEnumerable<IStaticActor> _0024AhD();

	IEnumerable<IStaticActor> _0024bhD(IEnumerable<int> _1);

	bool _0024BhD(Predicate<IStaticActor> _1, out List<IStaticActor> _1, bool _1 = false, IEnumerable<int> _1 = null);

	bool _0024dhD(int _1, out int _1);

	bool _0024DhD(int _1, out int _1);

	bool _0024VhD(int _1, out int _1);

	bool _0024whD(int _1, out int _1);

	bool _0024BiD(int _1, bool _1, int _1, out int _1);

	bool _0024ciD(int _1, bool _1, int _1, out int _1);

	bool _0024AiD(int _1, bool _1, int _1, out int _1);

	bool _0024biD(int _1, bool _1, int _1, out int _1);

	bool _0024GHD(int _1, CharacterEquipType _1, out int _1);

	bool _0024hHD(int _1, CharacterEquipType _1, out int _1);

	bool _0024HHD(int _1, long _1, bool _1, out int _1);

	bool _0024iHD(int _1, long _1, bool _1, out int _1);

	bool _0024IHD(int _1, CharacterEquipType _1, out int _1);

	void _0024jHD(int _1, CharacterEquipType _1);

	bool _0024JHD(int _1, CharacterEquipType _1, int _1, out int _1);

	void _0024kHD(int _1, CharacterEquipType _1, int _1);

	Dictionary<int, int> _0024KHD(int _1, CharacterEquipType _1, int _1);

	bool _0024lHD(int _1, CharacterEquipType _1, int _1, out int _1);

	bool _0024riD(int _1, int _1, out int _1);

	bool _0024RiD(int _1, int _1, ref int _1, out int _1);

	bool _0024siD(int _1, out int _1);

	bool _0024SiD(int _1, out int _1);

	bool _0024tiD(int _1, long _1, int _1, out int _1);

	bool _0024TiD(int _1, long _1, int _1, out int _1, out IStaticActor _1, out SoulItemInfo _1);

	bool _0024uiD(int _1, long _1, int _1, out int _1);

	bool _0024UiD(int _1, long _1, out int _1);

	bool _0024viD(int _1, long _1, out int _1);

	int _0024ehD();

	bool _0024EhD(int _1, InnerPowerBranch _1, out int _1);

	bool _0024fhD(int _1, int _1, InnerPowerBranch _1, out int _1);

	bool _0024FhD(int _1, InnerPowerBranch _1, out int _1);

	void _0024ghD(int _1, InnerPowerBranch _1, int _1, bool _1 = false);

	Dictionary<int, int> _0024GhD(int _1, InnerPowerBranch _1, int _1, int _1);

	bool _0024LHD(int _1, out int _1, out int _1);

	List<CharacterFastUpgradeInfo> _0024mHD(int _1);

	bool _0024MHD(int _1, int _1, out CharacterFastUpgradeInfo _1);

	bool _0024nHD(int _1, int _1, out CharacterFastUpgradeInfo _1, out int _1);

	bool _0024NHD(int _1, int _1, CharacterFastUpgradeInfo _1 = null);

	bool _0024oHD(CharacterFastUpgradeInfo _1, IStaticActor _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1);

	bool _0024hhD(int _1, int _1, out int _1);

	bool _0024HhD(int _1, int _1, out int _1);

	bool _0024ihD(int _1, int _1);

	bool _0024HiD(int _1, int _1, out int _1);

	void _0024iiD(int _1, int _1);

	IEnumerable<CharacterStargazingStepInfo> _0024IiD(int _1);

	bool _0024jiD(int _1, out int _1);

	void _0024JiD(int _1);

	bool _0024kiD(int _1, int _1, out int _1);

	void _0024KiD(int _1, int _1);

	bool _0024liD(int _1, out int _1);

	List<CharacterFetterInfo> _0024vhD();

	bool _0024LiD(int _1, int _1, out int _1);

	bool _0024miD(int _1, int _1, out int _1);

	bool _0024MiD(int _1, int _1, out int _1);

	bool _0024niD(int _1, int _1, out int _1);

	bool _0024zhD(int _1, int _1, out int _1);

	bool _0024ZhD(int _1, int _1, out int _1);

	IEnumerable<CharacterInfo> _0024ChD();

	List<IStaticActor> _0024ShD(int _1);

	bool _0024thD(int _1, int _1, out int _1);

	bool _0024ThD(int _1, int _1, out int _1);

	HashSet<int> _0024uhD(int _1);

	bool _0024MhD(int _1);

	bool _0024nhD(int _1);

	bool _0024NhD(int _1, int _1, out int _1);

	void _0024ohD(int _1, out int _1, out int _1);

	IStaticActorPool _0024OhD(int _1, int _1, BattleType _1 = BattleType.BattleType_None);

	bool _0024phD(int _1);

	int _0024PhD(int _1);

	int _0024qhD();

	int _0024QhD();

	int _0024rhD();

	int _0024RhD();

	int _0024shD();

	CharacterFetterInfo _0024UhD(int _1);

	bool _0024bHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1);

	bool _0024BHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1);

	bool _0024cHD(int _1, int _1, out int _1);

	void _0024CHD(int _1, int _1, List<int> _1, bool _1);

	void _0024dHD(int _1, int _1);

	bool _0024DHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1, out int _1);

	void _0024eHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1);

	List<ItemInfo> _0024EHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1);

	List<int> _0024GiD(int _1, int _1);

	bool _0024hiD(int _1, int _1, int _1, out int _1);

	bool _0024CiD(int _1, int _1, out int _1);

	bool _0024diD(int _1, int _1, out int _1, out int _1);

	bool _0024DiD(int _1, int _1, out int _1);

	bool _0024eiD(int _1, int _1, out int _1);

	bool _0024EiD(int _1, int _1, int _1, out int _1);

	bool _0024fiD(int _1, int _1, int _1, IEnumerable<BagItem> _1, out int _1);

	List<int> _0024FiD(int _1, int _1, int _1);

	ConfigDataStarCrystalCondense _0024giD(int _1, StarCrystalSlotType _1, int _1);

	IEnumerable<int> _0024mhD();

	bool _0024lhD(int _1, out int _1);

	bool _0024LhD(int _1, out int _1);

	bool _0024khD(int _1, int _1, out int _1);

	bool _0024piD(int _1, int _1, int _1, out int _1);

	int _0024PiD(int _1, int _1, int _1);

	IList<ItemInfo> _0024qiD(int _1, int _1, int _1);

	void _0024QiD(int _1, int _1, int _1);

	IEnumerable<int> _0024WhD();

	bool _0024xhD(int _1);

	bool _0024XhD(int _1);

	bool _0024yhD(int _1, int _1, bool _1, out int _1, out int _1, out int _1);

	bool _0024vHD(int _1, out int _1);

	bool _0024VHD(int _1, int _1, int _1, out int _1);

	bool _0024wHD(int _1, int _1, out int _1);

	void _0024WHD(int _1, int _1, int _1);

	void _0024xHD(int _1, int _1);

	IEnumerable<KillEffectInfo> _0024XHD();

	KillEffectInfo _0024yHD(int _1);

	void _0024YHD(int _1, int _1);

	void _0024zHD(int _1, int _1);

	bool _0024pHD(int _1, bool _1, ref int _1, int _1, out int _1);

	int _0024OHD(int _1);
}
