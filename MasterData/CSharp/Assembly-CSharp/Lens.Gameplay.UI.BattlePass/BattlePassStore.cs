using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.BattlePass;

public class BattlePassStore : BaseStore
{
	private bool bInited;

	private int curBattlePassId;

	private uint curLevel;

	private uint curExp;

	private uint curWeekExp;

	public uint buyPremiumState;

	private ulong curWeekTaskEndTime;

	private ulong curPassEndTime;

	private bool bIsRefund;

	private bool bCfgInited;

	private int maxLevel = 1;

	private int maxExpForWeek = 10000;

	private int cacheSoulEssenceLevel;

	private int buyTimeLimitBeforeClose;

	private List<int> buyCostForLevel = new List<int>();

	private List<uint> rewardIdList = new List<uint>();

	private List<uint> specialDisplayRewardIdList = new List<uint>();

	private List<int> specialDisplayRewardLevelList = new List<int>();

	private Dictionary<int, uint> m_levelToRewardId = new Dictionary<int, uint>();

	private HashSet<uint> normalGainedRewardIdSet = new HashSet<uint>();

	private HashSet<uint> premiumGainedRewardIdSet = new HashSet<uint>();

	private List<int> taskInfoList = new List<int>();

	private Dictionary<int, BattlePassTaskInfo> m_taskInfoDict = new Dictionary<int, BattlePassTaskInfo>();

	private Dictionary<int, List<int>> m_typeToTaskIds = new Dictionary<int, List<int>>();

	private static bool bSoulEssenceIdSetItemInited;

	private static bool bSoulEssenceId2ResIdInited;

	private static HashSet<int> m_soulEssenceItemIdSet;

	private static Dictionary<int, int> m_soulEssenceId2ResId;

	private bool redDotInited;

	private Dictionary<int, string> rewardNormalRedDotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> rewardPremiumRedDotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> specialRewardNormalRedDotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> specialRewardPremiumRedDotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> taskTypeRedDotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> taskRedDotNameCache = new Dictionary<int, string>();

	private Dictionary<string, int> RDName2LevelNormal = new Dictionary<string, int>();

	private Dictionary<string, int> RDName2LevelPremium = new Dictionary<string, int>();

	private Dictionary<string, int> RDName2SpecialNormalLevel = new Dictionary<string, int>();

	private Dictionary<string, int> RDName2SpecialPremiumLevel = new Dictionary<string, int>();

	private Dictionary<string, int> RDName2TaskTypeId = new Dictionary<string, int>();

	private Dictionary<string, int> RDName2TaskId = new Dictionary<string, int>();

	private string rewardRootRedDotName;

	private string rewardRootSubRedDotName;

	private string taskRootRedDotName;

	private string taskRootSubRedDotName;

	private string previewRootRedDotName;

	public void ReqGetNormalReward(int level)
	{
		CSBattlePassGetLevelReward cSBattlePassGetLevelReward = new CSBattlePassGetLevelReward();
		cSBattlePassGetLevelReward.level = (uint)level;
		cSBattlePassGetLevelReward.isPaid = false;
		NetManager.SendMessage(CSProtoIDType.CSProtoBattlePassGetLevelReward, cSBattlePassGetLevelReward, null, isMask: false);
	}

	public void ReqGetPremiumReward(int level)
	{
		CSBattlePassGetLevelReward cSBattlePassGetLevelReward = new CSBattlePassGetLevelReward();
		cSBattlePassGetLevelReward.level = (uint)level;
		cSBattlePassGetLevelReward.isPaid = true;
		NetManager.SendMessage(CSProtoIDType.CSProtoBattlePassGetLevelReward, cSBattlePassGetLevelReward, null, isMask: false);
	}

	public void ReqGetAllLevelReward()
	{
		if (UIManager.GetPage("pageBattlePassMain") is PageBattlePassMain pageBattlePassMain)
		{
			pageBattlePassMain.OnGetAllRewards();
		}
		ProtoNullRsp data = new ProtoNullRsp();
		NetManager.SendMessage(CSProtoIDType.CSProtoBattlePassGetAllLevelReward, data, null, isMask: false);
	}

	public void ReqGetSingleTask(int taskId)
	{
		CSBattlePassGetTaskReward cSBattlePassGetTaskReward = new CSBattlePassGetTaskReward();
		cSBattlePassGetTaskReward.taskId = (uint)taskId;
		NetManager.SendMessage(CSProtoIDType.CSProtoBattlePassGetTaskReward, cSBattlePassGetTaskReward, null, isMask: false);
	}

	public void ReqGetAllTask()
	{
		ProtoNullRsp data = new ProtoNullRsp();
		NetManager.SendMessage(CSProtoIDType.CSProtoBattlePassGetAllTaskReward, data, null, isMask: false);
	}

	public void ReqBuyLevel(int buyNum)
	{
		CSUint32 cSUint = new CSUint32();
		cSUint.u32 = (uint)buyNum;
		NetManager.SendMessage(CSProtoIDType.CSProtoBattlePassBuyLevel, cSUint, null, isMask: false);
	}

	public void SyncFullBattlePassInfos(SCBattlePassSync rsp)
	{
		HandleFullSync(rsp);
		EventAdapter<EBattlePassStoreEvent>.instance.Dispatch(EBattlePassStoreEvent.FullInfoSync);
	}

	public void SyncExpAndPayInfo(SCBattlePassLevelExpPaySync rsp)
	{
		UpdateExpAndLevelInfo(rsp);
		UpdatePayState(rsp.payState, checkShowTips: true);
	}

	public void SyncBatchTaskInfo(SCBattlePassBatchTaskSync rsp)
	{
		if (rsp.oneTasks != null)
		{
			foreach (BattlePassTaskInfo oneTask in rsp.oneTasks)
			{
				UpdateSingleTaskInfo(oneTask);
			}
			UpdateTasksRedDot();
			EventAdapter<EBattlePassStoreEvent>.instance.Dispatch(EBattlePassStoreEvent.TaskInfoUpdate);
		}
		if (rsp.info != null)
		{
			UpdateExpAndLevelInfo(rsp.info);
			UpdatePayState(rsp.info.payState);
		}
	}

