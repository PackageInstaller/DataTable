using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.UI;

public static class XuanYuanSwordTowerEvents
{
	public static int m_showDebugInfo;

	public static void CheckTeamAndOpenTower(int p1, UIIntent p2 = null, Action<bool> p3 = null)
	{
		if (!XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			p3?.Invoke(obj: false);
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IClimbTowerGame climbTowerGame = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024GpD(p1) : null);
		if (climbTowerGame != null)
		{
			XuanYuanSwordTowerUITask.StartTaskFromTeam(p1, p2, p3);
		}
		else if (projectUPlayerContext.GamePlayer._0024PpD(p1) <= 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_XuanYuanSwordChallgeLimit));
			p3?.Invoke(obj: false);
		}
		else
		{
			XuanYuanSelectDifficultyUITask.StartTask(p2);
		}
	}

	public static void OnSelectDifficultyConfirm(int p1, bool p2)
	{
		XuanYuanSwordTowerClimbData.Instance.SelectDifficulty = p1;
		if (!p2)
		{
			XuanYuanSwordTowerClimbData.Instance.SetRestrictIds(null);
		}
		XYSCharacterSelectUITask.StartUITask(new UIIntentReturnable(UIManager.Instance.FindUITaskWithName(typeof(XuanYuanSelectDifficultyUITask).Name)?.CurrentIntent, typeof(XYSCharacterSelectUITask).Name));
	}

	public static void OnSelectCharactersConfirm(List<int> p1, Action<bool> p2 = null)
	{
		XuanYuanSwordTowerClimbData.Instance.SelectHeroIds = p1;
		int towerId = XuanYuanSwordTowerClimbData.Instance.TowerId;
		UIIntent p3 = UIManager.Instance.FindUITaskWithName(typeof(XuanYuanSwordMainUITask).Name)?.CurrentIntent;
		XuanYuanSwordTowerUITask.StartTaskFromTeam(towerId, p3, p2);
	}

	public static bool IsTreasureSeldout(int p1, int p2, int p3)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int p4 = 0;
		projectUPlayerContext.GamePlayer._0024mpD(p1, p2, p3, out p4);
		return p4 == 10015;
	}

	public static bool CanReviveChar(int p1)
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(p1) : null);
		if (climbTowerGame == null)
		{
			return false;
		}
		return climbTowerGame.GetDeadCharIds().Count() > 0;
	}

	public static bool IsInLastWaypoint(int p1)
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(p1) : null);
		if (climbTowerGame == null)
		{
			return false;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		bool flag = false;
		if (currEventInfo != null && !currEventInfo.IsCompleted)
		{
			flag |= climbTowerGame.GetTowerConfig().EndPoint.Contains(climbTowerGame.GetCurrWayPointId());
		}
		else
		{
			foreach (ClimbTowerWayPointInitInfo nextFloorWayPointInitInfo in climbTowerGame.GetNextFloorWayPointInitInfos())
			{
				flag |= climbTowerGame.GetTowerConfig().EndPoint.Contains(nextFloorWayPointInitInfo.WayPointId);
			}
		}
		return flag;
	}

	public static bool IsInBattleEvent(int p1)
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(p1) : null);
		if (climbTowerGame == null)
		{
			return false;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		int p2 = currEventInfo?.EventId ?? 0;
		bool num = currEventInfo?.IsCompleted ?? false;
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p2);
		if (!num && configDataClimbTowerEventInfo != null && configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_Battle)
		{
			return true;
		}
		return false;
	}

	public static bool IsEventType(int p1, ClimbTowerEventType p2)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p1);
		if (configDataClimbTowerEventInfo != null)
		{
			return configDataClimbTowerEventInfo.EventType == p2;
		}
		return false;
	}

	public static bool IsLastWaypointComplete(int p1, bool p2 = true)
	{
		if (!XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return true;
		}
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(p1) : null);
		if (climbTowerGame == null)
		{
			return true;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		if (currEventInfo != null && currEventInfo.IsCompleted && climbTowerGame.GetTowerConfig().EndPoint.Contains(climbTowerGame.GetCurrWayPointId()))
		{
			return true;
		}
		return false;
	}

	public static void ExecuteEvent(int p1, int p2, int p3)
	{
		ClimbTowerEventInfo climbTowerEventInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(p1) : null)?.GetCurrEventInfo();
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p3);
		if (configDataClimbTowerEventInfo == null)
		{
			Debug.LogError($"事件：配置错误id={p3}");
			return;
		}
		ClimbTowerEventType eventType = configDataClimbTowerEventInfo.EventType;
		switch (eventType)
		{
		case ClimbTowerEventType.ClimbTowerEventType_Battle:
			SendStartBattleReq(p1, p3);
			break;
		case ClimbTowerEventType.ClimbTowerEventType_Choose:
			XuanYuanEventChoiceEventUITask.StartTask(p1, p3);
			break;
		case ClimbTowerEventType.ClimbTowerEventType_Dialog:
			DialogUITask.StartDialogUITask(configDataClimbTowerEventInfo.DialogConfig.Dialog, DialogCallType.Normal, OnDialogEnd);
			break;
		case ClimbTowerEventType.ClimbTowerEventType_TreasureCardDrop:
			if (configDataClimbTowerEventInfo.TreasureCardDropConfig.IsCurse)
			{
				XuanYuanEventChoiceCurseUITask.StartTask(p1, p3, climbTowerEventInfo.TreasureCardDropCards);
			}
			else
			{
				XuanYuanEventChoiceTreasureUITask.StartTask(p1, p3, climbTowerEventInfo.TreasureCardDropCards);
			}
			break;
		case ClimbTowerEventType.ClimbTowerEventType_TreasureCardStore:
			XuanYuanEventTreasureStoreUITask.StartTask(p1, p3, configDataClimbTowerEventInfo.TreasureCardStoreConfig.ID);
			break;
		case ClimbTowerEventType.ClimbTowerEventType_TreaureBox:
			SendCommonWaypointEventReq(p1, p3);
			break;
		default:
			Debug.LogError($"事件：配置错误id={p3},type={eventType}");
			break;
		}
	}

	public static void SendCommonWaypointEventReq(int p1, int p2)
	{
		ClimbTowerCompletedWayPointEventReqNetTask climbTowerCompletedWayPointEventReqNetTask = new ClimbTowerCompletedWayPointEventReqNetTask(p1, p2);
		climbTowerCompletedWayPointEventReqNetTask.EventOnStop += CommonWayPointEventReqAck;
		climbTowerCompletedWayPointEventReqNetTask.Start();
	}

	public static void WayPointEventReqAckImp(int p1, int p2, int p3, ClimbTowerCompletedWayPointEventResult p4)
	{
		XuanYuanSwordTowerUITask xuanYuanSwordTowerUITask = UIManager.Instance.FindUITaskWithName(XuanYuanSwordTowerUITask.m_sXuanYuanSwordTowerTaskName) as XuanYuanSwordTowerUITask;
		bool flag = xuanYuanSwordTowerUITask != null && xuanYuanSwordTowerUITask.State == Task.TaskState.Running;
		if (p1 != 0)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p1);
		}
		if (p4 != null && p4.TreaureBoxEventResult != null)
		{
			ShowRewardUITask.StartUITask(p4.TreaureBoxEventResult.CompletedRewards, p2: false, OnShowRewardUITaskStopOrPause);
			return;
		}
		if (p4 != null && p4.ChooseEventResult != null && p4.ChooseEventResult.ReviveCharId > 0)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p4.ChooseEventResult.ReviveCharId);
			if (configDataCharacterInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XuanYuanTowerReviveSuccess), ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey)));
			}
		}
		if (flag)
		{
			if (p1 != 0)
			{
				xuanYuanSwordTowerUITask.ReflashTower();
			}
			else
			{
				xuanYuanSwordTowerUITask.CheckAndExecuteEvent();
			}
		}
	}

	private static void OnShowRewardUITaskStopOrPause()
	{
		if (UIManager.Instance.FindUITaskWithName(XuanYuanSwordTowerUITask.m_sXuanYuanSwordTowerTaskName) is XuanYuanSwordTowerUITask { State: Task.TaskState.Running } xuanYuanSwordTowerUITask && !(null == xuanYuanSwordTowerUITask.m_contextCmp))
		{
			IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(xuanYuanSwordTowerUITask.m_contextCmp.m_towerId) : null);
			if (climbTowerGame != null)
			{
				xuanYuanSwordTowerUITask.CheckAndExecuteEvent();
			}
		}
	}

	private static void OnDialogEnd(int p1)
	{
		if (!(UIManager.Instance.FindUITaskWithName(XuanYuanSwordTowerUITask.m_sXuanYuanSwordTowerTaskName) is XuanYuanSwordTowerUITask { State: Task.TaskState.Running } xuanYuanSwordTowerUITask) || null == xuanYuanSwordTowerUITask.m_contextCmp)
		{
			return;
		}
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(xuanYuanSwordTowerUITask.m_contextCmp.m_towerId) : null);
		if (climbTowerGame != null)
		{
			ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
			ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ((currEventInfo != null) ? ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(currEventInfo.EventId) : null);
			if (configDataClimbTowerEventInfo != null && configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_Dialog)
			{
				SendCommonWaypointEventReq(climbTowerGame.GetTowerId(), climbTowerGame.GetCurrEventInfo().EventId);
			}
		}
	}

	private static void CommonWayPointEventReqAck(Task p1)
	{
		if (p1 is ClimbTowerCompletedWayPointEventReqNetTask climbTowerCompletedWayPointEventReqNetTask)
		{
			WayPointEventReqAckImp(climbTowerCompletedWayPointEventReqNetTask.Result, climbTowerCompletedWayPointEventReqNetTask.m_towerId, climbTowerCompletedWayPointEventReqNetTask.m_eventId, climbTowerCompletedWayPointEventReqNetTask.m_eventResult);
		}
	}

	private static void SendStartBattleReq(int p1, int p2)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null })
		{
			ClimbTowerBattleStartReqNetTask climbTowerBattleStartReqNetTask = new ClimbTowerBattleStartReqNetTask(p1, p2);
			climbTowerBattleStartReqNetTask.EventOnStop += BattleStartNetworkOnStop;
			climbTowerBattleStartReqNetTask.Start();
		}
	}

	private static void BattleStartNetworkOnStop(Task p1)
	{
		ClimbTowerBattleStartReqNetTask climbTowerBattleStartReqNetTask = p1 as ClimbTowerBattleStartReqNetTask;
		if (climbTowerBattleStartReqNetTask.Result != 0)
		{
			WayPointEventReqAckImp(climbTowerBattleStartReqNetTask.Result, climbTowerBattleStartReqNetTask.m_towerId, climbTowerBattleStartReqNetTask.m_eventId, null);
			return;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(climbTowerBattleStartReqNetTask.m_eventId);
		Singleton<BattleManager>.Instance.StartBattle(configDataClimbTowerEventInfo.BattleConfig.BattleSceneId, p2: false, p3: true);
	}

	public static float GetBgScrollNormalPos(int p1, int p2)
	{
		if (p2 > 1)
		{
			if (p1 >= 1)
			{
				return 1f / (float)(p2 - 1) * (float)(p1 - 1);
			}
			return 0f;
		}
		return 1f;
	}
}
