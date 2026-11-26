using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using XLua;

namespace Lens.Gameplay.UI;

public class EntrustTaskNewStore : BaseStore
{
	public class Event
	{
		public static string entrustTaskGroupFolder = "entrustTaskGroupFolder";

		public static string entrustLevelSelect = "entrustLevelSelect";

		public static string entrustInfoRefresh = "entrustInfoRefresh";

		public static string entrustRewardRefresh = "entrustRewardRefresh";

		public static string entrustTrainRefresh = "entrustTrainRefresh";

		public static string entrustEnter = "entrustEnter";

		public static string entrustReturnToMain = "entrustReturnToMain";

		public static string entrustEnterDetail = "entrustEnterDetail";

		public static string entrustMultiCoopInfoRefresh = "entrustMultiCoopInfoRefresh";

		public static string entrustMultiCoopRewardRefresh = "entrustMultiCoopRewardRefresh";

		public static string entrustKiboInfoRefresh = "entrustKiboInfoRefresh";
	}

	public enum TrainTaskType
	{
		none,
		dungeon,
		hero,
		kiBoDuel
	}

	public class Info
	{
		public Dictionary<uint, bool> trainTaskRecord = new Dictionary<uint, bool>();
	}

	public class RuneInfoRecord
	{
		public int runeId;

		public int needTargetNum;

		public ulong heroGuid;

		public bool canEquip;

		public int currentRank;

		public bool isEquiped;

		public int slotId;

		public int itemId;

		public int entrustId;

		public int curWorldId;

		public int state;

		public bool bRuneJump;
	}

	private Dictionary<string, Action<object>> eventDic = new Dictionary<string, Action<object>>();

	private LuaEventListener LuaListen;

	public const string RoleTaskRedStr = "EntrustTrain_{0}";

	private IReadOnlyList<IReadOnlyList<int>> m_EquivalentTrainTaskGroups;

	public Info data;

	private RuneInfoRecord _runeInfoRecord = new RuneInfoRecord();

	private bool _bRuneRestore;

	private int _curChallengeEntrustId;

	private int _voiceId;

	private string _voiceName;

	private int _lastCameraBlendStyle = -1;

	private readonly List<int> _settlementHiddenEntityIds = new List<int>();

	public Dictionary<int, EntrustInfoData> EntrustInfo { get; private set; } = new Dictionary<int, EntrustInfoData>();

	public Dictionary<int, EntrustRewardInfo> EntrustReward { get; private set; } = new Dictionary<int, EntrustRewardInfo>();

	public Dictionary<int, EntrustKiboInfoData> EntrustKiboInfo { get; private set; } = new Dictionary<int, EntrustKiboInfoData>();

	public Dictionary<int, MultiCoopInfoData> MultiCoopInfo { get; private set; } = new Dictionary<int, MultiCoopInfoData>();

	public Dictionary<int, MultiCoopRewardData> MultiCoopReward { get; private set; } = new Dictionary<int, MultiCoopRewardData>();

	public Dictionary<int, bool> TrainTaskRecord { get; private set; } = new Dictionary<int, bool>();

	public MultiSettlementPresentation MultiSettlement { get; } = new MultiSettlementPresentation();

	public event Action<object> OnEntrustTaskGroupFolder;

	public event Action<object> OnEntrustLevelSelect;

	public event Action<object> OnEntrustInfoRefresh;

	public event Action<object> OnEntrustRewardRefresh;

	public event Action<object> OnEntrustTrainRefresh;

	public event Action<object> OnEntrustEnter;

	public event Action<object> OnEntrustReturnToMain;

	public event Action<object> OnEntrustEnterDetail;

	public event Action<object> OnEntrustKiboInfoRefresh;

	public event Action<object> OnEntrustMultiCoopInfoRefresh;

	public event Action<object> OnEntrustMultiCoopRewardRefresh;

	public event Action<object> OnIntroductoryTrainingRefresh;

	private void Awake()
	{
	}

	private void InitEvents()
	{
		LuaListen = new LuaEventListener();
		eventDic.Clear();
		eventDic.Add(Event.entrustTaskGroupFolder, (object obj) =>
		{
			OnEntrustTaskGroupFolder?.Invoke(obj);
		});
		eventDic.Add(Event.entrustLevelSelect, (object obj) =>
		{
			OnEntrustLevelSelect?.Invoke(obj);
		});
		eventDic.Add(Event.entrustInfoRefresh, (object obj) =>
		{
			OnEntrustInfoRefresh?.Invoke(obj);
		});
		eventDic.Add(Event.entrustRewardRefresh, (object obj) =>
		{
			OnEntrustRewardRefresh?.Invoke(obj);
		});
		eventDic.Add(Event.entrustTrainRefresh, (object obj) =>
		{
			OnEntrustTrainRefresh?.Invoke(obj);
		});
		eventDic.Add(Event.entrustEnter, (object obj) =>
		{
			OnEntrustEnter?.Invoke(obj);
		});
		eventDic.Add(Event.entrustReturnToMain, (object obj) =>
		{
			OnEntrustReturnToMain?.Invoke(obj);
		});
		eventDic.Add(Event.entrustEnterDetail, (object obj) =>
		{
			OnEntrustEnterDetail?.Invoke(obj);
		});
		eventDic.Add(Event.entrustMultiCoopInfoRefresh, (object obj) =>
		{
			OnEntrustMultiCoopInfoRefresh?.Invoke(obj);
		});
		eventDic.Add(Event.entrustMultiCoopRewardRefresh, (object obj) =>
		{
			OnEntrustMultiCoopRewardRefresh?.Invoke(obj);
		});
		eventDic.Add(Event.entrustKiboInfoRefresh, (object obj) =>
		{
			OnEntrustKiboInfoRefresh?.Invoke(obj);
		});
	}

