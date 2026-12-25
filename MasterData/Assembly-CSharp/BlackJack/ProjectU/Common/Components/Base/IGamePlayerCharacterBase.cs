using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCharacterBase
{
	bool _0024HoD(int p1, out int p2);

	void _0024ioD(int p1, InnerForceRefinedInfo p2);

	bool _0024IoD(int p1, int p2, out int p3);

	void _0024joD(int p1, int p2, bool p3);

	bool _0024JoD(int p1, int p2, out int p3);

	bool _0024koD(int p1, int p2, out int p3);

	void _0024KoD(int p1, int p2);

	void _0024are(Dictionary<int, List<int>> p1);

	bool _0024ZQe(int p1, int p2);

	CharacterInfo _0024qnD(int p1);

	IStaticActor _0024snD(int p1);

	IEnumerable<IStaticActor> _0024SnD();

	IEnumerable<IStaticActor> _0024tnD(IEnumerable<int> p1);

	bool _0024TnD(Predicate<IStaticActor> p1, out List<IStaticActor> p2, bool p3 = false, IEnumerable<int> p4 = null);

	bool _0024vnD(int p1, out int p2);

	bool _0024VnD(int p1, out int p2);

	bool _0024NND(int p1, out int p2);

	bool _0024oND(int p1, out int p2);

	bool _0024ToD(int p1, bool p2, int p3, out int p4);

	bool _0024uoD(int p1, bool p2, int p3, out int p4);

	bool _0024SoD(int p1, bool p2, int p3, out int p4);

	bool _0024toD(int p1, bool p2, int p3, out int p4);

	bool _0024YND(int p1, CharacterEquipType p2, out int p3);

	bool _0024zND(int p1, CharacterEquipType p2, out int p3);

	bool _0024ZND(int p1, long p2, bool p3, out int p4);

	bool _0024aoD(int p1, long p2, bool p3, out int p4);

	bool _0024AoD(int p1, CharacterEquipType p2, out int p3);

	void _0024boD(int p1, CharacterEquipType p2);

	bool _0024BoD(int p1, CharacterEquipType p2, int p3, out int p4);

	void _0024coD(int p1, CharacterEquipType p2, int p3);

	Dictionary<int, int> _0024CoD(int p1, CharacterEquipType p2, int p3);

	bool _0024doD(int p1, CharacterEquipType p2, int p3, out int p4);

	bool _0024jOD(int p1, int p2, out int p3);

	bool _0024JOD(int p1, int p2, ref int p3, out int p4);

	bool _0024kOD(int p1, out int p2);

	bool _0024KOD(int p1, out int p2);

	bool _0024lOD(int p1, long p2, int p3, out int p4);

	bool _0024LOD(int p1, long p2, int p3, out int p4, out IStaticActor p5, out SoulItemInfo p6);

	bool _0024mOD(int p1, long p2, int p3, out int p4);

	bool _0024MOD(int p1, long p2, out int p3);

	bool _0024nOD(int p1, long p2, out int p3);

	int _0024wnD();

	bool _0024WnD(int p1, InnerPowerBranch p2, out int p3);

	bool _0024xnD(int p1, int p2, InnerPowerBranch p3, out int p4);

	bool _0024XnD(int p1, InnerPowerBranch p2, out int p3);

	void _0024ynD(int p1, InnerPowerBranch p2, int p3, bool p4 = false);

	Dictionary<int, int> _0024YnD(int p1, InnerPowerBranch p2, int p3, int p4);

	bool _0024DoD(int p1, out int p2, out int p3);

	List<CharacterFastUpgradeInfo> _0024eoD(int p1);

	bool _0024EoD(int p1, int p2, out CharacterFastUpgradeInfo p3);

	bool _0024foD(int p1, int p2, out CharacterFastUpgradeInfo p3, out int p4);

	bool _0024FoD(int p1, int p2, CharacterFastUpgradeInfo p3 = null);

	bool _0024goD(CharacterFastUpgradeInfo p1, IStaticActor p2, out Dictionary<int, int> p3, out Dictionary<int, int> p4);

	bool _0024znD(int p1, int p2, out int p3);

	bool _0024ZnD(int p1, int p2, out int p3);

	bool _0024aND(int p1, int p2);

	bool _0024ZoD(int p1, int p2, out int p3);

	void _0024aOD(int p1, int p2);

	IEnumerable<CharacterStargazingStepInfo> _0024AOD(int p1);

	bool _0024bOD(int p1, out int p2);

	void _0024BOD(int p1);

	bool _0024cOD(int p1, int p2, out int p3);

	void _0024COD(int p1, int p2);

	bool _0024dOD(int p1, out int p2);

	List<CharacterFetterInfo> _0024nND();

	bool _0024DOD(int p1, int p2, out int p3);

	bool _0024eOD(int p1, int p2, out int p3);

	bool _0024EOD(int p1, int p2, out int p3);

	bool _0024fOD(int p1, int p2, out int p3);

	bool _0024rND(int p1, int p2, out int p3);

	bool _0024RND(int p1, int p2, out int p3);

	IEnumerable<CharacterInfo> _0024UnD();

	List<IStaticActor> _0024KND(int p1);

	bool _0024lND(int p1, int p2, out int p3);

	bool _0024LND(int p1, int p2, out int p3);

	HashSet<int> _0024mND(int p1);

	bool _0024END(int p1);

	bool _0024fND(int p1);

	bool _0024FND(int p1, int p2, out int p3);

	void _0024gND(int p1, out int p2, out int p3);

	IStaticActorPool _0024GND(int p1, int p2, BattleType p3 = BattleType.BattleType_None);

	bool _0024hND(int p1);

	int _0024HND(int p1);

	int _0024iND();

	int _0024IND();

	int _0024jND();

	int _0024JND();

	int _0024kND();

	CharacterFetterInfo _0024MND(int p1);

	bool _0024tND(int p1, DivineWeaponEnhanceGroupType p2, int p3, out int p4);

	bool _0024TND(int p1, DivineWeaponEnhanceGroupType p2, int p3, out int p4);

	bool _0024uND(int p1, int p2, out int p3);

	void _0024UND(int p1, int p2, List<int> p3, bool p4);

	void _0024vND(int p1, int p2);

	bool _0024VND(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4, out int p5);

	void _0024wND(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4);

	List<ItemInfo> _0024WND(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4);

	List<int> _0024YoD(int p1, int p2);

	bool _0024zoD(int p1, int p2, int p3, out int p4);

	bool _0024UoD(int p1, int p2, out int p3);

	bool _0024voD(int p1, int p2, out int p3, out int p4);

	bool _0024VoD(int p1, int p2, out int p3);

	bool _0024woD(int p1, int p2, out int p3);

	bool _0024WoD(int p1, int p2, int p3, out int p4);

	bool _0024xoD(int p1, int p2, int p3, IEnumerable<BagItem> p4, out int p5);

	List<int> _0024XoD(int p1, int p2, int p3);

	ConfigDataStarCrystalCondense _0024yoD(int p1, StarCrystalSlotType p2, int p3);

	IEnumerable<int> _0024eND();

	bool _0024dND(int p1, out int p2);

	bool _0024DND(int p1, out int p2);

	bool _0024cND(int p1, int p2, out int p3);

	bool _0024hOD(int p1, int p2, int p3, out int p4);

	int _0024HOD(int p1, int p2, int p3);

	IList<ItemInfo> _0024iOD(int p1, int p2, int p3);

	void _0024IOD(int p1, int p2, int p3);

	IEnumerable<int> _0024OND();

	bool _0024pND(int p1);

	bool _0024PND(int p1);

	bool _0024qND(int p1, int p2, bool p3, out int p4, out int p5, out int p6);

	bool _0024noD(int p1, out int p2);

	bool _0024NoD(int p1, int p2, int p3, out int p4);

	bool _0024ooD(int p1, int p2, out int p3);

	void _0024OoD(int p1, int p2, int p3);

	void _0024poD(int p1, int p2);

	IEnumerable<KillEffectInfo> _0024PoD();

	KillEffectInfo _0024qoD(int p1);

	void _0024QoD(int p1, int p2);

	void _0024roD(int p1, int p2);

	bool _0024hoD(int p1, bool p2, ref int p3, int p4, out int p5);

	int _0024GoD(int p1);
}