	public void SyncLevelRewardInfo(SCBattlePassLevelRewardSync rsp)
	{
		int soulEssenceLevel = GetSoulEssenceLevel();
		bool num = soulEssenceLevel != 0 && HasGainRewardByLevel(soulEssenceLevel, isPremium: true);
		UpdateRewardsState(rsp.recvedFreeRewards, rsp.recvedPayRewards);
		if (!num && HasGainRewardByLevel(soulEssenceLevel, isPremium: true))
		{
			EventAdapter<EBattlePassStoreEvent>.instance.Dispatch(EBattlePassStoreEvent.SoulEssenceRewardGained);
		}
	}

	public void OnGetLevelReward(Rewards rewards)
	{
		TimerMgr.instance.Once((float delta) =>
		{
			CommonShowRewards(rewards);
		}, 0.3f);
	}

	public void OnGetAllLevelReward(Rewards rewards)
	{
		if (rewards != null)
		{
			CommonShowRewards(rewards);
		}
	}

	public void OnGetTaskReward(Rewards rewards)
	{
	}

	public void OnGetAllTaskReward(Rewards rewards)
	{
	}

	public void OnSyncBuyPremiumRewards(uint levelChange, Rewards rewards)
	{
		GameUtil.LogClientADEvent("purchase_bp");
		PageBattlePassMain pageBattlePassMain = UIManager.GetPage("pageBattlePassMain") as PageBattlePassMain;
		if (levelChange != 0 && pageBattlePassMain != null)
		{
			UIManager.Close("pageBattlePassBuyPremium");
			pageBattlePassMain.SetDelayShowBuyPremiumProRewardsInfo();
		}
	}

	public void CommonShowRewards(Rewards rewards)
	{
		if (rewards != null && rewards.rewards.Count > 0)
		{
			List<WorldRewardData> list = new List<WorldRewardData>();
			DataUtil.ParseRewardConfig(rewards.rewards, needSort: true);
			WorldHelper.GetRewardData(rewards, list);
			if (list.Count != 0)
			{
				WorldAdapter.showRewards(list, isFly: false, null, rewards.src);
			}
		}
	}

	public static bool CheckShowBattlePass()
	{
		bool onlySystemUnlock = StoreManager.GetStore<SystemUnlockStore>().GetOnlySystemUnlock(65);
		BattlePassStore store = StoreManager.GetStore<BattlePassStore>();
		if (onlySystemUnlock && store.bInited)
		{
			return store.GetCurBattlePassId() != 0;
		}
		return false;
	}

	public int GetCurBattlePassId()
	{
		return curBattlePassId;
	}

	public bool HasBuyPremium()
	{
		if (buyPremiumState != 1)
		{
			return buyPremiumState == 2;
		}
		return true;
	}

	public bool HasBuyPremiumPro()
	{
		return buyPremiumState == 2;
	}

	public bool GetIsRefund()
	{
		return bIsRefund;
	}

	public uint GetCurLevel()
	{
		return curLevel;
	}

	public int GetMaxLevel()
	{
		return maxLevel;
	}

	public int GetMaxBuyLevel()
	{
		return maxLevel - (int)curLevel;
	}

	public bool IsMaxLevel()
	{
		return curLevel == maxLevel;
	}

	public bool IsMaxWeekExp()
	{
		return curWeekExp == maxExpForWeek;
	}

	public uint GetCurExp()
	{
		return curExp;
	}

	public uint GetCurWeekExp()
	{
		return curWeekExp;
	}

	public int GetBuyLevelCostCurrencyId()
	{
		CheckCfgInit();
		return buyCostForLevel.get_Item(1);
	}

	public int GetBuyLevelCostNum()
	{
		CheckCfgInit();
		return buyCostForLevel.get_Item(2);
	}

	public int GetExpForLevel()
	{
		int num = 0;
		if (curBattlePassId != 0)
		{
			if (TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(curBattlePassId).shorttermTip == 1)
			{
				return TDMallGameTable.GetData("BATTLE_PASS_LEVEL_UP_SHORTTERM_EXP").intVal;
			}
			return TDMallGameTable.GetData("BATTLE_PASS_LEVEL_UP_EXP").intVal;
		}
		return TDMallGameTable.GetData("BATTLE_PASS_LEVEL_UP_EXP").intVal;
	}

	public int GetMaxExpForWeek()
	{
		CheckCfgInit();
		return maxExpForWeek;
	}

	public int GetBuyTimeLimitBeforeClose()
	{
		CheckCfgInit();
		return buyTimeLimitBeforeClose;
	}

	private void CheckCfgInit()
	{
		if (!bCfgInited)
		{
			maxExpForWeek = TDMallGameTable.GetData("BATTLE_PASS_WEEKLY_LIMIT").intVal;
			int intVal = TDMallGameTable.GetData("BATTLE_PASS_CLOSE_TIME").intVal;
			buyTimeLimitBeforeClose = intVal * 60;
			IReadOnlyList<int> listVal = TDMallGameTable.GetData("BATTLE_PASS_BUY_LEVEL").listVal;
			buyCostForLevel.Clear();
			for (int i = 0; i < listVal.Count; i++)
			{
				int item = listVal.get_Item(i);
				buyCostForLevel.Add(item);
			}
			bCfgInited = true;
		}
	}

	public List<uint> GetRewardIds()
	{
		return rewardIdList;
	}

	public List<uint> GetSpecialDisplayRewardIds()
	{
		return specialDisplayRewardIdList;
	}

	public List<int> GetSpecialDisplayRewardLevels()
	{
		return specialDisplayRewardLevelList;
	}

	public uint GetRewardIdByLevel(int level)
	{
		return m_levelToRewardId.get_Item(level);
	}

	public bool HasGainReward(uint id, bool isPremium)
	{
		uint level = (uint)TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetData((int)id).level;
		if (isPremium)
		{
			return premiumGainedRewardIdSet.Contains(level);
		}
		return normalGainedRewardIdSet.Contains(level);
	}

