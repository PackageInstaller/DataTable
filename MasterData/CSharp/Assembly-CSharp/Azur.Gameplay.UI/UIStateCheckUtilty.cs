using Azur.Gameplay.Flows;
using Azur.Gameplay.World.Proxy;
using Gameplay.Manager.UIManager;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using XLua;

namespace Azur.Gameplay.UI;

internal class UIStateCheckUtilty
{
	public static bool CheckFunction(string functionName)
	{
		if (string.IsNullOrEmpty(functionName))
		{
			return true;
		}
		return functionName switch
		{
			"checkPagePlayerExp" => checkPagePlayerExp(), 
			"checkPageAttendance" => checkPageAttendance(), 
			"checkFlyMsgHomeScienceExpTip" => checkFlyMsgHomeScienceExpTip(), 
			"checkIsMainPage" => checkIsMainPage(), 
			"checkIsInReading" => checkIsInReading(), 
			"checkPageRecentAchieve" => checkPageRecentAchieve(), 
			"checkPagePlayerLevelUp" => checkPagePlayerLevelUp(), 
			"checkPageMountRidingInf" => checkPageMountRidingInf(), 
			"checkHeroFavorabilityLevelUp" => checkHeroFavorabilityLevelUp(), 
			"checkPageHomeLevelUp" => checkPageHomeLevelUp(), 
			"checkFlymsgHomeLevelExpUp" => checkFlymsgHomeLevelExpUp(), 
			"checkFlymsgHomeLevelUp" => checkFlymsgHomeLevelUp(), 
			"checkNotInDungeon" => checkInNotInDungeon(), 
			"checkGachaPlaying" => checkGachaPlaying(), 
			"checkInMainOrShop" => checkInMainOrShop(), 
			_ => true, 
		};
	}

	private static bool checkPagePlayerExp()
	{
		if (AzurWorld.PetCatchManagerMgr.IsNestCoopPetCatch())
		{
			return false;
		}
		if (UIManager.GetGroup(EUIGroup.Stack).showedTop?.name != UIPageName.pageMainCity)
		{
			return false;
		}
		return true;
	}

	private static bool checkPageAttendance()
	{
		if (UIManager.GetGroup(EUIGroup.Stack).showedTop?.name != UIPageName.pageMainCity)
		{
			return false;
		}
		int num = LuaShitManager.L_GameEventStore.DoFunc<int, int>("getIdByType", 1);
		if (num == 0)
		{
			return false;
		}
		if (!LuaShitManager.L_GameEventStore.DoFunc<int, LuaTable>("getGameEventData", num).DoFunc<bool>("isValid"))
		{
			return false;
		}
		if (UIManager.IsPageShowed(UIPageName.pageMainCity))
		{
			return true;
		}
		if (UIManager.IsPageShowed("pageAttendance"))
		{
			return true;
		}
		return false;
	}

	private static bool checkFlyMsgHomeScienceExpTip()
	{
		EUIStatus pageStatus = UIManager.GetPageStatus("pageReward");
		if (pageStatus == EUIStatus.ReqOpen || pageStatus == EUIStatus.PreOpen)
		{
			return false;
		}
		return true;
	}

	private static bool checkIsMainPage()
	{
		return UIManager.GetGroup(EUIGroup.Stack).top?.name == UIPageName.pageMainCity;
	}

	private static bool checkIsInReading()
	{
		if (UIManager.IsPageHidden("pageLibraryBookBrowse"))
		{
			return UIManager.IsPageHidden("pageLibraryBookNews");
		}
		return false;
	}

	private static bool checkPageRecentAchieve()
	{
		if (AzurWorld.PetCatchManagerMgr.IsNestCoopPetCatch())
		{
			return false;
		}
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			return false;
		}
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		return UIManager.GetGroup(EUIGroup.Stack).top?.name != "pageRecentAchieve";
	}

	private static bool checkPagePlayerLevelUp()
	{
		if (AzurWorld.PetCatchManagerMgr.IsNestCoopPetCatch())
		{
			return false;
		}
		return true;
	}

	private static bool checkPageMountRidingInf()
	{
		if (UIManager.IsPageShowed(UIPageName.pageMainCity))
		{
			return true;
		}
		return false;
	}

	private static bool checkHeroFavorabilityLevelUp()
	{
		if (AzurWorld.PetCatchManagerMgr.IsInPetCatchState() || UIManager.IsPageShowed("pageGetPet"))
		{
			return false;
		}
		return true;
	}

	private static bool checkPageHomeLevelUp()
	{
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			return false;
		}
		if (UIManager.GetGroup(EUIGroup.Stack).top?.name != UIPageName.pageMainCity)
		{
			return false;
		}
		if (LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			return false;
		}
		return true;
	}

	private static bool checkFlymsgHomeLevelExpUp()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		if (store == null)
		{
			return false;
		}
		if (!store.LevelModule.CheckHasExpUp())
		{
			return false;
		}
		return checkPageHomeLevelUp();
	}

	private static bool checkFlymsgHomeLevelUp()
	{
		return checkPageHomeLevelUp();
	}

	private static bool checkInNotInDungeon()
	{
		SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
		if (curProxy == null)
		{
			return false;
		}
		if (UIManager.GetGroup(EUIGroup.Stack).showedTop?.name != UIPageName.pageMainCity)
		{
			return false;
		}
		if (!GameFlow.inLoading && curProxy.proxyType != EWorldType.Dungeon && curProxy.proxyType != EWorldType.MultiDungeon && curProxy.started)
		{
			return !AzurWorld.MultiTeamMgr.InTransfer;
		}
		return false;
	}

	public static bool checkGachaPlaying()
	{
		if (UIManager.GetPage("pageGachaShow") == null && UIManager.GetPage("pageGacha") == null)
		{
			return UIManager.GetPage("pageGachaResult") == null;
		}
		return false;
	}

	public static bool checkInMainOrShop()
	{
		bool flag = LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning");
		bool inLoading = GameFlow.inLoading;
		bool isPlaying = AzurWorld.StoryMgr.IsPlaying;
		if (!flag && !inLoading)
		{
			return !isPlaying;
		}
		return false;
	}
}