	public void DoStart(TrainTaskType selectType, uint taskId, bool backToAct = false, int actRestoreIdx = 0, int actId = 0)
	{
		if (actId <= 0)
		{
			actId = ((selectType == TrainTaskType.hero) ? LuaShitManager.L_GameEventStore.DoFunc<int, int>("getIdByType", 110) : 0);
		}
		checkAndGo(selectType, taskId, (uint)actId);
		if (backToAct && actId != 0)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("gameEventId", actId);
			luaOptions.table.Set("gameEventParam", actRestoreIdx);
			AzurWorld.UIRestoreMgr.TagUIRestoreData("pageGameAct", luaOptions);
		}
		else
		{
			PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam = ClassManager.Get<PageDungeonEntrustEntranceParam>();
			pageDungeonEntrustEntranceParam.OnReset();
			pageDungeonEntrustEntranceParam.chekcGuid = true;
			pageDungeonEntrustEntranceParam.SelectType = selectType;
			pageDungeonEntrustEntranceParam.TaskId = taskId;
			pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.IntroductoryTraining;
			AzurWorld.UIRestoreMgr.TagUIRestoreData("pageDungeonEntrustEntrance", pageDungeonEntrustEntranceParam);
		}
	}

	private void checkAndGo(TrainTaskType SelectType, uint taskId, uint activityId)
	{
		if (SelectType == TrainTaskType.dungeon || SelectType == TrainTaskType.hero)
		{
			req_CSProtoTeachStart(taskId, activityId);
			return;
		}
		int dungeonId = TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetData((int)taskId).dungeonId;
		KiBoDuelLuaWrapper.SetCurrentLevel(dungeonId);
		ReqCSProtoKiboDuelStart((uint)dungeonId);
	}

	public void req_CSProtoTeachStart(uint taskId, uint activityId, Action call = null)
	{
		TeachingStart teachingStart = ProtoFactory.Get<TeachingStart>();
		teachingStart.id = taskId;
		teachingStart.activityId = activityId;
		NetManager.SendMessage(CSProtoIDType.CSProtoTeachStart, teachingStart, (int id, object obj) =>
		{
			if (id <= 0)
			{
				call?.Invoke();
			}
		}, isMask: false);
	}

	public void ReqCSProtoKiboDuelStart(uint duelId, Action callback = null)
	{
	}

	public void req_enterEntrustLevel(uint levelId, Action callback = null)
	{
		CSEnterEntrust cSEnterEntrust = ProtoFactory.Get<CSEnterEntrust>();
		cSEnterEntrust.entrustId = levelId;
		NetManager.SendMessage(CSProtoIDType.CSProtoEnterEntrust, cSEnterEntrust, (int errorCode, object rspData) =>
		{
			if (errorCode <= 0)
			{
				callback?.Invoke();
			}
		});
	}

	public void req_getEntrustReward(List<int> rewardIdList, Action callback = null)
	{
		req_getEntrustReward(rewardIdList, callback, null);
	}

	public void req_getEntrustReward(List<int> rewardIdList, Action callback, Action<int> completedCallback)
	{
		CSEntrustStarReward cSEntrustStarReward = ProtoFactory.Get<CSEntrustStarReward>();
		cSEntrustStarReward.rewardIdLists = new uint[rewardIdList.Count];
		for (int i = 0; i < rewardIdList.Count; i++)
		{
			cSEntrustStarReward.rewardIdLists[i] = (uint)rewardIdList.get_Item(i);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoEntrustStarReward, cSEntrustStarReward, (int errorCode, object rspData) =>
		{
			try
			{
				DataUtil.OnHandleShowReward(errorCode, rspData);
				if (errorCode <= 0)
				{
					callback?.Invoke();
				}
			}
			finally
			{
				completedCallback?.Invoke(errorCode);
			}
		}, isMask: false);
	}

	public void RspEntrustInfo(SCEntrustInfoSync data, int errorCode)
	{
		foreach (EntrustInfo data2 in data.datas)
		{
			int entrustId = (int)data2.entrustId;
			if (!EntrustInfo.ContainsKey(entrustId))
			{
				EntrustInfo.set_Item(entrustId, new EntrustInfoData
				{
					Star = 0,
					FinishTime = 86400L
				});
			}
			EntrustInfo.get_Item(entrustId).EntrustStar = (int)data2.entrustStar;
			EntrustInfo.get_Item(entrustId).SuccessTime = (int)data2.successTime;
		}
		call(Event.entrustInfoRefresh);
	}

	public void rsp_entrustReward(List<EntrustStarReward> datas, int errorCode)
	{
		if (datas == null || datas.Count <= 0)
		{
			return;
		}
		foreach (EntrustStarReward data in datas)
		{
			EntrustReward.set_Item((int)data.rewardId, new EntrustRewardInfo
			{
				RewardId = (int)data.rewardId,
				RewardTime = data.rewardTime
			});
		}
		call(Event.entrustRewardRefresh);
	}

	public void rsp_entrustKiboInfo(object data, int errorCode)
	{
		if (!(data is Dictionary<string, object> dictionary))
		{
			return;
		}
		if (dictionary.ContainsKey("data") && dictionary.get_Item("data") is List<object> list)
		{
			foreach (object item in list)
			{
				if (item is Dictionary<string, object> dictionary2)
				{
					int num = Convert.ToInt32(dictionary2.get_Item("kibo_dule_id"));
					if (!EntrustKiboInfo.ContainsKey(num))
					{
						EntrustKiboInfo.set_Item(num, new EntrustKiboInfoData
						{
							Star = 0,
							FinishTime = 86400L
						});
					}
					EntrustKiboInfo.get_Item(num).KiboDuleId = num;
					EntrustKiboInfo.get_Item(num).EntrustStar = Convert.ToInt32(dictionary2.get_Item("entrust_star"));
					EntrustKiboInfo.get_Item(num).SuccessTime = Convert.ToInt64(dictionary2.get_Item("success_time"));
				}
			}
		}
		if (dictionary.ContainsKey("records") && dictionary.get_Item("records") is List<object> list2)
		{
			foreach (object item2 in list2)
			{
				if (item2 is Dictionary<string, object> dictionary3)
				{
					int num2 = Convert.ToInt32(dictionary3.get_Item("id"));
					if (!EntrustKiboInfo.ContainsKey(num2))
					{
						EntrustKiboInfo.set_Item(num2, new EntrustKiboInfoData
						{
							EntrustStar = 0,
							SuccessTime = 1L
						});
					}
					EntrustKiboInfo.get_Item(num2).KiboDuleId = num2;
					EntrustKiboInfo.get_Item(num2).Star = Convert.ToInt32(dictionary3.get_Item("star"));
					EntrustKiboInfo.get_Item(num2).FinishTime = Convert.ToInt64(dictionary3.get_Item("success_time"));
				}
			}
		}
		refershKiboData();
		call(Event.entrustKiboInfoRefresh);
		if (!dictionary.ContainsKey("records") || !(dictionary.get_Item("records") is List<object> list3))
		{
			return;
		}
		foreach (object item3 in list3)
		{
			if (item3 is Dictionary<string, object> dictionary4)
			{
				int dungeonId = TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetData(Convert.ToInt32(dictionary4.get_Item("id"))).dungeonId;
				if (dungeonId > 0 && Convert.ToInt64(dictionary4.get_Item("success_time")) > 0)
				{
					TrainTaskRecord.set_Item(dungeonId, true);
				}
			}
		}
	}

	public void RspSyncTrainTaskCompletedData(object data, int errorCode)
	{
		foreach (KeyValuePair<string, object> item in (data as Dictionary<string, object>) ?? new Dictionary<string, object>())
		{
			if (!(item.Value is List<object> list))
			{
				continue;
			}
			foreach (object item2 in list)
			{
				int key = Convert.ToInt32(item2);
				TrainTaskRecord.set_Item(key, true);
			}
		}
	}

	public void ReqEnterMultiCoopLevel(int levelId, Action callback = null)
	{
		CSEnterEntrust cSEnterEntrust = ProtoFactory.Get<CSEnterEntrust>();
		cSEnterEntrust.entrustId = (uint)levelId;
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignCreate, cSEnterEntrust, (int errorCode, object rspData) =>
		{
			if (errorCode <= 0)
			{
				callback?.Invoke();
			}
		});
	}

	public void RspMultiCoopInfo(object data, int errorCode)
	{
		if (!(data is Dictionary<string, object> dictionary) || !dictionary.ContainsKey("data") || !(dictionary.get_Item("data") is List<object> list))
		{
			return;
		}
		foreach (object item in list)
		{
			if (item is Dictionary<string, object> dictionary2)
			{
				int key = Convert.ToInt32(dictionary2.get_Item("entrust_id"));
				MultiCoopInfo.set_Item(key, new MultiCoopInfoData
				{
					EntrustRank = Convert.ToInt32(dictionary2.get_Item("entrust_rank")),
					EntrustScore = Convert.ToInt32(dictionary2.get_Item("entrust_score")),
					SuccessTime = Convert.ToInt64(dictionary2.get_Item("success_time"))
				});
			}
		}
		call(Event.entrustMultiCoopInfoRefresh);
	}

	public void RspMultiCoopReward(object data, int errorCode)
	{
		if (!(data is Dictionary<string, object> dictionary) || !dictionary.ContainsKey("data") || !(dictionary.get_Item("data") is List<object> list))
		{
			return;
		}
		foreach (object item in list)
		{
			if (item is Dictionary<string, object> dictionary2)
			{
				int num = Convert.ToInt32(dictionary2.get_Item("reward_id"));
				MultiCoopReward.set_Item(num, new MultiCoopRewardData
				{
					RewardId = num,
					RewardTime = Convert.ToInt64(dictionary2.get_Item("reward_time"))
				});
			}
		}
		call(Event.entrustMultiCoopRewardRefresh);
	}

	private void refershKiboData()
	{
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		foreach (KeyValuePair<int, TDKiboDuelGroup> item in TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance())
		{
			TDKiboDuelGroup value = item.Value;
			int key = item.Key;
			WorldAdapter.CheckConditionIsComplete(value.unlockCondition, isGroup: true);
			List<int> preConditionOfKiboDuelGroupTable = store.GetPreConditionOfKiboDuelGroupTable(key);
			bool flag = checkEntrustKiboBattleSuc(preConditionOfKiboDuelGroupTable);
			string k = $"EntrustBattleTask_{key}";
			if (!AzurWorld.RedDotMgr.HaveNew(k) & flag)
			{
				AzurWorld.RedDotMgr.ClearNew(k);
			}
			else
			{
				AzurWorld.RedDotMgr.MarkNew(k);
			}
		}
	}

	private void Call(Delegate del)
	{
		del?.DynamicInvoke();
	}

	private Action<object> GetAction(string eventName)
	{
		Action<object> value = null;
		if (eventDic.TryGetValue(eventName, out value))
		{
			return value;
		}
		return null;
	}

	public void call(string eventName, int param)
	{
		GetAction(eventName)?.Invoke(param);
		LuaListen.dispatch(eventName, param);
	}

	public void call(string eventName, LuaFunction param = null)
	{
		GetAction(eventName)?.Invoke(null);
		LuaListen.dispatch(eventName, null);
		param?.Call();
	}

	public void listenCallFunc(string eventName, LuaFunction action, LuaTable self)
	{
		LuaListen.listenCallFunc(eventName, action, self);
	}

	public void unListenCallFunc(string eventName, LuaFunction action, LuaTable self)
	{
		LuaListen.unListenCallFunc(eventName, action, self);
	}

	public bool getIsTrainTaskCompleted(uint trainTaskId)
	{
		if (IsTrainTaskCompletedDirectly(trainTaskId))
		{
			return true;
		}
		IReadOnlyList<int> equivalentTrainTaskGroup = GetEquivalentTrainTaskGroup(trainTaskId);
		if (equivalentTrainTaskGroup != null)
		{
			foreach (int item in equivalentTrainTaskGroup)
			{
				if (item > 0 && IsTrainTaskCompletedDirectly((uint)item))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsTrainTaskCompletedDirectly(uint trainTaskId)
	{
		if (data.trainTaskRecord.ContainsKey(trainTaskId))
		{
			return data.trainTaskRecord.get_Item(trainTaskId);
		}
		Dictionary<int, KiBoDuelStore.PetDuelRecordInfo> petDuelRecordInfo = StoreManager.GetStore<KiBoDuelStore>().petDuelRecordInfo;
		TDTrainTask value = TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetData((int)trainTaskId);
		if (value == null)
		{
			return false;
		}
		if (petDuelRecordInfo.ContainsKey(value.dungeonId))
		{
			return true;
		}
		return false;
	}

	private IReadOnlyList<int> GetEquivalentTrainTaskGroup(uint trainTaskId)
	{
		if (m_EquivalentTrainTaskGroups == null)
		{
			Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
			foreach (KeyValuePair<int, TDTrainTask> item in TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance())
			{
				TDTrainTask value = item.Value;
				if (!(value == null) && (value.sex == 1 || value.sex == 2) && value.leadgroup > 0)
				{
					if (!dictionary.TryGetValue(value.leadgroup, out var value2))
					{
						value2 = new List<int>();
						dictionary.Add(value.leadgroup, value2);
					}
					value2.Add(value.taskid);
				}
			}
			m_EquivalentTrainTaskGroups = new List<IReadOnlyList<int>>(dictionary.Values);
		}
		foreach (IReadOnlyList<int> equivalentTrainTaskGroup in m_EquivalentTrainTaskGroups)
		{
			foreach (int item2 in equivalentTrainTaskGroup)
			{
				if (item2 > 0 && item2 == (int)trainTaskId)
				{
					return equivalentTrainTaskGroup;
				}
			}
		}
		return null;
	}

	private void MarkTrainTaskCompleted(uint trainTaskId)
	{
		if (TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetData((int)trainTaskId) == null)
		{
			return;
		}
		data.trainTaskRecord.set_Item(trainTaskId, true);
		IReadOnlyList<int> equivalentTrainTaskGroup = GetEquivalentTrainTaskGroup(trainTaskId);
		if (equivalentTrainTaskGroup == null)
		{
			return;
		}
		foreach (int item in equivalentTrainTaskGroup)
		{
			if (item > 0 && TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetData(item) != null)
			{
				data.trainTaskRecord.set_Item((uint)item, true);
			}
		}
	}

	public string GetRoleTaskRedId(int taskId)
	{
		return $"EntrustTrain_{taskId}";
	}

	public TrainTaskType GetTaskType(TDTrainTask task)
	{
		Enum.TryParse<TrainTaskType>(task.groupType.ToString(), out var result);
		return result;
	}

	public TrainTaskType GetTaskType(TDTrainTaskGroup task)
	{
		Enum.TryParse<TrainTaskType>(task.groupId.ToString(), out var result);
		return result;
	}

	public bool HasUnlock(TDTrainTask task)
	{
		bool flag = WorldAdapter.CheckConditionIsComplete(task.unlockCondition, isGroup: false);
		if ((GetTaskType(task) == TrainTaskType.hero) & flag)
		{
			return HasUnlockInHero(task);
		}
		return flag;
	}

	public bool HasUnlockInHero(List<int> heroCids)
	{
		foreach (int heroCid in heroCids)
		{
			if (AzurWorld.heroMgr.GetHeroByConfigId(heroCid) == null)
			{
				return false;
			}
		}
		return true;
	}

	public bool HasUnlockInHero(TDTrainTask cfg)
	{
		if (cfg.unlockDefault == 1)
		{
			return true;
		}
		if (cfg.heroId > 0 && AzurWorld.heroMgr.GetHeroByConfigId(cfg.heroId) == null)
		{
			return false;
		}
		return true;
	}

	public bool IsOpenState(TDTrainTask cfg)
	{
		if (!HasUnlock(cfg))
		{
			return false;
		}
		if (getIsTrainTaskCompleted((uint)cfg.taskid))
		{
			return false;
		}
		return true;
	}

	public bool CanUseTask(TDTrainTask table)
	{
		if (table.sex > 0 && LuaShitManager.L_PlayerStore.DoFunc<int>("getSex") != table.sex)
		{
			return false;
		}
		return true;
	}

	public bool IsGroupSystemLocked(int groupType)
	{
		if (groupType == 3)
		{
			return !AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1010);
		}
		return false;
	}

	public bool HasAnyNewState()
	{
		foreach (KeyValuePair<int, TDTrainTaskGroup> item in TDBaseTable<TDTrainTaskGroupTable, TDTrainTaskGroup, int>.GetInstance())
		{
			int groupId = item.Value.groupId;
			if (!IsGroupSystemLocked(groupId) && HasAnyNewState(groupId))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyNewState(int groupType)
	{
		if (IsGroupSystemLocked(groupType))
		{
			return false;
		}
		foreach (KeyValuePair<int, TDTrainTask> item in TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance())
		{
			TDTrainTask value = item.Value;
			if (value.groupType == groupType && CanUseTask(value) && IsNewState(value))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsNewState(TDTrainTask cfg)
	{
		if (cfg == null || cfg.taskid == 0)
		{
			return false;
		}
		if (!HasUnlock(cfg) || getIsTrainTaskCompleted((uint)cfg.taskid))
		{
			return false;
		}
		if (!AzurWorld.RedDotMgr.HaveNew($"EntrustTrain_{cfg.taskid}"))
		{
			return true;
		}
		return false;
	}

	public int GetIntroductoryTrainingPassLevelByGroup(int groupId)
	{
		int num = 0;
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (KeyValuePair<int, TDTrainTask> item in TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance())
		{
			TDTrainTask value = item.Value;
			if (value.groupType != groupId)
			{
				continue;
			}
			uint taskid = (uint)value.taskid;
			if (hashSet.Contains(taskid) || !getIsTrainTaskCompleted(taskid))
			{
				continue;
			}
			num++;
			hashSet.Add(taskid);
			IReadOnlyList<int> equivalentTrainTaskGroup = GetEquivalentTrainTaskGroup(taskid);
			if (equivalentTrainTaskGroup == null)
			{
				continue;
			}
			foreach (int item2 in equivalentTrainTaskGroup)
			{
				if (item2 > 0)
				{
					hashSet.Add((uint)item2);
				}
			}
		}
		return num;
	}

	public void getFirstCanReceiveStarNum(int entrustType, int difficulty, out int starNum, out int rewardId)
	{
		starNum = 0;
		rewardId = -1;
		List<TDDungeonEntrustReward> infoByTypeAndGroup = TDDungeonEntrustRewardTable.GetInfoByTypeAndGroup(entrustType, difficulty);
		if (infoByTypeAndGroup == null || infoByTypeAndGroup.Count == 0)
		{
			return;
		}
		foreach (TDDungeonEntrustReward item in infoByTypeAndGroup)
		{
			if (!CheckEntrustRewardReceived(item.id))
			{
				starNum = item.starNum;
				rewardId = item.id;
				return;
			}
		}
		starNum = infoByTypeAndGroup.get_Item(infoByTypeAndGroup.Count - 1).starNum;
		rewardId = -1;
	}

	public List<int> getCanReceiveRewardIdList(int entrustType, int curStarNum, int difficulty = 0)
	{
		List<TDDungeonEntrustReward> infoByTypeAndGroup = TDDungeonEntrustRewardTable.GetInfoByTypeAndGroup(entrustType, difficulty);
		if (infoByTypeAndGroup == null || infoByTypeAndGroup.Count == 0)
		{
			return null;
		}
		List<int> list = null;
		foreach (TDDungeonEntrustReward item in infoByTypeAndGroup)
		{
			if (curStarNum >= item.starNum && !CheckEntrustRewardReceived(item.id))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.id);
			}
		}
		return list;
	}

	public int getEntrustStarNumByDifficulty(int entrustType, int difficulty)
	{
		int num = 0;
		switch (entrustType)
		{
		case 1:
		{
			foreach (KeyValuePair<int, EntrustInfoData> item in EntrustInfo)
			{
				if (TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(item.Key).rowOffset != 0)
				{
					num += item.Value.EntrustStar;
				}
			}
			return num;
		}
		case 5:
			foreach (KeyValuePair<int, EntrustKiboInfoData> item2 in EntrustKiboInfo)
			{
				num += item2.Value.EntrustStar;
			}
			break;
		}
		return num;
	}

	public int getEntrustLevelStar(int levelId)
	{
		if (!EntrustInfo.TryGetValue(levelId, out var value))
		{
			return 0;
		}
		return value.EntrustStar;
	}

	public int getEntrustLevelStarBit(int levelId)
	{
		if (!EntrustInfo.TryGetValue(levelId, out var value))
		{
			return 0;
		}
		return value.Star;
	}

	public int getEntrustKiboLevelStar(int levelId)
	{
		if (!EntrustKiboInfo.TryGetValue(levelId, out var value))
		{
			return 0;
		}
		return value.EntrustStar;
	}

	public int GetEntrustKiboLevelStarBit(int levelId)
	{
		if (!EntrustKiboInfo.TryGetValue(levelId, out var value))
		{
			return 0;
		}
		return value.Star;
	}

	public long getEntrustKiboSucTime(int levelId)
	{
		if (!EntrustKiboInfo.TryGetValue(levelId, out var value))
		{
			return 0L;
		}
		return value.SuccessTime;
	}

	public bool checkEntrustKiboBattleSuc(List<int> levelIdLevel)
	{
		if (levelIdLevel == null)
		{
			return true;
		}
		if (levelIdLevel.Count == 0)
		{
			return true;
		}
		if (levelIdLevel.Count > 1)
		{
			MJLog.LogError("kibo battle levelIdLevel length > 1");
		}
		int key = levelIdLevel.get_Item(0);
		if (!EntrustKiboInfo.TryGetValue(key, out var value))
		{
			return false;
		}
		return value.SuccessTime > 0;
	}

	public bool isEntrustKiboBattleLevel(int levelId)
	{
		foreach (KeyValuePair<int, TDKiboDuelGroup> item in TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance())
		{
			if (item.Key == levelId)
			{
				return true;
			}
		}
		return false;
	}

	public bool isActivityEntrustLevel(int levelId)
	{
		foreach (KeyValuePair<int, TDGameEventsKiboDuel> item in TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance())
		{
			if (item.Value.kiboDuelId == levelId)
			{
				return true;
			}
		}
		return false;
	}

	public List<int> getEntrustBuffByLevelId(int levelId)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDGameEventsKiboDuel> item in TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance())
		{
			if (item.Value.kiboDuelId == levelId)
			{
				if (item.Value.buff != null)
				{
					list.AddRange(item.Value.buff);
				}
				break;
			}
		}
		return list;
	}

	public int getActivityIdByDuelID(int levelId)
	{
		foreach (KeyValuePair<int, TDGameEventsKiboDuel> item in TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance())
		{
			if (item.Value.kiboDuelId == levelId)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public bool CheckEntrustLevelSuc(int levelId)
	{
		return getEntrustLevelStar(levelId) > 0;
	}

	public bool CheckEntrustRewardReceived(int rewardId)
	{
		if (!EntrustReward.TryGetValue(rewardId, out var value))
		{
			return false;
		}
		return value.RewardTime > 0;
	}

	public bool checkEntrustLevelShow(int levelId)
	{
		TDDungeonEntrust tDDungeonEntrust = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(levelId);
		if (tDDungeonEntrust.rowOffset == 0)
		{
			return false;
		}
		return AzurWorld.ConditionMgr.CheckCond(tDDungeonEntrust.taskShow);
	}

	public bool checkEntrustLevelUnlock(int levelId, out string lockDesc)
	{
		lockDesc = string.Empty;
		TDDungeonEntrust tDDungeonEntrust = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(levelId);
		if (tDDungeonEntrust.rowOffset == 0)
		{
			return false;
		}
		int lockIndex = -1;
		if (!AzurWorld.ConditionMgr.CheckCondAndIndex(tDDungeonEntrust.taskUnlock, out lockIndex))
		{
			LuaTable luaTable = LuaShitManager.ConditionManager.DoFunc<object, LuaTable>("getDescs", tDDungeonEntrust.taskUnlock);
			if (luaTable != null)
			{
				lockDesc = luaTable.SafeGet<int, string>(lockIndex + 1);
			}
			return false;
		}
		return true;
	}

	public void getMultiCoopLevelStar(int levelId, out int rank, out int score)
	{
		if (!MultiCoopInfo.TryGetValue(levelId, out var value))
		{
			rank = 0;
			score = 0;
		}
		else
		{
			rank = value.EntrustRank;
			score = value.EntrustScore;
		}
	}

	public bool CheckMultiCoopLevelSuc(int levelId)
	{
		getMultiCoopLevelStar(levelId, out var rank, out var _);
		return rank > 0;
	}

	public (bool isComplete, string lockDesc) CheckMultiCoopLevelUnlock(int levelId)
	{
		TDDungeonCrisiscrusade tDDungeonCrisiscrusade = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(levelId);
		if (tDDungeonCrisiscrusade.rowOffset == 0)
		{
			return (isComplete: false, lockDesc: string.Empty);
		}
		if (!WorldAdapter.CheckConditionIsComplete(tDDungeonCrisiscrusade.taskUnlock, isGroup: true))
		{
			string conditionTipDesc = WorldAdapter.GetConditionTipDesc(tDDungeonCrisiscrusade.taskUnlock, isGroup: true);
			return (isComplete: false, lockDesc: conditionTipDesc ?? string.Empty);
		}
		return (isComplete: true, lockDesc: string.Empty);
	}

	public override void Initialize()
	{
		data = new Info();
		InitEvents();
	}

	public override void Clear()
	{
		data = new Info();
		m_EquivalentTrainTaskGroups = null;
		EntrustInfo.Clear();
		EntrustReward.Clear();
		EntrustKiboInfo.Clear();
		MultiCoopInfo.Clear();
		MultiCoopReward.Clear();
		TrainTaskRecord.Clear();
	}

	public static EntrustTaskNewStore GetStore()
	{
		return StoreManager.GetStore<EntrustTaskNewStore>();
	}

	public void rsp_syncTrainTaskCompletedData(int errorCode, CSRepeatedUint32 rsp)
	{
		if (rsp.u32s != null)
		{
			uint[] u32s = rsp.u32s;
			foreach (uint trainTaskId in u32s)
			{
				MarkTrainTaskCompleted(trainTaskId);
			}
			OnIntroductoryTrainingRefresh?.Invoke(null);
		}
	}

	public void setCurChallengeEntrustId(int id)
	{
		_curChallengeEntrustId = id;
	}

	public int getCurChallengeEntrustId()
	{
		return _curChallengeEntrustId;
	}

	public void setIsRuneJump(bool bJump)
	{
		_runeInfoRecord.bRuneJump = bJump;
	}

	public bool GetIsRuneJump()
	{
		return _runeInfoRecord.bRuneJump;
	}

	public void setIsRuneRestore(bool value)
	{
		_bRuneRestore = value;
	}

	public bool getIsRuneRestore()
	{
		return _bRuneRestore;
	}

	public int GetRuneJumpEntrustId()
	{
		return _runeInfoRecord.entrustId;
	}

	public void setCurLackRuneInfo(RuneInfoRecord info)
	{
		_runeInfoRecord.runeId = info.runeId;
		_runeInfoRecord.needTargetNum = info.needTargetNum;
		_runeInfoRecord.heroGuid = info.heroGuid;
		_runeInfoRecord.canEquip = info.canEquip;
		_runeInfoRecord.currentRank = info.currentRank;
		_runeInfoRecord.isEquiped = info.isEquiped;
		_runeInfoRecord.slotId = info.slotId;
		_runeInfoRecord.itemId = info.itemId;
		_runeInfoRecord.entrustId = info.entrustId;
		_runeInfoRecord.curWorldId = AzurWorld.Instance.CurWorldId;
	}

	public int getCurLackRuneId()
	{
		return _runeInfoRecord.runeId;
	}

	public int getRestoreCurWorldId()
	{
		return _runeInfoRecord.curWorldId;
	}

	public int getCurLackRuneItemId()
	{
		return _runeInfoRecord.itemId;
	}

	public int GetCurLackRuneNum()
	{
		return _runeInfoRecord.needTargetNum;
	}

	public void setRuneComponentState(int state)
	{
		_runeInfoRecord.state = state;
	}

	public void clearRuneRecord()
	{
		_runeInfoRecord = new RuneInfoRecord();
		_bRuneRestore = false;
	}

	public void openRuneRelatedPage()
	{
		if (_runeInfoRecord.curWorldId == 0 || AzurWorld.Instance.CurWorldId == 0 || AzurWorld.DungeonMgr.CheckIsDungeonScene() || !getIsRuneRestore())
		{
			return;
		}
		if (_runeInfoRecord.state == 2 || _runeInfoRecord.state == 3)
		{
			if (_runeInfoRecord.heroGuid != 0L)
			{
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				luaTable.Set("heroId", _runeInfoRecord.heroGuid);
				int t = LuaShitManager.SystemConst.Get<LuaTable>("enum").Get<int>("science");
				LuaShitManager.SystemBreakManager.DoAction<int, LuaTable, Action<bool>>("jumpToPageHero", t, luaTable, (bool b) =>
				{
					openPageHeroTalentInfo(null);
					clearRuneRecord();
				}, LuaCallMode.Direct);
			}
		}
		else
		{
			clearRuneRecord();
		}
	}

	public void openPageHeroTalentInfo(Action openCallBack)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("canEquip", _runeInfoRecord.canEquip);
		luaTable.Set("currentRank", _runeInfoRecord.currentRank);
		luaTable.Set("heroGuid", _runeInfoRecord.heroGuid);
		luaTable.Set("isEquiped", _runeInfoRecord.isEquiped);
		luaTable.Set("runeId", _runeInfoRecord.runeId);
		luaTable.Set("slotId", _runeInfoRecord.slotId);
		LuaShitManager.GetTable("L_UI").DoAction<string, LuaTable, Action<bool>>("open", "pageHeroTalentInfo", luaTable, (bool _) =>
		{
			openCallBack?.Invoke();
		});
	}

	public void openPageRuneCompose(Action openCallBack)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("canEquip", _runeInfoRecord.canEquip);
		luaTable.Set("currentRank", _runeInfoRecord.currentRank);
		luaTable.Set("heroGuid", _runeInfoRecord.heroGuid);
		luaTable.Set("isEquiped", _runeInfoRecord.isEquiped);
		luaTable.Set("runeId", _runeInfoRecord.runeId);
		luaTable.Set("slotId", _runeInfoRecord.slotId);
		luaTable.Set("itemId", _runeInfoRecord.itemId);
		LuaShitManager.GetTable("L_UI").DoAction<string, LuaTable, Action<bool>>("open", "pageRuneCompose", luaTable, (bool _) =>
		{
			openCallBack?.Invoke();
		});
	}

	public void ShowScene(bool isShow)
	{
		if (isShow)
		{
			HideSettlementBattleEntities();
		}
		else
		{
			RestoreSettlementBattleEntities();
		}
		UISceneManager.SetSceneVisible();
		if (isShow)
		{
			playVoice(_voiceId, _voiceName);
		}
		else
		{
			StopVoice();
		}
	}

	private void HideSettlementBattleEntities()
	{
		HashSet<int> hiddenIds = new HashSet<int>();
		PlayerDataCenter playerDataCenter = AzurWorld.playerMgr?.playerDataCenter;
		if (playerDataCenter != null)
		{
			foreach (AzurPlayerData value in playerDataCenter.allPlayerDatas.Values)
			{
				PlayerEntity playerEntity = value?.playerEntity?.GetEntity<PlayerEntity>();
				if (playerEntity?.data == null)
				{
					continue;
				}
				TryHideSettlementEntity(playerEntity.data.controllingEntity, hiddenIds);
				TryHideSettlementEntity(playerEntity.data.mountEntity, hiddenIds);
				foreach (EntityHandle childEntity in playerEntity.data.childEntities)
				{
					TryHideSettlementEntity(childEntity, hiddenIds);
				}
			}
		}
		List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
		if (allAliveEntity == null)
		{
			return;
		}
		foreach (EntityHandle item in allAliveEntity)
		{
			AliveEntity aliveEntity = item?.GetEntity<AliveEntity>();
			if (aliveEntity?.data != null && IsSettlementBattleEntity(aliveEntity))
			{
				TryHideSettlementEntity(item, hiddenIds);
			}
		}
	}

	private static bool IsSettlementBattleEntity(AliveEntity aliveEntity)
	{
		if (aliveEntity.data.entityType == EEntityType.Pet)
		{
			return true;
		}
		if (!(aliveEntity is WorldEntity { worldData: not null } worldEntity))
		{
			return false;
		}
		EWorldObjectType worldType = worldEntity.worldData.worldType;
		if (worldType == EWorldObjectType.Chest || (uint)(worldType - 32) <= 3u)
		{
			return true;
		}
		return false;
	}

	private void TryHideSettlementEntity(EntityHandle entityHandle, HashSet<int> hiddenIds)
	{
		if (entityHandle == null || !entityHandle.IsValid() || entityHandle.entity is PlayerEntity)
		{
			return;
		}
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity?.data != null)
		{
			int entityId = entity.data.entityId;
			if (hiddenIds.Add(entityId) && AzurWorld.visbleMgr.IsEntityVisible(entityHandle))
			{
				AzurWorld.visbleMgr.SetEntityVisibleForFormationRender(show: false, entityId);
				_settlementHiddenEntityIds.Add(entityId);
			}
		}
	}

	private void RestoreSettlementBattleEntities()
	{
		if (_settlementHiddenEntityIds.Count == 0)
		{
			return;
		}
		foreach (int settlementHiddenEntityId in _settlementHiddenEntityIds)
		{
			EntityHandle entity = EntityManager.GetEntity(settlementHiddenEntityId);
			if (entity != null && entity.IsValid())
			{
				AzurWorld.visbleMgr.SetEntityVisibleForFormationRender(show: true, settlementHiddenEntityId);
			}
		}
		_settlementHiddenEntityIds.Clear();
	}

	public void ShowMultiSettlement(Action onPlaying)
	{
		_voiceId = MultiSettlement.MainHeroId;
		_voiceName = null;
		changeCamera();
		ShowScene(isShow: true);
		MultiSettlement.Play(onPlaying);
	}

	public int GetShowHeroConfigId()
	{
		return _voiceId;
	}

	public void CloseScene()
	{
		RestoreSettlementBattleEntities();
		_voiceId = 0;
		_voiceName = string.Empty;
		MultiSettlement.Hide();
		restoreWorldView();
		recoverCamera();
		StopVoice();
	}

	private void changeCamera()
	{
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if (mainCameraBrain != null)
		{
			_lastCameraBlendStyle = (int)mainCameraBrain.m_DefaultBlend.m_Style;
		}
		CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
	}

	private void recoverCamera()
	{
		if (_lastCameraBlendStyle >= 0)
		{
			CameraManager.SetBrainBlendStyle((CinemachineBlendDefinition.Style)_lastCameraBlendStyle);
			_lastCameraBlendStyle = -1;
		}
	}

	private void restoreWorldView()
	{
		if (AzurWorld.visbleMgr != null)
		{
			UISceneManager.SetSceneActive(isActive: true);
		}
		if (AzurWorld.HomeMgr != null)
		{
			LuaShitManager.L_HomeManager.DoAction("setHomeRootActive", t1: true);
		}
		if (AzurWorld.HUDMgr != null)
		{
			AzurWorld.HUDMgr.SetAllVisible(visible: true);
		}
	}

	private void playVoice(int configId, string moduleType)
	{
		if (configId != 0)
		{
			if (string.IsNullOrEmpty(moduleType))
			{
				moduleType = "Property";
			}
			LuaShitManager.L_HeroVoiceManager.DoAction("playHeroVoiceByConfigId", configId, moduleType);
		}
	}

	private void StopVoice()
	{
		LuaShitManager.L_HeroVoiceManager.DoAction("stopHeroVoice");
	}
}
