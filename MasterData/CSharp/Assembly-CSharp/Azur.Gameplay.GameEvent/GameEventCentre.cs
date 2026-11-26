using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Shop;

namespace Azur.Gameplay.GameEvent;

public class GameEventCentre
{
	public static void RegisterAllGameEvents()
	{
		EventAdapter<EWorldEvent>.CreateInstance();
		EventAdapter<EWorldObjectEvent>.CreateInstance();
		EventAdapter<ECommonNetEvent>.CreateInstance();
		EventAdapter<EGraphEvent>.CreateInstance();
		EventAdapter<EBattleEvents>.CreateInstance();
		EventAdapter<EModuleBattleEvents>.CreateInstance();
		ModuleBattleEventDispatcher.CreateInstance();
		EventAdapter<EMapStoreEvent>.CreateInstance();
		EventAdapter<EHomeStoreEvent>.CreateInstance();
		EventAdapter<EGuideEvents>.CreateInstance();
		EventAdapter<EMailEvents>.CreateInstance();
		EventAdapter<EHomeDormStoreEvent>.CreateInstance();
		EventAdapter<EPetStoreEvent>.CreateInstance();
		EventAdapter<EStoryEvent>.CreateInstance();
		EventAdapter<EPamiStoreEvent>.CreateInstance();
		EventAdapter<EMultiTeamEvents>.CreateInstance();
		EventAdapter<ENestMultiCoopEvent>.CreateInstance();
		EventAdapter<EMonthCardEvents>.CreateInstance();
		EventAdapter<EMainCityEvents>.CreateInstance();
		EventAdapter<EMainMenuEvents>.CreateInstance();
		EventAdapter<EQuickRouletteEvent>.CreateInstance();
		EventAdapter<EAppPushMessageEvent>.CreateInstance();
		EventAdapter<ENestStoreEvent>.CreateInstance();
		EventAdapter<EKiboDuelStoreEvent>.CreateInstance();
		EventAdapter<EMultiTeamHubStoreEvent>.CreateInstance();
		EventAdapter<EFriendStoreEvent>.CreateInstance();
		EventAdapter<EBagEvent>.CreateInstance();
		EventAdapter<EGachaEvent>.CreateInstance();
		EventAdapter<ECollectionToolStoreEvent>.CreateInstance();
		EventAdapter<ESystemUnlockEvent>.CreateInstance();
		EventAdapter<EPopperPartyEvents>.CreateInstance();
		EventAdapter<EDungeonEntrustEvents>.CreateInstance();
		EventAdapter<EChatStoreEvent>.CreateInstance();
		EventAdapter<EAnnouncementStoreEvent>.CreateInstance();
		EventAdapter<ETechnologyEvent>.CreateInstance();
		EventAdapter<EAchievementEvent>.CreateInstance();
		EventAdapter<EBattlePassStoreEvent>.CreateInstance();
		EventAdapter<GameActDispatchSetEvents>.CreateInstance();
		EventAdapter<EShopEvent>.CreateInstance();
		EventAdapter<EPlayable2UIEvent>.CreateInstance();
		EventAdapter<TeamMatchEvents>.CreateInstance();
	}

	public static void ClearAllGameEvents()
	{
	}
}
