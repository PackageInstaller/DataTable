#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.UIFramework;

public class FullScreenWindowController : MonoSingleton<FullScreenWindowController>
{
	private static Dictionary<string, bool> SCREEN_ID_DICT = new Dictionary<string, bool>
	{
		{ "LoginWindowController", true },
		{ "LoadingPanelController", true },
		{ "LoadingBossPanelController", true },
		{ "MatchLoadingPanelController", true },
		{ "LoginNameWindowController", true },
		{ "BDEntryWindowController", true },
		{ "BuildDeckIndexWindowController", true },
		{ "WarehouseWindowController", true },
		{ "FriendMainWindowController", true },
		{ "SettingWindowController", true },
		{ "SettingBaseLayoutPanelController", true },
		{ "RankMainWindowController", true },
		{ "RoomListWindowController", true },
		{ "RoomWindowController", true },
		{ "AnnouncementPanelController", true },
		{ "MailWindowController", true },
		{ "SelectServerPanelController", true },
		{ "ActivitySevenDaySignPanelController", true },
		{ "ActivityOnlineRewardPanelController", true },
		{ "ActivityTowerRankPanelController", true },
		{ "ObtainItemCommonPanelController", true },
		{ "CreateRoomPanelController", true },
		{ "ConfirmPopupCommonPanelController", true },
		{ "ChangeNamePanelController", true },
		{ "CommonFunctionDescribePanelController", true },
		{ "ItemBoxTimeDetailsPanelController", true },
		{ "ItemDetailsPopupCommonPanelController", true },
		{ "ActivityManyDaysTaskWindowController", true },
		{ "ObtainTreasureChestPanelController", true },
		{ "SeasonMainWindowController", true },
		{ "SeasonRankRewardPanelController", true },
		{ "SeasonLoadingPanelController", true },
		{ "SeasonBattleResultUpgradeWindowController", true },
		{ "SeasonDescPanelController", true },
		{ "SeasonRankShowPanelController", true },
		{ "SeasonRewardPanelController", true },
		{ "SeasonTaskRewardWindowController", true },
		{ "FirstRechargePanelController", true },
		{ "LimitedOneDayActivityNewPanelController", true },
		{ "ServerLaunchInvitePanelController", true },
		{ "PaySignInPanelController", true },
		{ "LobbyGameModePanelController", true },
		{ "BanPickMapDisplayPanelController", true },
		{ "PerformanceHistoryPanelController", true },
		{ "UserHeadPanelController", true },
		{ "UserHeadFramePanelController", true },
		{ "UserLoadingBroderPanelController", true },
		{ "UserEntryPanelController", true },
		{ "LaunchActivityWindowController", true },
		{ "LaunchActivityOPWindowController", true },
		{ "LaunchActivityTaskWindowController", true },
		{ "LaunchActivityStoreWindowController", true },
		{ "LaunchActivityCardCollectWindowController", true },
		{ "LaunchActivitySignWindowController", true },
		{ "ActivityW2000SignPanelController", true },
		{ "ActivityChristmasDropPanelController", true }
	};

	private int _openedCount;

	public Action<bool> OnInFullScreenWindow { get; set; }

	public Action<bool> OnBeginInFullScreenWindow { get; set; }

	protected override void Init()
	{
		_openedCount = 0;
		UIViewManager instance = MonoSingleton<UIViewManager>.Instance;
		instance.ScreenOpenEvent = (Action<IUIScreenController>)Delegate.Combine(instance.ScreenOpenEvent, new Action<IUIScreenController>(OnScreenOpen));
		UIViewManager instance2 = MonoSingleton<UIViewManager>.Instance;
		instance2.ScreenCloseEvent = (Action<IUIScreenController>)Delegate.Combine(instance2.ScreenCloseEvent, new Action<IUIScreenController>(OnScreenClose));
		Signals.Get<ScreenBeginOpenSignal>().AddListener(OnScreenBeginOpen);
	}

	protected override void Dispose()
	{
		Signals.Get<ScreenBeginOpenSignal>().RemoveListener(OnScreenBeginOpen);
	}

	private void OnScreenOpen(IUIScreenController screen)
	{
		if (SCREEN_ID_DICT.ContainsKey(screen.ScreenId))
		{
			if (_openedCount == 0)
			{
				OnInFullScreenWindow?.Invoke(obj: true);
				MainCamera.inst.Hide();
			}
			_openedCount++;
			CSnapLogInstance.Publish("[FULLSCREEN] open FullScreen {0}, current openedCount: {1}", screen.ScreenId, _openedCount.ToString());
		}
	}

	private void OnScreenBeginOpen(string screenId)
	{
		if (SCREEN_ID_DICT.ContainsKey(screenId))
		{
			OnBeginInFullScreenWindow?.Invoke(obj: true);
		}
	}

	private void OnScreenClose(IUIScreenController screen)
	{
		if (!SCREEN_ID_DICT.ContainsKey(screen.ScreenId))
		{
			return;
		}
		if (_openedCount > 0)
		{
			_openedCount--;
			if (_openedCount <= 0)
			{
				OnInFullScreenWindow?.Invoke(obj: false);
				MainCamera.inst.Show();
			}
		}
		CSnapLogInstance.Publish("[FULLSCREEN] Close FullScreen {0}, current openedCount: {1}", screen.ScreenId, _openedCount.ToString());
	}

	public bool InFullScreenWindow(string screenId)
	{
		return false;
	}

	public bool IsShowFullScreenWindow()
	{
		return _openedCount > 0;
	}
}
