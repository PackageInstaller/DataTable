using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class EnumerableEmptyRefs
{
	public static readonly List<ActorBufBase> EmptyBufLst = new List<ActorBufBase>();

	public static readonly ActorBufBase[] EmptyBufs = new ActorBufBase[0];

	public static readonly BattleActorBase[] EmptyActors = new BattleActorBase[0];

	public static readonly List<BattleActorBase> EmptyActorList = new List<BattleActorBase>();

	public static readonly List<BattleActorChar> EmptyActorChars = new List<BattleActorChar>();

	public static readonly List<UTuple<BattleActorChar, BattleActorChar>> EmptyTuple2ActorChars = new List<UTuple<BattleActorChar, BattleActorChar>>();

	public static readonly List<ActorSkillBase> EmptySkills = new List<ActorSkillBase>();

	public static readonly List<SkillCastPreview> EmptySkillCastPreviews = new List<SkillCastPreview>();

	public static readonly int[] EmptyInts = new int[0];

	public static readonly long[] EmptyLongs = new long[0];

	public static readonly byte[] EmptyBytes = new byte[0];

	public static readonly List<BattleGridInfo4Select> Empty4SelGridLst = new List<BattleGridInfo4Select>(0);

	public static readonly List<BattleGridInfo4Move> Empty4MoveGridLst = new List<BattleGridInfo4Move>(0);

	public static readonly List<BattleGridInfo4Attack> Empty4AttGridLst = new List<BattleGridInfo4Attack>(0);

	public static readonly List<BattleGrid> EmptyGridLst = new List<BattleGrid>(0);

	public static readonly List<BattleGrid> EmptyGrids = new List<BattleGrid>();

	public static readonly Dictionary<BattleActorChar, BattleGrid> EmptyActorLandingDestinations = new Dictionary<BattleActorChar, BattleGrid>();

	public static readonly CliqueType[] EmptyCliques = new CliqueType[0];

	public static readonly CharacterEquipInstanceInfo[] EmptyEquips = new CharacterEquipInstanceInfo[0];

	public static readonly List<ItemInfo> EmptyItemInfos = new List<ItemInfo>();

	public static readonly ControllerId[] EmptyControllerIds = new ControllerId[0];

	public static readonly IBufProvider[] EmptyBufProviders = new IBufProvider[0];

	public static readonly List<IBufProvider> EmptyBufProvidersList = new List<IBufProvider>();

	public static readonly BagItem[] EmptyBagItems = new BagItem[0];

	public static readonly List<LockGameFuncParam> EmptyLockParams = new List<LockGameFuncParam>();

	public static readonly List<int> EmptyBattleAssistList = new List<int>();

	public static readonly List<int> EmptyChasmGlobalEffectList = new List<int>();

	public static readonly List<int> EmptyListInts = new List<int>();

	public static readonly List<LingMaiDamageRateInfo> EmptyLingMaiDamageRateInfoList = new List<LingMaiDamageRateInfo>();

	public static readonly List<PeakArenaPlayOffMatchupInfo> EmptyPlayOffMatchupInfoList = new List<PeakArenaPlayOffMatchupInfo>();

	public static readonly List<RectificationParam> EmptyRectificationParams = new List<RectificationParam>();

	public static readonly List<CharSimpleInfo> EmptyCharSimpleInfo = new List<CharSimpleInfo>();

	public static readonly Dictionary<InnerPowerBranch, int> EmptyBranch2LevelDictionary = new Dictionary<InnerPowerBranch, int>();

	public static readonly TearlessGateGridInfo[,] EmptyTearlessGateGridInfos = new TearlessGateGridInfo[0, 0];

	public static readonly Dictionary<int, int> EmptyDictionary = new Dictionary<int, int>();

	public static readonly List<DunHuangMuralRegionInfo> EmptyDunHuangMuralRegionInfos = new List<DunHuangMuralRegionInfo>();

	public static readonly List<FaBaoInstanceInfo> EmptyFaBaoInstanceInfos = new List<FaBaoInstanceInfo>();

	public static readonly List<BattleActorFaBao> EmptyFaBaoActorList = new List<BattleActorFaBao>();

	public static readonly List<Grid2D> EmptyGrid2DList = new List<Grid2D>();

	public static readonly List<BattleSouShenCard> EmptySouShenCardList = new List<BattleSouShenCard>();

	public static readonly List<CardRecord> EmptySouShenCardRecordList = new List<CardRecord>();

	public static readonly List<SouShenCardStat> EmptySouShenCardStatList = new List<SouShenCardStat>();

	public static readonly List<CommonPropertyInfo> EmptyPropertyInfoList = new List<CommonPropertyInfo>();

	public static readonly List<BufCategory> EmptyBufCategoryList = new List<BufCategory>();

	public static readonly List<CharInstanceInfo> EmptyCharInstanceInfoList = new List<CharInstanceInfo>();

	public static readonly List<SoulItemInfo> EmptySoulItemInfoList = new List<SoulItemInfo>();
}
public static class EnumerableEmptyRefs<T>
{
	public static readonly List<T> EmptyBufLst = new List<T>();
}
