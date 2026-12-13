using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCharacterBase
{
	bool _0024FnD(int _1, out int _1);

	void _0024gnD(int _1, InnerForceRefinedInfo _1);

	bool _0024GnD(int _1, int _1, out int _1);

	void _0024hnD(int _1, int _1, bool _1);

	bool _0024HnD(int _1, int _1, out int _1);

	bool _0024inD(int _1, int _1, out int _1);

	void _0024InD(int _1, int _1);

	CharacterInfo _0024omD(int _1);

	IStaticActor _0024qmD(int _1);

	IEnumerable<IStaticActor> _0024QmD();

	IEnumerable<IStaticActor> _0024rmD(IEnumerable<int> _1);

	bool _0024RmD(Predicate<IStaticActor> _1, out List<IStaticActor> _1, bool _1 = false, IEnumerable<int> _1 = null);

	bool _0024tmD(int _1, out int _1);

	bool _0024TmD(int _1, out int _1);

	bool _0024LMD(int _1, out int _1);

	bool _0024mMD(int _1, out int _1);

	bool _0024RnD(int _1, bool _1, int _1, out int _1);

	bool _0024snD(int _1, bool _1, int _1, out int _1);

	bool _0024QnD(int _1, bool _1, int _1, out int _1);

	bool _0024rnD(int _1, bool _1, int _1, out int _1);

	bool _0024WMD(int _1, CharacterEquipType _1, out int _1);

	bool _0024xMD(int _1, CharacterEquipType _1, out int _1);

	bool _0024XMD(int _1, long _1, bool _1, out int _1);

	bool _0024yMD(int _1, long _1, bool _1, out int _1);

	bool _0024YMD(int _1, CharacterEquipType _1, out int _1);

	void _0024zMD(int _1, CharacterEquipType _1);

	bool _0024ZMD(int _1, CharacterEquipType _1, int _1, out int _1);

	void _0024anD(int _1, CharacterEquipType _1, int _1);

	Dictionary<int, int> _0024AnD(int _1, CharacterEquipType _1, int _1);

	bool _0024bnD(int _1, CharacterEquipType _1, int _1, out int _1);

	bool _0024hND(int _1, int _1, out int _1);

	bool _0024HND(int _1, int _1, ref int _1, out int _1);

	bool _0024iND(int _1, out int _1);

	bool _0024IND(int _1, out int _1);

	bool _0024jND(int _1, long _1, int _1, out int _1);

	bool _0024JND(int _1, long _1, int _1, out int _1, out IStaticActor _1, out SoulItemInfo _1);

	bool _0024kND(int _1, long _1, int _1, out int _1);

	bool _0024KND(int _1, long _1, out int _1);

	bool _0024lND(int _1, long _1, out int _1);

	int _0024umD();

	bool _0024UmD(int _1, InnerPowerBranch _1, out int _1);

	bool _0024vmD(int _1, int _1, InnerPowerBranch _1, out int _1);

	bool _0024VmD(int _1, InnerPowerBranch _1, out int _1);

	void _0024wmD(int _1, InnerPowerBranch _1, int _1, bool _1 = false);

	Dictionary<int, int> _0024WmD(int _1, InnerPowerBranch _1, int _1, int _1);

	bool _0024BnD(int _1, out int _1, out int _1);

	List<CharacterFastUpgradeInfo> _0024cnD(int _1);

	bool _0024CnD(int _1, int _1, out CharacterFastUpgradeInfo _1);

	bool _0024dnD(int _1, int _1, out CharacterFastUpgradeInfo _1, out int _1);

	bool _0024DnD(int _1, int _1, CharacterFastUpgradeInfo _1 = null);

	bool _0024enD(CharacterFastUpgradeInfo _1, IStaticActor _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1);

	bool _0024xmD(int _1, int _1, out int _1);

	bool _0024XmD(int _1, int _1, out int _1);

	bool _0024ymD(int _1, int _1);

	bool _0024XnD(int _1, int _1, out int _1);

	void _0024ynD(int _1, int _1);

	IEnumerable<CharacterStargazingStepInfo> _0024YnD(int _1);

	bool _0024znD(int _1, out int _1);

	void _0024ZnD(int _1);

	bool _0024aND(int _1, int _1, out int _1);

	void _0024AND(int _1, int _1);

	bool _0024bND(int _1, out int _1);

	List<CharacterFetterInfo> _0024lMD();

	bool _0024BND(int _1, int _1, out int _1);

	bool _0024cND(int _1, int _1, out int _1);

	bool _0024CND(int _1, int _1, out int _1);

	bool _0024dND(int _1, int _1, out int _1);

	bool _0024pMD(int _1, int _1, out int _1);

	bool _0024PMD(int _1, int _1, out int _1);

	IEnumerable<CharacterInfo> _0024SmD();

	List<IStaticActor> _0024IMD(int _1);

	bool _0024jMD(int _1, int _1, out int _1);

	bool _0024JMD(int _1, int _1, out int _1);

	HashSet<int> _0024kMD(int _1);

	bool _0024CMD(int _1);

	bool _0024dMD(int _1);

	bool _0024DMD(int _1, int _1, out int _1);

	void _0024eMD(int _1, out int _1, out int _1);

	IStaticActorPool _0024EMD(int _1, int _1, BattleType _1 = BattleType.BattleType_None);

	bool _0024fMD(int _1);

	int _0024FMD(int _1);

	int _0024gMD();

	int _0024GMD();

	int _0024hMD();

	int _0024HMD();

	int _0024iMD();

	CharacterFetterInfo _0024KMD(int _1);

	bool _0024rMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1);

	bool _0024RMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1);

	bool _0024sMD(int _1, int _1, out int _1);

	void _0024SMD(int _1, int _1, List<int> _1, bool _1);

	void _0024tMD(int _1, int _1);

	bool _0024TMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1, out int _1);

	void _0024uMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1);

	List<ItemInfo> _0024UMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1);

	List<int> _0024WnD(int _1, int _1);

	bool _0024xnD(int _1, int _1, int _1, out int _1);

	bool _0024SnD(int _1, int _1, out int _1);

	bool _0024tnD(int _1, int _1, out int _1, out int _1);

	bool _0024TnD(int _1, int _1, out int _1);

	bool _0024unD(int _1, int _1, out int _1);

	bool _0024UnD(int _1, int _1, int _1, out int _1);

	bool _0024vnD(int _1, int _1, int _1, IEnumerable<BagItem> _1, out int _1);

	List<int> _0024VnD(int _1, int _1, int _1);

	ConfigDataStarCrystalCondense _0024wnD(int _1, StarCrystalSlotType _1, int _1);

	IEnumerable<int> _0024cMD();

	bool _0024bMD(int _1, out int _1);

	bool _0024BMD(int _1, out int _1);

	bool _0024aMD(int _1, int _1, out int _1);

	bool _0024fND(int _1, int _1, int _1, out int _1);

	int _0024FND(int _1, int _1, int _1);

	IList<ItemInfo> _0024gND(int _1, int _1, int _1);

	void _0024GND(int _1, int _1, int _1);

	IEnumerable<int> _0024MMD();

	bool _0024nMD(int _1);

	bool _0024NMD(int _1);

	bool _0024oMD(int _1, int _1, bool _1, out int _1, out int _1, out int _1);

	bool _0024lnD(int _1, out int _1);

	bool _0024LnD(int _1, int _1, int _1, out int _1);

	bool _0024mnD(int _1, int _1, out int _1);

	void _0024MnD(int _1, int _1, int _1);

	void _0024nnD(int _1, int _1);

	IEnumerable<KillEffectInfo> _0024NnD();

	KillEffectInfo _0024onD(int _1);

	void _0024OnD(int _1, int _1);

	void _0024pnD(int _1, int _1);

	bool _0024fnD(int _1, bool _1, ref int _1, int _1, out int _1);

	int _0024EnD(int _1);
}
