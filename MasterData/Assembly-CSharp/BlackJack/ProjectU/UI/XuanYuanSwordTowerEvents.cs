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

	public static void CheckTeamAndOpenTower(int _1, UIIntent _1 = null, Action<bool> _1 = null)
	{
		if (!XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			_1?.Invoke(obj: false);
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IClimbTowerGame climbTowerGame = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024OID(_1) : null);
		if (climbTowerGame != null)
		{
			XuanYuanSwordTowerUITask.StartTaskFromTeam(_1, _1, _1);
		}
		else if (projectUPlayerContext.GamePlayer._0024XID(_1) <= 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanSwordChallgeLimit));
			_1?.Invoke(obj: false);
		}
		else
		{
			XuanYuanSelectDifficultyUITask.StartTask(_1);
		}
	}

	public static void OnSelectDifficultyConfirm(int _1, bool _1)
	{
		XuanYuanSwordTowerClimbData.Instance.SelectDifficulty = _1;
		if (!_1)
		{
			XuanYuanSwordTowerClimbData.Instance.SetRestrictIds(null);
		}
		XYSCharacterSelectUITask.StartUITask(new UIIntentReturnable(UIManager.Instance.FindUITaskWithName(typeof(XuanYuanSelectDifficultyUITask).Name)?.CurrentIntent, typeof(XYSCharacterSelectUITask).Name));
	}

	public static void OnSelectCharactersConfirm(List<int> _1, Action<bool> _1 = null)
	{
		XuanYuanSwordTowerClimbData.Instance.SelectHeroIds = _1;
		int towerId = XuanYuanSwordTowerClimbData.Instance.TowerId;
		UIIntent uIIntent = UIManager.Instance.FindUITaskWithName(typeof(XuanYuanSwordMainUITask).Name)?.CurrentIntent;
		XuanYuanSwordTowerUITask.StartTaskFromTeam(towerId, uIIntent, _1);
	}

	public static bool IsTreasureSeldout(int _1, int _1, int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int _2 = 0;
		projectUPlayerContext.GamePlayer._0024uID(_1, _1, _1, out _2);
		return _2 == 10015;
	}

	public static bool CanReviveChar(int _1)
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(_1) : null);
		if (climbTowerGame == null)
		{
			return false;
		}
		return climbTowerGame.GetDeadCharIds().Count() > 0;
	}

	public static bool IsInLastWaypoint(int _1)
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(_1) : null);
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

	public static bool IsInBattleEvent(int _1)
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(_1) : null);
		if (climbTowerGame == null)
		{
			return false;
		}
		ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
		int num = currEventInfo?.EventId ?? 0;
		bool num2 = currEventInfo?.IsCompleted ?? false;
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(num);
		if (!num2 && configDataClimbTowerEventInfo != null && configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_Battle)
		{
			return true;
		}
		return false;
	}

	public static bool IsEventType(int _1, ClimbTowerEventType _1)
	{
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		if (configDataClimbTowerEventInfo != null)
		{
			return configDataClimbTowerEventInfo.EventType == _1;
		}
		return false;
	}

	public static bool IsLastWaypointComplete(int _1, bool _1 = true)
	{
		if (!XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return true;
		}
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(_1) : null);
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

	public static void ExecuteEvent(int _1, int _1, int _1)
	{
		ClimbTowerEventInfo climbTowerEventInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(_1) : null)?.GetCurrEventInfo();
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1);
		if (configDataClimbTowerEventInfo == null)
		{
			Debug.LogError($"事件：配置错误id={_1}");
			return;
		}
		ClimbTowerEventType eventType = configDataClimbTowerEventInfo.EventType;
		switch (eventType)
		{
		case ClimbTowerEventType.ClimbTowerEventType_Battle:
			SendStartBattleReq(_1, _1);
			break;
		case ClimbTowerEventType.ClimbTowerEventType_Choose:
			XuanYuanEventChoiceEventUITask.StartTask(_1, _1);
			break;
		case ClimbTowerEventType.ClimbTowerEventType_Dialog:
			DialogUITask.StartDialogUITask(configDataClimbTowerEventInfo.DialogConfig.Dialog, DialogCallType.Normal, OnDialogEnd);
			break;
		case ClimbTowerEventType.ClimbTowerEventType_TreasureCardDrop:
			if (configDataClimbTowerEventInfo.TreasureCardDropConfig.IsCurse)
			{
				XuanYuanEventChoiceCurseUITask.StartTask(_1, _1, climbTowerEventInfo.TreasureCardDropCards);
			}
			else
			{
				XuanYuanEventChoiceTreasureUITask.StartTask(_1, _1, climbTowerEventInfo.TreasureCardDropCards);
			}
			break;
		case ClimbTowerEventType.ClimbTowerEventType_TreasureCardStore:
			XuanYuanEventTreasureStoreUITask.StartTask(_1, _1, configDataClimbTowerEventInfo.TreasureCardStoreConfig.ID);
			break;
		case ClimbTowerEventType.ClimbTowerEventType_TreaureBox:
			SendCommonWaypointEventReq(_1, _1);
			break;
		default:
			Debug.LogError($"事件：配置错误id={_1},type={eventType}");
			break;
		}
	}

	public static void SendCommonWaypointEventReq(int _1, int _1)
	{
		ClimbTowerCompletedWayPointEventReqNetTask climbTowerCompletedWayPointEventReqNetTask = new ClimbTowerCompletedWayPointEventReqNetTask(_1, _1);
		climbTowerCompletedWayPointEventReqNetTask.EventOnStop += CommonWayPointEventReqAck;
		climbTowerCompletedWayPointEventReqNetTask.Start();
	}

	public static void WayPointEventReqAckImp(int _1, int _1, int _1, ClimbTowerCompletedWayPointEventResult _1)
	{
		XuanYuanSwordTowerUITask xuanYuanSwordTowerUITask = UIManager.Instance.FindUITaskWithName(XuanYuanSwordTowerUITask.m_sXuanYuanSwordTowerTaskName) as XuanYuanSwordTowerUITask;
		bool flag = xuanYuanSwordTowerUITask != null && xuanYuanSwordTowerUITask.State == Task.TaskState.Running;
		if (_1 != 0)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_1);
		}
		if (_1 != null && _1.TreaureBoxEventResult != null)
		{
			ShowRewardUITask.StartUITask(_1.TreaureBoxEventResult.CompletedRewards, _1: false, OnShowRewardUITaskStopOrPause);
			return;
		}
		if (_1 != null && _1.ChooseEventResult != null && _1.ChooseEventResult.ReviveCharId > 0)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.ChooseEventResult.ReviveCharId);
			if (configDataCharacterInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanTowerReviveSuccess), ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey)));
			}
		}
		if (flag)
		{
			if (_1 != 0)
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
			IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(xuanYuanSwordTowerUITask.m_contextCmp.m_towerId) : null);
			if (climbTowerGame != null)
			{
				xuanYuanSwordTowerUITask.CheckAndExecuteEvent();
			}
		}
	}

	private static void OnDialogEnd(int _1)
	{
		if (!(UIManager.Instance.FindUITaskWithName(XuanYuanSwordTowerUITask.m_sXuanYuanSwordTowerTaskName) is XuanYuanSwordTowerUITask { State: Task.TaskState.Running } xuanYuanSwordTowerUITask) || null == xuanYuanSwordTowerUITask.m_contextCmp)
		{
			return;
		}
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(xuanYuanSwordTowerUITask.m_contextCmp.m_towerId) : null);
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

	private static void CommonWayPointEventReqAck(Task _1)
	{
		if (_1 is ClimbTowerCompletedWayPointEventReqNetTask climbTowerCompletedWayPointEventReqNetTask)
		{
			WayPointEventReqAckImp(climbTowerCompletedWayPointEventReqNetTask.Result, climbTowerCompletedWayPointEventReqNetTask.m_towerId, climbTowerCompletedWayPointEventReqNetTask.m_eventId, climbTowerCompletedWayPointEventReqNetTask.m_eventResult);
		}
	}

	private static void SendStartBattleReq(int _1, int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null })
		{
			ClimbTowerBattleStartReqNetTask climbTowerBattleStartReqNetTask = new ClimbTowerBattleStartReqNetTask(_1, _1);
			climbTowerBattleStartReqNetTask.EventOnStop += BattleStartNetworkOnStop;
			climbTowerBattleStartReqNetTask.Start();
		}
	}

	private static void BattleStartNetworkOnStop(Task _1)
	{
		ClimbTowerBattleStartReqNetTask climbTowerBattleStartReqNetTask = _1 as ClimbTowerBattleStartReqNetTask;
		if (climbTowerBattleStartReqNetTask.Result != 0)
		{
			WayPointEventReqAckImp(climbTowerBattleStartReqNetTask.Result, climbTowerBattleStartReqNetTask.m_towerId, climbTowerBattleStartReqNetTask.m_eventId, null);
			return;
		}
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(climbTowerBattleStartReqNetTask.m_eventId);
		Singleton<BattleManager>.Instance.StartBattle(configDataClimbTowerEventInfo.BattleConfig.BattleSceneId, false, true);
	}

	public static float GetBgScrollNormalPos(int _1, int _1)
	{
		if (_1 > 1)
		{
			if (_1 >= 1)
			{
				return 1f / (float)(_1 - 1) * (float)(_1 - 1);
			}
			return 0f;
		}
		return 1f;
	}
}