	public bool HasGainRewardByLevel(int level, bool isPremium)
	{
		if (isPremium)
		{
			return premiumGainedRewardIdSet.Contains((uint)level);
		}
		return normalGainedRewardIdSet.Contains((uint)level);
	}

	public bool CheckIsAbleToGain(uint rewardId, bool isPremium)
	{
		if (isPremium && !HasBuyPremium())
		{
			return false;
		}
		if (HasGainReward(rewardId, isPremium))
		{
			return false;
		}
		TDBattlePassReward data = TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetData((int)rewardId);
		return curLevel >= data.level;
	}

	public bool CheckIsAbleToGainByLevel(int level, bool isPremium)
	{
		if (isPremium && !HasBuyPremium())
		{
			return false;
		}
		if (HasGainRewardByLevel(level, isPremium))
		{
			return false;
		}
		return curLevel >= level;
	}

	public bool HasAnyRewardGainable(bool includeSoulEssence = true)
	{
		bool result = false;
		for (int i = 1; i <= GetCurLevel(); i++)
		{
			if (!HasGainRewardByLevel(i, isPremium: false))
			{
				result = true;
				break;
			}
			if (HasBuyPremium() && (includeSoulEssence || i != GetSoulEssenceLevel()) && !HasGainRewardByLevel(i, isPremium: true))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public int SortReward(List<int> rewardA, List<int> rewardB)
	{
		int num = rewardA.get_Item(0);
		int num2 = rewardB.get_Item(0);
		int itemId = rewardA.get_Item(1);
		int num3 = rewardB.get_Item(1);
		int rewardQuality = GetRewardQuality(num, itemId);
		int rewardQuality2 = GetRewardQuality(num2, num3);
		if (rewardQuality != rewardQuality2)
		{
			return rewardQuality2.CompareTo(rewardQuality);
		}
		if (num != num2)
		{
			return num.CompareTo(num2);
		}
		return itemId.CompareTo(num3);
	}

	public int GetRewardQuality(int type, int itemId)
	{
		return AzurWorld.ItemMgr.getItemConfig(type, itemId).quality;
	}

	public string GetRewardIcon(int type, int itemId)
	{
		return AzurWorld.ItemMgr.getItemConfig(type, itemId).icon;
	}

	public List<int> GetTaskTypes()
	{
		return new List<int> { 1, 2, 3 };
	}

	public List<int> GetTaskIdsByType(int taskType)
	{
		if (m_typeToTaskIds.TryGetValue(taskType, out var value))
		{
			return value;
		}
		return new List<int>();
	}

	public BattlePassTaskInfo GetTaskInfo(int taskId)
	{
		if (m_taskInfoDict.TryGetValue(taskId, out var value))
		{
			return value;
		}
		return null;
	}

	public bool IsAnyTaskRewardable()
	{
		foreach (KeyValuePair<int, BattlePassTaskInfo> item in m_taskInfoDict)
		{
			if (item.Value.state == BattlePassTaskInfo.TaskState.Finish)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAnyTaskWeeklyExpLimit()
	{
		if (IsMaxWeekExp())
		{
			List<int> taskIdsByType = GetTaskIdsByType(1);
			for (int i = 0; i < taskIdsByType.Count; i++)
			{
				if (IsTaskRewardable(taskIdsByType.get_Item(i)))
				{
					return true;
				}
			}
			taskIdsByType = GetTaskIdsByType(2);
			for (int j = 0; j < taskIdsByType.Count; j++)
			{
				if (IsTaskRewardable(taskIdsByType.get_Item(j)))
				{
					return true;
				}
			}
		}
		return false;
	}

	public TDBattlePassTask GetTaskCfg(int taskId)
	{
		return TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetData(taskId);
	}

	public BattlePassTaskInfo.TaskState GetTaskState(int taskId)
	{
		return GetTaskInfo(taskId)?.state ?? BattlePassTaskInfo.TaskState.Invalid;
	}

	public bool IsTaskRewardable(int taskId)
	{
		BattlePassTaskInfo taskInfo = GetTaskInfo(taskId);
		if (taskInfo == null)
		{
			return false;
		}
		return taskInfo.state == BattlePassTaskInfo.TaskState.Finish;
	}

	public bool IsTaskInProgress(int taskId)
	{
		BattlePassTaskInfo taskInfo = GetTaskInfo(taskId);
		if (taskInfo == null)
		{
			return false;
		}
		return taskInfo.state == BattlePassTaskInfo.TaskState.Begin;
	}

	public float GetTaskProgress(int taskId)
	{
		BattlePassTaskInfo taskInfo = GetTaskInfo(taskId);
		if (taskInfo == null)
		{
			return 0f;
		}
		TDBattlePassTask taskCfg = GetTaskCfg(taskId);
		if (taskCfg.param <= 0)
		{
			return 0f;
		}
		return (float)taskInfo.currCount / (float)taskCfg.param;
	}

	public string GetTaskProgressStr(int taskId)
	{
		BattlePassTaskInfo taskInfo = GetTaskInfo(taskId);
		if (taskInfo == null)
		{
			return "(0/0)";
		}
		TDBattlePassTask taskCfg = GetTaskCfg(taskId);
		return $"({taskInfo.currCount}/{taskCfg.param})";
	}

	public bool IsWeeklyLimitTask(int taskId)
	{
		TDBattlePassTask taskCfg = GetTaskCfg(taskId);
		if (taskCfg.type != 1)
		{
			return taskCfg.type == 2;
		}
		return true;
	}

	public bool IsWeeklyLimitTaskType(int taskType)
	{
		if (taskType != 1)
		{
			return taskType == 2;
		}
		return true;
	}

	public double GetWeeklyTaskEndTimeStamp()
	{
		return curWeekTaskEndTime;
	}

	public double GetCurBattlePassTaskEndTimeStamp()
	{
		return curPassEndTime;
	}

	public int GetSoulEssenceLevel()
	{
		return cacheSoulEssenceLevel;
	}

	public bool CheckAbleToGetSoulEssence()
	{
		if (!HasBuyPremium())
		{
			return false;
		}
		int soulEssenceLevel = GetSoulEssenceLevel();
		if (HasGainRewardByLevel(soulEssenceLevel, isPremium: true))
		{
			return false;
		}
		return GetCurLevel() >= soulEssenceLevel;
	}

	public int GetSoulEssenceItemId()
	{
		int soulEssenceLevel = GetSoulEssenceLevel();
		if (soulEssenceLevel == 0)
		{
			return 0;
		}
		string advancedReward = TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetData((int)GetRewardIdByLevel(soulEssenceLevel)).advancedReward;
		List<List<int>> retList = new List<List<int>>();
		advancedReward.ToListList(ref retList);
		List<int> list = retList.get_Item(0);
		int num = list.get_Item(0);
		int result = list.get_Item(1);
		if (num != 3)
		{
			MJLog.LogError("灵子奖励配置的不是CommonItem！请检查配置", ELogModule.BattlePass);
		}
		return result;
	}

	public List<int> GetSoulEssenceIdList()
	{
		return GetSoulEssenceIdListByItemId(GetSoulEssenceItemId());
	}

	public bool IsBuyPremiumTimeBeforeLimit()
	{
		return TimeUtility.NowServer < GetBuyPremiumTimeLimit();
	}

	public double GetBuyPremiumTimeLimit()
	{
		return GetCurBattlePassTaskEndTimeStamp() - (double)GetBuyTimeLimitBeforeClose();
	}

	public bool CheckAndShowPurchaseLimit()
	{
		if (GetCurBattlePassId() == 0)
		{
			WorldAdapter.ShowFlyMsg("tips_battlepass_close", isWordsKey: true);
			return true;
		}
		if (!IsBuyPremiumTimeBeforeLimit())
		{
			WorldAdapter.ShowFlyMsg("tips_battlepass_purchasetime_01", isWordsKey: true);
			return true;
		}
		if (GetIsRefund())
		{
			WorldAdapter.ShowFlyMsg("prompt_battlepass_refund_againbuy_notice", isWordsKey: true);
			return true;
		}
		if (HasBuyPremium())
		{
			TDBattlePass data = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(GetCurBattlePassId());
			string arg = ((buyPremiumState == 1) ? data.advancedName.value : data.luxuryName.value);
			WorldAdapter.ShowFlyMsg(string.Format(TDWordsTable.GetValue("notice_battle_pass_item_uselimit"), arg));
			return true;
		}
		return false;
	}

	public string FormatTimeStr(int remainTime)
	{
		if (remainTime < 0)
		{
			remainTime = 0;
		}
		string text = "";
		int num = 86400;
		int num2 = 3600;
		if (remainTime > num)
		{
			int arg = remainTime / num;
			int arg2 = remainTime % num / num2;
			return TDWordsTable.Get("ui_battlepass_time_01", arg, arg2);
		}
		if (remainTime >= 60)
		{
			int arg3 = remainTime / num2;
			int arg4 = remainTime % num2 / 60;
			return TDWordsTable.Get("ui_battlepass_time_02", arg3, arg4);
		}
		return TDWordsTable.Get("ui_battlepass_time_03", 0, remainTime);
	}

	public static string ParseFirstStringValue(string[] info)
	{
		if (info != null && info.Length != 0)
		{
			return info[0];
		}
		return null;
	}

	public bool CheckPlayFirstInAnim()
	{
		return !GameUtil.GetLocalBoolValue($"BattlePassFirstShow_{curBattlePassId}");
	}

	public void SetPlayFirstInAnim()
	{
		GameUtil.SetLocalBoolValue($"BattlePassFirstShow_{curBattlePassId}", flag: true);
	}

	public bool CheckShowShorttermTip()
	{
		if (curBattlePassId == 0)
		{
			return false;
		}
		if (TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(curBattlePassId).shorttermTip != 1)
		{
			return false;
		}
		return !GameUtil.GetLocalBoolValue($"BattlePassShorttermTip_{curBattlePassId}");
	}

	public void SetShorttermTipShown()
	{
		GameUtil.SetLocalBoolValue($"BattlePassShorttermTip_{curBattlePassId}", flag: true);
	}

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		ClearCacheInfos();
		ClearCurRedDots();
		ClearGlobalCacheInfo();
	}

	private void HandleFullSync(SCBattlePassSync rsp)
	{
		if (rsp.info != null)
		{
			int battlepassId = (int)rsp.info.battlepassId;
			bool flag = curBattlePassId == battlepassId;
			if (battlepassId == 0)
			{
				ClearCacheInfos();
				ClearCurRedDots(markDirty: true);
				EventAdapter<EBattlePassStoreEvent>.instance.Dispatch(EBattlePassStoreEvent.BattlePassClose);
			}
			else if (!flag)
			{
				ClearCacheInfos();
				FullSyncGenCurInfos(rsp, isInfoUpdate: false);
			}
			else
			{
				FullSyncGenCurInfos(rsp, isInfoUpdate: true);
			}
		}
	}

	private void ClearCacheInfos()
	{
		curBattlePassId = 0;
		curLevel = 0u;
		curExp = 0u;
		curWeekExp = 0u;
		buyPremiumState = 0u;
		curWeekTaskEndTime = 0uL;
		curPassEndTime = 0uL;
		bIsRefund = false;
		maxLevel = 1;
		maxExpForWeek = 10000;
		cacheSoulEssenceLevel = 0;
		buyTimeLimitBeforeClose = 0;
		rewardIdList.Clear();
		specialDisplayRewardIdList.Clear();
		specialDisplayRewardLevelList.Clear();
		m_levelToRewardId.Clear();
		normalGainedRewardIdSet.Clear();
		premiumGainedRewardIdSet.Clear();
		taskInfoList.Clear();
		m_taskInfoDict.Clear();
		m_typeToTaskIds.Clear();
		bInited = false;
		bCfgInited = false;
	}

	private void FullSyncGenCurInfos(SCBattlePassSync rsp, bool isInfoUpdate)
	{
		BattlePassInfo info = rsp.info;
		if (!isInfoUpdate)
		{
			curBattlePassId = (int)info.battlepassId;
		}
		bIsRefund = info.isRefund;
		UpdateExpAndLevelInfo(info, isInfoUpdate);
		UpdatePayState(info.payState);
		UpdateRewardsState(info.recvedFreeRewards, info.recvedPayRewards);
		UpdateTaskEndTime(rsp);
		if (!isInfoUpdate)
		{
			GenRewardInfos();
		}
		GenTaskInfos(info);
		if (isInfoUpdate)
		{
			UpdateRewardsRedDot();
			UpdateTasksRedDot();
		}
		else
		{
			InitAllRedDots();
		}
		bInited = true;
	}

	private void GenRewardInfos()
	{
		TDBattlePass data = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(curBattlePassId);
		maxLevel = 1;
		int rewardId = data.rewardId;
		rewardIdList.Clear();
		specialDisplayRewardIdList.Clear();
		specialDisplayRewardLevelList.Clear();
		m_levelToRewardId.Clear();
		foreach (KeyValuePair<int, TDBattlePassReward> item in TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetInstance())
		{
			TDBattlePassReward value = item.Value;
			if (value.teamId != rewardId)
			{
				continue;
			}
			uint id = (uint)value.id;
			rewardIdList.Add(id);
			m_levelToRewardId.Add(value.level, id);
			maxLevel = Math.Max(maxLevel, value.level);
			if (value.special == 1)
			{
				specialDisplayRewardIdList.Add(id);
				specialDisplayRewardLevelList.Add(value.level);
			}
			if (value.soulessenceMark == 1)
			{
				if (cacheSoulEssenceLevel != 0 && cacheSoulEssenceLevel != value.level)
				{
					MJLog.LogError("通行证{0} 存在多个灵子奖励 请检查配置 level{1} -> {2}", curBattlePassId, cacheSoulEssenceLevel, value.level, ELogModule.BattlePass);
				}
				cacheSoulEssenceLevel = value.level;
			}
		}
		if (maxLevel != rewardIdList.Count)
		{
			MJLog.LogError("通行证{0} 对应的奖励组:{1} 等级不连续，请检查配置", curBattlePassId, rewardId, ELogModule.BattlePass);
		}
		rewardIdList.Sort((uint idA, uint idB) =>
		{
			TDBattlePassReward data2 = TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetData((int)idA);
			TDBattlePassReward data3 = TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetData((int)idB);
			return data2.level.CompareTo(data3.level);
		});
		specialDisplayRewardIdList.Sort((uint idA, uint idB) =>
		{
			TDBattlePassReward data2 = TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetData((int)idA);
			TDBattlePassReward data3 = TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetData((int)idB);
			return data2.level.CompareTo(data3.level);
		});
		specialDisplayRewardLevelList.Sort((int levelA, int levelB) => levelA.CompareTo(levelB));
	}

	private void UpdateRewardsState(uint[] recvedFreeRewards, uint[] recvedPayRewards)
	{
		normalGainedRewardIdSet.Clear();
		premiumGainedRewardIdSet.Clear();
		if (recvedFreeRewards != null)
		{
			for (int i = 0; i < recvedFreeRewards.Length; i++)
			{
				normalGainedRewardIdSet.Add(recvedFreeRewards[i]);
			}
		}
		if (recvedPayRewards != null)
		{
			for (int j = 0; j < recvedPayRewards.Length; j++)
			{
				premiumGainedRewardIdSet.Add(recvedPayRewards[j]);
			}
		}
		UpdateRewardGainState();
	}

	private void UpdateRewardGainState()
	{
		UpdateRewardsRedDot();
		EventAdapter<EBattlePassStoreEvent>.instance.Dispatch(EBattlePassStoreEvent.RewardsGainStateUpdate);
	}

	private void UpdateTaskEndTime(SCBattlePassSync rsp)
	{
		curWeekTaskEndTime = rsp.weekEndTime;
		curPassEndTime = rsp.battlepassEndTime;
	}

	private void GenTaskInfos(BattlePassInfo info)
	{
		m_taskInfoDict.Clear();
		m_typeToTaskIds.Clear();
		m_typeToTaskIds.set_Item(1, new List<int>());
		if (info.dayTasks != null)
		{
			foreach (BattlePassTaskInfo dayTask in info.dayTasks)
			{
				int taskId = (int)dayTask.taskId;
				m_typeToTaskIds.get_Item(1).Add(taskId);
				SetTaskInfo(taskId, dayTask);
			}
		}
		m_typeToTaskIds.set_Item(2, new List<int>());
		if (info.weekTasks != null)
		{
			foreach (BattlePassTaskInfo weekTask in info.weekTasks)
			{
				int taskId2 = (int)weekTask.taskId;
				m_typeToTaskIds.get_Item(2).Add(taskId2);
				SetTaskInfo(taskId2, weekTask);
			}
		}
		m_typeToTaskIds.set_Item(3, new List<int>());
		if (info.foreverTasks != null)
		{
			foreach (BattlePassTaskInfo foreverTask in info.foreverTasks)
			{
				int taskId3 = (int)foreverTask.taskId;
				m_typeToTaskIds.get_Item(3).Add(taskId3);
				SetTaskInfo(taskId3, foreverTask);
			}
		}
		EventAdapter<EBattlePassStoreEvent>.instance.Dispatch(EBattlePassStoreEvent.TaskInfoUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Dispatch(EBattlePassStoreEvent.RefreshTasks);
	}

	private void GenCacheSoulEssenceInfo()
	{
		m_soulEssenceId2ResId.Clear();
		if (curBattlePassId == 0)
		{
			return;
		}
		int resourceId = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(curBattlePassId).resourceId;
		foreach (KeyValuePair<int, TDBattlePassResource> item in TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetInstance())
		{
			int key = item.Key;
			TDBattlePassResource value = item.Value;
			if (value.groupId == resourceId)
			{
				m_soulEssenceId2ResId.TryAdd(value.soulessenceId, key);
			}
		}
	}

	private void SetTaskInfo(int taskId, BattlePassTaskInfo taskInfo)
	{
		if (taskInfo == null || taskInfo.state == BattlePassTaskInfo.TaskState.Invalid)
		{
			List<int> taskTypes = GetTaskTypes();
			for (int i = 0; i < taskTypes.Count; i++)
			{
				int key = taskTypes.get_Item(i);
				List<int> list = m_typeToTaskIds.get_Item(key);
				if (list != null)
				{
					int num = list.IndexOf(taskId);
					if (num != -1)
					{
						list.RemoveAt(num);
						break;
					}
				}
			}
			m_taskInfoDict.Remove(taskId);
		}
		else
		{
			m_taskInfoDict.set_Item(taskId, taskInfo);
		}
	}

	private void UpdateExpAndLevelInfo(BattlePassInfo info, bool bIsInfoUpdate)
	{
		if (info.battlepassId != curBattlePassId)
		{
			MJLog.LogError("UpdateExpAndLevelInfo BattlePass对不上! 目标:{0} 当前:{1}", info.battlepassId, curBattlePassId);
		}
		else
		{
			UpdateExpAndLevelInfos(info.level, info.exp, info.currWeekExp, bIsInfoUpdate);
		}
	}

	private void UpdateExpAndLevelInfo(SCBattlePassLevelExpPaySync info)
	{
		if (info.battlepassId != curBattlePassId)
		{
			MJLog.LogError("UpdateExpAndLevelInfo BattlePass对不上! 目标:{0} 当前:{1}", info.battlepassId, curBattlePassId);
		}
		else
		{
			UpdateExpAndLevelInfos(info.level, info.exp, info.currWeekExp, isInfoUpdate: true);
		}
	}

	private void UpdateExpAndLevelInfos(uint newLevel, uint newExp, uint newCurWeekExp, bool isInfoUpdate)
	{
		uint num = curLevel;
		uint num2 = curExp;
		curLevel = newLevel;
		curExp = newExp;
		curWeekExp = newCurWeekExp;
		bool flag = num2 != curExp;
		bool flag2 = num != curLevel;
		if ((flag | flag2) && isInfoUpdate)
		{
			VarList varList = VarList.Get() < (int)num2 < (int)curExp < (int)num < (int)curLevel;
			EventAdapter<EBattlePassStoreEvent>.instance.Dispatch(EBattlePassStoreEvent.ExpInfoUpdate, varList);
		}
		if (flag2)
		{
			UpdateRewardGainState();
			if (newLevel == GetMaxLevel())
			{
				UpdateTasksRedDot();
			}
			if (isInfoUpdate)
			{
				VarList varList2 = VarList.Get() < (int)num < (int)curLevel;
				EventAdapter<EBattlePassStoreEvent>.instance.Dispatch(EBattlePassStoreEvent.LevelUpdate, varList2);
			}
		}
	}

	private void UpdatePayState(uint payState, bool checkShowTips = false)
	{
		uint num = buyPremiumState;
		bool flag = HasBuyPremium();
		if (buyPremiumState != payState)
		{
			buyPremiumState = payState;
			bool flag2 = HasBuyPremium();
			if (flag != flag2)
			{
				UpdateRewardGainState();
			}
			VarList varList = VarList.Get() < num < buyPremiumState;
			EventAdapter<EBattlePassStoreEvent>.instance.Dispatch(EBattlePassStoreEvent.PremiumStateUpdate, varList);
		}
	}

	private void UpdateSingleTaskInfo(BattlePassTaskInfo taskInfo)
	{
		int taskId = (int)taskInfo.taskId;
		if (!m_taskInfoDict.ContainsKey(taskId))
		{
			if (!CheckShowBattlePass())
			{
				MJLog.LogError("通行证未初始化!", ELogModule.BattlePass);
				return;
			}
			int type = TDBaseTable<TDBattlePassTaskTable, TDBattlePassTask, int>.GetData(taskId).type;
			if (type != 0)
			{
				List<int> list = m_typeToTaskIds.get_Item(type);
				if (list == null)
				{
					m_typeToTaskIds.set_Item(type, new List<int>());
					list = m_typeToTaskIds.get_Item(type);
				}
				list.Add(taskId);
			}
			else
			{
				MJLog.LogError("通行证任务更新获取不到{0}的配置", taskId, ELogModule.BattlePass);
			}
		}
		SetTaskInfo(taskId, taskInfo);
	}

	public static void ClearGlobalCacheInfo()
	{
		m_soulEssenceItemIdSet?.Clear();
		m_soulEssenceItemIdSet = null;
		bSoulEssenceIdSetItemInited = false;
		m_soulEssenceId2ResId?.Clear();
		m_soulEssenceId2ResId = null;
		bSoulEssenceId2ResIdInited = false;
	}

	public static bool CheckIsBattlePassSoulEssenceSelectItem(int itemType, int itemId)
	{
		if (!bSoulEssenceIdSetItemInited)
		{
			m_soulEssenceItemIdSet = new HashSet<int>();
			TDBattlePassRewardTable instance = TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetInstance();
			List<List<int>> retList = new List<List<int>>();
			foreach (KeyValuePair<int, TDBattlePassReward> item2 in instance)
			{
				TDBattlePassReward value = item2.Value;
				if (value.soulessenceMark != 1)
				{
					continue;
				}
				value.advancedReward.ToListList(ref retList);
				if (retList.Count != 1)
				{
					MJLog.LogError("解析通行证灵子奖励时发生错误（多个奖励或无奖励），请检查配置! BattlePassRewardId{0}", value.id);
					continue;
				}
				List<int> list = retList.get_Item(0);
				if (list.Count < 2)
				{
					MJLog.LogError("解析通行证灵子奖励时发生错误（奖励配置格式不对），请检查配置! BattlePassRewardId{0}", value.id);
				}
				int item = list.get_Item(1);
				m_soulEssenceItemIdSet.Add(item);
			}
			bSoulEssenceIdSetItemInited = true;
		}
		if (itemType != 3)
		{
			return false;
		}
		return m_soulEssenceItemIdSet.Contains(itemId);
	}

	public static int GetResIdBySoulEssenceId(int inSoulEssenceId)
	{
		if (!bSoulEssenceId2ResIdInited)
		{
			m_soulEssenceId2ResId = new Dictionary<int, int>();
			foreach (KeyValuePair<int, TDBattlePassResource> item in TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetInstance())
			{
				int key = item.Key;
				TDBattlePassResource value = item.Value;
				if (!m_soulEssenceId2ResId.TryAdd(value.soulessenceId, key))
				{
					MJLog.LogError("BattlePassResource中存在重复的灵子ID映射! Id{0}", value.soulessenceId);
				}
			}
			bSoulEssenceId2ResIdInited = true;
		}
		return m_soulEssenceId2ResId.GetValueOrDefault(inSoulEssenceId, 0);
	}

	public static List<int> GetSoulEssenceIdListByItemId(int itemId)
	{
		List<int> list = new List<int>();
		if (itemId <= 0)
		{
			return list;
		}
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		if (data == null)
		{
			MJLog.LogError("通行证灵子自选道具在common_item表中不存在! itemId:{0}", itemId, ELogModule.BattlePass);
			return list;
		}
		List<List<int>> retList = new List<List<int>>();
		data.giftBagReward.ToListList(ref retList);
		for (int i = 0; i < retList.Count; i++)
		{
			List<int> list2 = retList.get_Item(i);
			int num = list2.get_Item(0);
			int num2 = list2.get_Item(1);
			if (num != 9)
			{
				MJLog.LogError("灵子奖励 id:{0} 配置的giftBagReward存在非灵子id:{1} 请策划检查配置!", itemId, num2, ELogModule.BattlePass);
			}
			else
			{
				list.Add(num2);
			}
		}
		return list;
	}

	public string GetRewardRootRedDotName()
	{
		if (rewardRootRedDotName == null)
		{
			rewardRootRedDotName = "BattlePass_RewardRoot";
		}
		return rewardRootRedDotName;
	}

	public string GetRewardRootSubRedDotName()
	{
		if (rewardRootSubRedDotName == null)
		{
			rewardRootSubRedDotName = "BattlePass_RewardRootSub";
		}
		return rewardRootSubRedDotName;
	}

	public string GetTaskRootRedDotName()
	{
		if (taskRootRedDotName == null)
		{
			taskRootRedDotName = "BattlePass_TaskRoot";
		}
		return taskRootRedDotName;
	}

	public string GetTaskRootSubRedDotName()
	{
		if (taskRootSubRedDotName == null)
		{
			taskRootSubRedDotName = "BattlePass_TaskRootSub";
		}
		return taskRootSubRedDotName;
	}

	public string GetPreviewRootRedDotName()
	{
		if (previewRootRedDotName == null)
		{
			previewRootRedDotName = "BattlePass_PreviewRoot";
		}
		return previewRootRedDotName;
	}

	public string GetRewardRedDotNameByLevel(int level, bool isPremium)
	{
		if (isPremium)
		{
			if (!rewardPremiumRedDotNameCache.ContainsKey(level))
			{
				rewardPremiumRedDotNameCache.set_Item(level, string.Format("{0}_Reward_Premium_{1}", "BattlePass", level));
			}
			return rewardPremiumRedDotNameCache.get_Item(level);
		}
		if (!rewardNormalRedDotNameCache.ContainsKey(level))
		{
			rewardNormalRedDotNameCache.set_Item(level, string.Format("{0}_Reward_Normal_{1}", "BattlePass", level));
		}
		return rewardNormalRedDotNameCache.get_Item(level);
	}

	public string GetSpecialRewardRedDotNameByLevel(int level, bool isPremium)
	{
		if (isPremium)
		{
			if (!specialRewardPremiumRedDotNameCache.ContainsKey(level))
			{
				specialRewardPremiumRedDotNameCache.set_Item(level, string.Format("{0}_RewardSpecial_Premium_{1}", "BattlePass", level));
			}
			return specialRewardPremiumRedDotNameCache.get_Item(level);
		}
		if (!specialRewardNormalRedDotNameCache.ContainsKey(level))
		{
			specialRewardNormalRedDotNameCache.set_Item(level, string.Format("{0}_RewardSpecial_Normal_{1}", "BattlePass", level));
		}
		return specialRewardNormalRedDotNameCache.get_Item(level);
	}

	public string GetTaskTypeRedDotName(int taskType)
	{
		if (!taskTypeRedDotNameCache.ContainsKey(taskType))
		{
			taskTypeRedDotNameCache.set_Item(taskType, string.Format("{0}_TaskType_{1}", "BattlePass", taskType));
		}
		return taskTypeRedDotNameCache.get_Item(taskType);
	}

	public string GetTaskRedDotName(int taskId)
	{
		if (!taskRedDotNameCache.ContainsKey(taskId))
		{
			taskRedDotNameCache.set_Item(taskId, string.Format("{0}_Task_{1}", "BattlePass", taskId));
		}
		return taskRedDotNameCache.get_Item(taskId);
	}

	private void InitAllRedDots(bool force = false)
	{
		if (redDotInited && !force)
		{
			return;
		}
		ClearCurRedDots();
		RedDotNode parent = AzurWorld.RedDotMgr.RegistRedDot("BattlePass", null, CheckShowBattlePassRedDot);
		string id = GetRewardRootRedDotName();
		RedDotNode parent2 = AzurWorld.RedDotMgr.RegistRedDot(id, parent);
		string id2 = GetRewardRootSubRedDotName();
		RedDotNode parent3 = AzurWorld.RedDotMgr.RegistRedDot(id2, parent2);
		string id3 = GetTaskRootRedDotName();
		RedDotNode parent4 = AzurWorld.RedDotMgr.RegistRedDot(id3, parent);
		string id4 = GetTaskRootSubRedDotName();
		RedDotNode parent5 = AzurWorld.RedDotMgr.RegistRedDot(id4, parent4);
		string id5 = GetPreviewRootRedDotName();
		AzurWorld.RedDotMgr.RegistRedDot(id5, parent);
		for (int i = 1; i <= GetMaxLevel(); i++)
		{
			string rewardRedDotNameByLevel = GetRewardRedDotNameByLevel(i, isPremium: false);
			string rewardRedDotNameByLevel2 = GetRewardRedDotNameByLevel(i, isPremium: true);
			RDName2LevelNormal.Add(rewardRedDotNameByLevel, i);
			RDName2LevelPremium.Add(rewardRedDotNameByLevel2, i);
			AzurWorld.RedDotMgr.RegistRedDot(rewardRedDotNameByLevel, parent3, CheckShowNormalReward);
			AzurWorld.RedDotMgr.RegistRedDot(rewardRedDotNameByLevel2, parent3, CheckShowPremiumReward);
		}
		for (int j = 0; j < specialDisplayRewardLevelList.Count; j++)
		{
			int num = specialDisplayRewardLevelList.get_Item(j);
			string specialRewardRedDotNameByLevel = GetSpecialRewardRedDotNameByLevel(num, isPremium: false);
			string specialRewardRedDotNameByLevel2 = GetSpecialRewardRedDotNameByLevel(num, isPremium: true);
			RDName2SpecialNormalLevel.Add(specialRewardRedDotNameByLevel, num);
			RDName2SpecialPremiumLevel.Add(specialRewardRedDotNameByLevel2, num);
			AzurWorld.RedDotMgr.RegistRedDot(specialRewardRedDotNameByLevel, parent3, CheckShowSpecialNormalReward);
			AzurWorld.RedDotMgr.RegistRedDot(specialRewardRedDotNameByLevel2, parent3, CheckShowSpecialPremiumReward);
		}
		foreach (int taskType in GetTaskTypes())
		{
			string taskTypeRedDotName = GetTaskTypeRedDotName(taskType);
			RDName2TaskTypeId.Add(taskTypeRedDotName, taskType);
			AzurWorld.RedDotMgr.RegistRedDot(taskTypeRedDotName, parent5, CheckShowTaskType);
		}
		redDotInited = true;
	}

	private void ClearCurRedDots(bool markDirty = false)
	{
		rewardNormalRedDotNameCache.Clear();
		rewardPremiumRedDotNameCache.Clear();
		specialRewardNormalRedDotNameCache.Clear();
		specialRewardPremiumRedDotNameCache.Clear();
		taskTypeRedDotNameCache.Clear();
		taskRedDotNameCache.Clear();
		RDName2LevelNormal.Clear();
		RDName2LevelPremium.Clear();
		RDName2SpecialNormalLevel.Clear();
		RDName2SpecialPremiumLevel.Clear();
		RDName2TaskTypeId.Clear();
		RDName2TaskId.Clear();
		if (markDirty && redDotInited)
		{
			UpdateRewardsRedDot();
			UpdateTasksRedDot();
			AzurWorld.RedDotMgr.MarkDirty("BattlePass");
		}
		redDotInited = false;
	}

	private void UpdateRewardsRedDot()
	{
		if (!redDotInited)
		{
			return;
		}
		for (int i = 1; i <= GetMaxLevel(); i++)
		{
			string rewardRedDotNameByLevel = GetRewardRedDotNameByLevel(i, isPremium: false);
			string rewardRedDotNameByLevel2 = GetRewardRedDotNameByLevel(i, isPremium: true);
			if (rewardRedDotNameByLevel != null)
			{
				AzurWorld.RedDotMgr.MarkDirty(rewardRedDotNameByLevel);
			}
			if (rewardRedDotNameByLevel2 != null)
			{
				AzurWorld.RedDotMgr.MarkDirty(rewardRedDotNameByLevel2);
			}
		}
		for (int j = 0; j < specialDisplayRewardLevelList.Count; j++)
		{
			int level = specialDisplayRewardLevelList.get_Item(j);
			string specialRewardRedDotNameByLevel = GetSpecialRewardRedDotNameByLevel(level, isPremium: false);
			string specialRewardRedDotNameByLevel2 = GetSpecialRewardRedDotNameByLevel(level, isPremium: true);
			if (specialRewardRedDotNameByLevel != null)
			{
				AzurWorld.RedDotMgr.MarkDirty(specialRewardRedDotNameByLevel);
			}
			if (specialRewardRedDotNameByLevel2 != null)
			{
				AzurWorld.RedDotMgr.MarkDirty(specialRewardRedDotNameByLevel2);
			}
		}
	}

	private void UpdateTasksRedDot()
	{
		if (!redDotInited)
		{
			return;
		}
		foreach (int taskType in GetTaskTypes())
		{
			string taskTypeRedDotName = GetTaskTypeRedDotName(taskType);
			if (taskTypeRedDotName != null)
			{
				AzurWorld.RedDotMgr.MarkDirty(taskTypeRedDotName);
			}
		}
	}

	public bool CheckShowBattlePassRedDot(RedDotNode node)
	{
		return CheckShowBattlePass();
	}

	private bool CheckShowNormalReward(RedDotNode node)
	{
		if (RDName2LevelNormal.TryGetValue(node.name, out var value))
		{
			return CheckIsAbleToGainByLevel(value, isPremium: false);
		}
		return false;
	}

	private bool CheckShowPremiumReward(RedDotNode node)
	{
		if (RDName2LevelPremium.TryGetValue(node.name, out var value))
		{
			return CheckIsAbleToGainByLevel(value, isPremium: true);
		}
		return false;
	}

	private bool CheckShowSpecialNormalReward(RedDotNode node)
	{
		if (RDName2SpecialNormalLevel.TryGetValue(node.name, out var value))
		{
			return CheckIsAbleToGainByLevel(value, isPremium: false);
		}
		return false;
	}

	private bool CheckShowSpecialPremiumReward(RedDotNode node)
	{
		if (RDName2SpecialPremiumLevel.TryGetValue(node.name, out var value))
		{
			return CheckIsAbleToGainByLevel(value, isPremium: true);
		}
		return false;
	}

	private bool CheckShowTaskType(RedDotNode node)
	{
		bool result = false;
		if (IsMaxLevel())
		{
			return false;
		}
		if (RDName2TaskTypeId.TryGetValue(node.name, out var value))
		{
			if (IsWeeklyLimitTaskType(value) && IsMaxWeekExp())
			{
				return false;
			}
			List<int> taskIdsByType = GetTaskIdsByType(value);
			for (int i = 0; i < taskIdsByType.Count; i++)
			{
				int taskId = taskIdsByType.get_Item(i);
				if (IsTaskRewardable(taskId))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}
}
