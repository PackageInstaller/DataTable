using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class GameEventStore : BaseStore
{
	private struct DailyReddotInfo
	{
		public double dayTime;

		public string key;
	}

	public int SelectAreaId;

	private Dictionary<int, GameEventData> _gameEventDatasDic = new Dictionary<int, GameEventData>();

	private Dictionary<int, GameEventData> _finishGameEventDatasDic = new Dictionary<int, GameEventData>();

	private Dictionary<int, int> _gameEventDelDic = new Dictionary<int, int>();

	private int m_firstShareRewardType = 1;

	private bool m_isInit;

	private Dictionary<int, DailyReddotInfo> dailyRedootClicked;

	public IReadOnlyDictionary<int, GameEventData> GameEventDataDic => _gameEventDatasDic;

	public void OnSocket_10400(int errorCode, ActivitySync protoData)
	{
		if (protoData == null)
		{
			return;
		}
		if (protoData.delActivitys != null && protoData.delActivitys.Length != 0)
		{
			for (int i = 0; i < protoData.delActivitys.Length; i++)
			{
				int key = (int)protoData.delActivitys[i];
				_gameEventDelDic.set_Item(key, 1);
				if (_gameEventDatasDic.ContainsKey(key))
				{
					_finishGameEventDatasDic.set_Item(key, _gameEventDatasDic.get_Item(key));
					_gameEventDatasDic.Remove(key);
				}
			}
		}
		for (int j = 0; j < protoData.confs.Count; j++)
		{
			ActivityConf activityConf = protoData.confs.get_Item(j);
			int activityId = (int)activityConf.activityId;
			if (_gameEventDelDic.ContainsKey(activityId))
			{
				continue;
			}
			TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(activityId);
			if (data == null)
			{
				continue;
			}
			ActivityType type = (ActivityType)data.type;
			if (!CanShow(type))
			{
				continue;
			}
			if (_gameEventDatasDic.TryGetValue(activityId, out var value))
			{
				value.Populate(activityConf);
				continue;
			}
			GameEventData gameEventData = CreateGameData(type);
			gameEventData.InitEvent(activityId, type);
			gameEventData.Populate(activityConf);
			_gameEventDatasDic.set_Item(activityId, gameEventData);
			AzurWorld.RedDotMgr.RegistRedDot($"GameAct_Events_{activityId}", gameEventData.CheckRedDot);
			AzurWorld.RedDotMgr.RegistRedDot($"GameAct_New_{activityId}", gameEventData.CheckGameEventNew);
			if (m_isInit)
			{
				if (gameEventData is GameEventData_Commit gameEventData_Commit)
				{
					gameEventData_Commit.RegisterSubmitItemRedDots();
				}
				string text = $"GameAct_New_{activityId}";
				if (type == ActivityType.AtDailySign)
				{
					AzurWorld.RedDotMgr.ClearNew(text);
				}
				AzurWorld.RedDotMgr.MarkDirty(text);
			}
		}
		if (protoData.activitys != null && protoData.activitys.Count > 0)
		{
			for (int k = 0; k < protoData.activitys.Count; k++)
			{
				int id = (int)protoData.activitys.get_Item(k).id;
				if (_gameEventDatasDic.TryGetValue(id, out var value2))
				{
					value2.PopulateEventData(protoData.activitys.get_Item(k));
					AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{id}");
					AzurWorld.RedDotMgr.MarkDirty($"GameAct_New_{id}");
				}
			}
		}
		AzurWorld.RedDotMgr.MarkDirty("GameAct");
		if (!m_isInit)
		{
			RegisterReddots();
		}
		m_isInit = true;
		EventAdapter<EGameEventEvent>.GetInstance().Dispatch(EGameEventEvent.gameEventSync);
	}

	public void OnSocket_10442(int errorCode, SCShareFirstRewardSync protoData)
	{
		if (errorCode <= 0)
		{
			m_firstShareRewardType = (int)protoData.shareFirstRewardType;
		}
	}

	private bool CanShow(ActivityType acType)
	{
		if (acType != ActivityType.ATKiboTourGroup)
		{
			_ = 50;
		}
		return true;
	}

	public void ActivityRewardGet(uint[] rewards, uint activityId, Action<bool> callBack = null)
	{
		CSActivityReward cSActivityReward = ProtoFactory.Get<CSActivityReward>();
		cSActivityReward.activityId = activityId;
		cSActivityReward.rewardIdLists = rewards;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityReward, cSActivityReward, (int i, object o) =>
		{
			bool obj = i == 0;
			DataUtil.OnHandleShowRewardWithShowType(i, o, 3);
			VarList varList = VarList.Get();
			varList.AddInt((int)activityId);
			EventAdapter<EGameEventEvent>.GetInstance().Dispatch(EGameEventEvent.refreshEventTabs, varList);
			callBack?.Invoke(obj);
		});
	}

	public void ReqActivityRewardCloseBack(uint[] rewards, uint activityId, Action rewardCloseCallback = null)
	{
		CSActivityReward cSActivityReward = ProtoFactory.Get<CSActivityReward>();
		cSActivityReward.activityId = activityId;
		cSActivityReward.rewardIdLists = rewards;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityReward, cSActivityReward, (int errCode, object o) =>
		{
			if (errCode == 0)
			{
				if (!(o is Rewards rewards2))
				{
					MJLog.LogError("[{0}] 获取奖励数据失败！预期的类型：{1}；得到：{2}", ELogModule.Home, "Rewards", o.GetType());
				}
				else
				{
					DataUtil.ParseRewardConfig(rewards2.rewards, needSort: true);
					WorldHelper.GetRewardData(rewards2, DataConst.tempDropRewardList);
					AzurWorld.RewardManager.ShowFullPageReward(rewards2.rewards, rewardCloseCallback, null);
					VarList varList = VarList.Get();
					varList.AddInt((int)activityId);
					EventAdapter<EGameEventEvent>.GetInstance().Dispatch(EGameEventEvent.refreshEventTabs, varList);
				}
			}
		});
	}

	public void Req_ActivityShareReward(int activityId, Action<bool> callBack = null)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)activityId;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityRewardAppShare, cSUint, (int errorCode, object rspData) =>
		{
			bool obj = errorCode == 0;
			DataUtil.OnHandleShowRewardWithShowType(errorCode, rspData, 3);
			callBack?.Invoke(obj);
		});
	}

	public void ReqActivityConditionOpen(uint activityId)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = activityId;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityConditionOpen, cSUint);
	}

	public void Req_ShareFirstReward(uint shareType, Action<int, object> callback = null)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = shareType;
		NetManager.SendMessage(CSProtoIDType.CSProtoShareFirstReward, cSUint, (int errorCode, object rspData) =>
		{
			callback?.Invoke(errorCode, rspData);
		});
	}

	public Dictionary<int, GameEventData> GetGameEventDataAll()
	{
		return _gameEventDatasDic;
	}

	public bool IsGameEventCompleted(int id)
	{
		if (_gameEventDelDic.ContainsKey(id))
		{
			return true;
		}
		if (TryGetGameEventData(id, out var gameEventData))
		{
			return gameEventData.IsActivityCompleted();
		}
		return false;
	}

	public bool TryGetGameEventData(int id, out GameEventData gameEventData)
	{
		return GameEventDataDic.TryGetValue(id, out gameEventData);
	}

	public GameEventData GetHistoryGameEventData(int id)
	{
		if (GameEventDataDic.TryGetValue(id, out var value))
		{
			return value;
		}
		_finishGameEventDatasDic.TryGetValue(id, out value);
		return value;
	}

	public GameEventData GetGameEventDataByType(int actType)
	{
		foreach (KeyValuePair<int, GameEventData> item in GameEventDataDic)
		{
			GameEventData value = item.Value;
			if (value.Type == (ActivityType)actType)
			{
				return value;
			}
		}
		return null;
	}

	public T GetGameEventDataByClass<T>() where T : GameEventData
	{
		foreach (KeyValuePair<int, GameEventData> item in GameEventDataDic)
		{
			GameEventData value = item.Value;
			if (value.GetType() == typeof(T))
			{
				return (T)value;
			}
		}
		return null;
	}

	public GameEventRewardState GetGameEventRewardStateData(int actId, int rewardId)
	{
		if (TryGetGameEventData(actId, out var gameEventData))
		{
			return gameEventData.GetGameEventRewardState(rewardId);
		}
		return null;
	}

	public ActivityRewardState GetGameEventRewardState(int actId, int rewardId)
	{
		if (TryGetGameEventData(actId, out var gameEventData))
		{
			GameEventRewardState gameEventRewardState = gameEventData.GetGameEventRewardState(rewardId);
			if (gameEventRewardState != null)
			{
				return gameEventRewardState.reward_state;
			}
		}
		return ActivityRewardState.ArsNone;
	}

	public int GetFirstShareRewardType()
	{
		return m_firstShareRewardType;
	}

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		m_isInit = false;
		_gameEventDelDic.Clear();
		UnRegisterReddots();
		ClearEventDatasDic();
	}

	public void ClearEventDatasDic()
	{
		_gameEventDatasDic.Clear();
		_finishGameEventDatasDic.Clear();
	}

	public static GameEventStore GetStore()
	{
		return StoreManager.GetStore<GameEventStore>();
	}

	public GameEventData CreateGameData(ActivityType type)
	{
		return type switch
		{
			ActivityType.AtSign => ClassManager.Get<GameEventData_Attendance>(), 
			ActivityType.ATMain => ClassManager.Get<GameEventData_MainTaskReward>(), 
			ActivityType.AtDailySign => ClassManager.Get<GameEventData_DailySign>(), 
			ActivityType.ATLevel => ClassManager.Get<GameEventData_StarLevel>(), 
			ActivityType.ATKiboTourGroup => ClassManager.Get<GameEventData_KiboTravel>(), 
			ActivityType.AtKiboDuel => ClassManager.Get<GameEventData_KiboBattle>(), 
			ActivityType.AtSubmitItemTask => ClassManager.Get<GameEventData_Commit>(), 
			ActivityType.AtDoubleDrop => ClassManager.Get<GameEventData_DoubleDrop>(), 
			ActivityType.AtParty => ClassManager.Get<GameEventData_Party>(), 
			ActivityType.AtGrowup => ClassManager.Get<GameEventData_Scenario>(), 
			ActivityType.AtNday => ClassManager.Get<GameEventData_NDays>(), 
			ActivityType.AtJadegameWeb => ClassManager.Get<GameEventData_XiaoYuEntrance>(), 
			ActivityType.ATCompanion => ClassManager.Get<GameEventData_BondsMission>(), 
			ActivityType.AtRepeatEvent => ClassManager.Get<GameEventData_Redungeon>(), 
			ActivityType.ATTeachingUp => ClassManager.Get<GameEventData_HeroTrial>(), 
			ActivityType.AtJourney => ClassManager.Get<GameEventData_TravelLog>(), 
			ActivityType.AtSunset => ClassManager.Get<GameEventData_Sunset>(), 
			ActivityType.ATOnlyShow => ClassManager.Get<GameEventData_SpecialProbabilityBoost>(), 
			ActivityType.AtDailyTask => ClassManager.Get<GameEventData_Task>(), 
			ActivityType.AtVersionSign => ClassManager.Get<GameEventData_VersionSign>(), 
			ActivityType.AtFollow => ClassManager.Get<GameEventData_Follow>(), 
			ActivityType.AtKiboSurvey => ClassManager.Get<GameEventData_KiboSurvey>(), 
			ActivityType.ATLinkVehicle => ClassManager.Get<GameEventData_LinkVehicle>(), 
			ActivityType.AtSimpleSign => ClassManager.Get<GameEventData_SimpleSign>(), 
			_ => ClassManager.Get<GameEventData>(), 
		};
	}

	private void RegisterReddots()
	{
		if (AzurWorld.TaskMgr != null)
		{
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerTaskDeleteSync, OnTaskCompleteHandle);
		}
		AzurWorld.RedDotMgr.RegistRedDot("GameAct", IsHaveGameEventReddot);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnSubmitItemBagChanged);
		foreach (GameEventData value in GameEventDataDic.Values)
		{
			if (value is GameEventData_Commit gameEventData_Commit)
			{
				gameEventData_Commit.RegisterSubmitItemRedDots();
			}
		}
	}

	private void UnRegisterReddots()
	{
		foreach (KeyValuePair<int, GameEventData> item in GameEventDataDic)
		{
			GameEventData value = item.Value;
			if (value is GameEventData_Commit gameEventData_Commit)
			{
				gameEventData_Commit.UnRegisterSubmitItemRedDots();
			}
			AzurWorld.RedDotMgr.UnRegistRedDot($"GameAct_Events_{value.ID}");
			AzurWorld.RedDotMgr.UnRegistRedDot($"GameAct_New_{value.ID}");
		}
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnSubmitItemBagChanged);
		if (AzurWorld.TaskMgr != null)
		{
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerTaskDeleteSync, OnTaskCompleteHandle);
		}
		AzurWorld.RedDotMgr.UnRegistRedDot("GameAct");
	}

	public void MarkAllGameEventReddot()
	{
		foreach (KeyValuePair<int, GameEventData> item in GameEventDataDic)
		{
			GameEventData value = item.Value;
			if (value.IsCanSee())
			{
				string text = $"GameAct_New_{value.ID}";
				if (value.Type == ActivityType.AtDailySign)
				{
					AzurWorld.RedDotMgr.ClearNew(text);
				}
				AzurWorld.RedDotMgr.MarkDirty(text);
				AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{value.ID}");
			}
		}
		AzurWorld.RedDotMgr.MarkDirty("GameAct");
	}

	private bool IsHaveGameEventReddot(RedDotNode node)
	{
		foreach (KeyValuePair<int, GameEventData> item in GameEventDataDic)
		{
			GameEventData value = item.Value;
			if (value.IsCanSee())
			{
				if (value.Type != ActivityType.AtDailySign && !AzurWorld.RedDotMgr.HaveNew($"GameAct_New_{value.ID}"))
				{
					return true;
				}
				if (value.GetRedState() || value.GetPtShopRedState())
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnSubmitItemBagChanged(EBagEvent id, VarList args)
	{
		foreach (GameEventData value in GameEventDataDic.Values)
		{
			if (value is GameEventData_Commit gameEventData_Commit)
			{
				gameEventData_Commit.RefreshSubmitItemRedDots();
			}
		}
	}

	private void InitDailyReddot()
	{
		if (dailyRedootClicked == null)
		{
			dailyRedootClicked = new Dictionary<int, DailyReddotInfo>();
		}
		int id = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.id;
		string localStringVal = GameUtil.GetLocalStringVal("RedDot_Daily");
		int num = TDGameTable.QueryInt(ConstType.DAILY_REFRESH_TIME);
		double num2 = TimeUtility.TimestampOfDate(TimeUtility.NowServer - (double)(3600 * num));
		if (!string.IsNullOrEmpty(localStringVal))
		{
			string[] array = localStringVal.Split(',');
			DailyReddotInfo value = new DailyReddotInfo
			{
				dayTime = int.Parse(array[1])
			};
			if (array.Length > 1)
			{
				value.key = array[1];
			}
			if (num2 == value.dayTime)
			{
				dailyRedootClicked.set_Item(id, value);
				return;
			}
			GameUtil.ClearLocalValue("RedDot_Daily");
		}
		DailyReddotInfo value2 = new DailyReddotInfo
		{
			dayTime = num2
		};
		dailyRedootClicked.set_Item(id, value2);
	}

	public bool HaveDailyReddot(string key)
	{
		if (dailyRedootClicked == null)
		{
			InitDailyReddot();
		}
		int id = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.id;
		int num = TDGameTable.QueryInt(ConstType.DAILY_REFRESH_TIME);
		double num2 = TimeUtility.TimestampOfDate(TimeUtility.NowServer - (double)(3600 * num));
		if (!dailyRedootClicked.TryGetValue(id, out var value))
		{
			value = default;
		}
		if (value.dayTime != num2)
		{
			value = new DailyReddotInfo
			{
				dayTime = num2
			};
			dailyRedootClicked.set_Item(id, value);
		}
		else if (!string.IsNullOrEmpty(value.key) && value.key == key)
		{
			return true;
		}
		return false;
	}

	private void SaveDailyReddot(string key)
	{
		if (!HaveDailyReddot(key))
		{
			int id = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.id;
			DailyReddotInfo value = dailyRedootClicked.get_Item(id);
			value.key = key;
			dailyRedootClicked.set_Item(id, value);
			string value2 = $"{value.dayTime},{value.key}";
			GameUtil.SetLocalValue("RedDot_Daily", value2);
		}
	}

	private void OnTaskCompleteHandle(ETaskEvent id, VarList args)
	{
		foreach (KeyValuePair<int, GameEventData> item in GameEventDataDic)
		{
			GameEventData value = item.Value;
			if (value.IsCanSee())
			{
				AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{value.ID}");
			}
		}
		AzurWorld.RedDotMgr.MarkDirty("GameAct");
	}
}
