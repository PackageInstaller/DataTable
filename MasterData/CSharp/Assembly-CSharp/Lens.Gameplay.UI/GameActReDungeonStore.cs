using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Gameplay.Modules.Integrate.FriendManager;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Lens.Tools.RuntimeDebug;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class GameActReDungeonStore : BaseStore
{
	private List<WorldRewardData> m_cacheRewardList;

	private const string ACT_REPEAT_CHALLENGE_LEVEL = "ACT_REPEAT_CHALLENGE_LEVEL";

	public const int CHAPTER_NUM_MAX = 4;

	private int m_repeatEventId;

	private int m_chapterGroupId;

	private int m_taskGroupId;

	private List<GameActReDungeonChapterData> m_chapterDtaList;

	private Dictionary<int, GameActReDungeonLevelData> m_levelDataDic;

	private int m_curChallengeLevelId;

	private bool m_curChallengeLevelIsPass;

	private int m_extraDropNum;

	private int m_extraDropNumTime;

	private bool isInit;

	private int m_curChangeIndex;

	private Dictionary<int, List<GameActRankData>> m_levelRandListDic = new Dictionary<int, List<GameActRankData>>();

	private Dictionary<int, int> m_levelSelfRankDic = new Dictionary<int, int>();

	private Dictionary<int, double> m_levelReqTimeDic = new Dictionary<int, double>();

	private Dictionary<uint, PlayerInfoData> playerInfoDataDict = new Dictionary<uint, PlayerInfoData>();

	private Dictionary<uint, byte> reqPlayerInfoDataDict = new Dictionary<uint, byte>();

	private List<uint> reqPlayerInfoList = new List<uint>(10);

	private const int rankPlayerInfoReqBatchSize = 50;

	private const double rankPlayerInfoReqInterval = 1.0;

	private double nextRankPlayerInfoReqTime;

	private bool isRankPlayerInfoRequesting;

	private Dictionary<int, GameActTaskData> m_taskDic = new Dictionary<int, GameActTaskData>();

	public void OnSCRepeatEventLevelModify(int errorCode, SCRepeatEventLevelModify protoData)
	{
		SyncRepeatEventLevelFinishedData(protoData.levelData);
		if (protoData.extraRewardData != null)
		{
			m_extraDropNum = (int)protoData.extraRewardData.dailyCount;
			m_extraDropNumTime = (int)protoData.extraRewardData.lastTime;
		}
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().Dispatch(EGameActReDungeonStoreEvent.refreshLevelData);
	}

	public void SyncRepeatEventData(int errorCode, SCRepeatEventSync protoData)
	{
		if (errorCode > 0)
		{
			return;
		}
		List<RepeatEventLevelFinishedData> finishedLevelDatas = protoData.finishedLevelDatas;
		foreach (KeyValuePair<int, GameActReDungeonLevelData> item in m_levelDataDic)
		{
			ClassManager.Free(item.Value);
		}
		m_levelDataDic.Clear();
		foreach (RepeatEventLevelFinishedData item2 in finishedLevelDatas)
		{
			SyncRepeatEventLevelFinishedData(item2);
		}
		if (m_curChallengeLevelId > 0)
		{
			m_curChallengeLevelIsPass = IsUnLockLevel(m_curChallengeLevelId);
		}
		if (protoData.extraRewardData != null)
		{
			m_extraDropNum = (int)protoData.extraRewardData.dailyCount;
			m_extraDropNumTime = (int)protoData.extraRewardData.lastTime;
		}
		else
		{
			m_extraDropNum = 0;
			m_extraDropNumTime = 0;
		}
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().Dispatch(EGameActReDungeonStoreEvent.refreshLevelData);
	}

	public void SyncRepeatEventLevelFinishedData(RepeatEventLevelFinishedData finishedData)
	{
		if (finishedData == null)
		{
			return;
		}
		int levelId = (int)finishedData.levelId;
		if (!m_levelDataDic.TryGetValue(levelId, out var value))
		{
			value = ClassManager.Get<GameActReDungeonLevelData>();
			m_levelDataDic.Add(levelId, value);
		}
		value.fightNum = (short)finishedData.publicData.dailyCount;
		value.isFirstPassRewardFetched = finishedData.publicData.fristPassRewardFetched;
		foreach (RepeatEventLevelFinishedModeSavedData modeSaveData in finishedData.modeSaveDatas)
		{
			if (modeSaveData.mode == 1)
			{
				value.normalStar = (byte)modeSaveData.starCount;
				value.normalPassTime = (int)modeSaveData.passTime;
				value.isNormalFreeStaminaUsed = modeSaveData.freeStaminaUsed;
			}
			else if (modeSaveData.mode == 2)
			{
				value.hardStar = (byte)modeSaveData.starCount;
				value.hardPassTime = (int)modeSaveData.passTime;
				value.isHardFreeStaminaUsed = modeSaveData.freeStaminaUsed;
			}
		}
	}

	public void ReqCSProtoEnterLevelDungeon(int levelId, Action callback = null)
	{
		int chapterByLevelId = GetChapterByLevelId(levelId);
		uint levelModel = (uint)GetLevelModel(levelId);
		ReqCSProtoEnterLevelDungeon((uint)m_repeatEventId, (uint)chapterByLevelId, (uint)levelId, levelModel, callback);
	}

	public void ReqCSProtoEnterLevelDungeon(uint activityId, uint chapterId, uint levelId, uint model, Action callback = null)
	{
		SetCurChallenge((int)levelId);
		CSRepeatEventEnterLevelReq cSRepeatEventEnterLevelReq = ProtoFactory.Get<CSRepeatEventEnterLevelReq>();
		cSRepeatEventEnterLevelReq.activity = activityId;
		cSRepeatEventEnterLevelReq.chapter = chapterId;
		cSRepeatEventEnterLevelReq.level = levelId;
		cSRepeatEventEnterLevelReq.mode = model;
		NetManager.SendMessage(CSProtoIDType.CSProtoRepeatEventEnterLevelReq, cSRepeatEventEnterLevelReq, (int errorCode, object obj) =>
		{
			if (errorCode <= 0)
			{
				callback?.Invoke();
			}
		}, isMask: false);
	}

	public void ReqGetRankList(uint activityId, uint levelId, long from = 1L, long to = 100L)
	{
		GetRankListReq getRankListReq = ProtoFactory.Get<GetRankListReq>();
		getRankListReq.rankKey = ProtoFactory.Get<RankKey>();
		getRankListReq.rankKey.typ = RankType.RtActivityRepetEvent;
		getRankListReq.rankKey.activityId = activityId;
		getRankListReq.rankKey.confId = levelId;
		getRankListReq.from = from;
		getRankListReq.to = to;
		NetManager.SendMessage(CSProtoIDType.CSProtoGetRankList, getRankListReq, null, isMask: false);
	}

	public void OnGetRankListNtf(int errorCode, GetRankListRsp protoData)
	{
		if (errorCode > 0)
		{
			return;
		}
		int confId = (int)protoData.rankKey.confId;
		if (!m_levelRandListDic.TryGetValue(confId, out var value))
		{
			value = new List<GameActRankData>();
			m_levelRandListDic.set_Item(confId, value);
		}
		value.Clear();
		FriendStore store = StoreManager.GetStore<FriendStore>();
		int num = 1;
		List<uint> list = new List<uint>();
		foreach (RankMember memberList in protoData.memberLists)
		{
			GameActRankData item = new GameActRankData
			{
				rank = num,
				playerId = (int)memberList.playerId,
				passTime = (int)memberList.score
			};
			value.Add(item);
			num++;
			if (store.GetPlayerBaseInfo((int)memberList.playerId) == null)
			{
				list.Add(memberList.playerId);
			}
		}
		foreach (uint item2 in list)
		{
			ReqRankPlayerInfoData(item2);
		}
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().Dispatch(EGameActReDungeonStoreEvent.refreshRankList, VarList.Get() < confId);
	}

	public void ReqGetRankDetail(uint activityId, uint levelId)
	{
		GetRankDetailReq getRankDetailReq = ProtoFactory.Get<GetRankDetailReq>();
		getRankDetailReq.rankKey = ProtoFactory.Get<RankKey>();
		getRankDetailReq.rankKey.typ = RankType.RtActivityRepetEvent;
		getRankDetailReq.rankKey.activityId = activityId;
		getRankDetailReq.rankKey.confId = levelId;
		NetManager.SendMessage(CSProtoIDType.CSProtoGetRankDetail, getRankDetailReq, null, isMask: false);
	}

	public void OnGetRankDetailNtf(int errorCode, GetRankDetailRsp protoData)
	{
		if (errorCode <= 0)
		{
			RankKey rankKey = protoData.rankKey;
			int num = 0;
			if (rankKey != null)
			{
				num = (int)rankKey.confId;
			}
			int value = (int)protoData.rank;
			m_levelSelfRankDic.set_Item(num, value);
			EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().Dispatch(EGameActReDungeonStoreEvent.refreshRankSelfData, VarList.Get() < num);
		}
	}

	public void SyncRepeatEventTaskSync(int errorCode, SCRepeatEventTaskSync protoData)
	{
		if (errorCode > 0)
		{
			return;
		}
		m_taskDic.Clear();
		AzurWorld.RedDotMgr.MarkDirty("GameAct_RepeatEventTaskReward");
		AzurWorld.RedDotMgr.MarkDirty("GameAct");
		if (protoData.finishedTaskDatas != null)
		{
			foreach (RepeatEventTaskFinishedDataClient finishedTaskData in protoData.finishedTaskDatas)
			{
				if (finishedTaskData.eventId == m_repeatEventId)
				{
					GameActTaskData value = new GameActTaskData
					{
						id = (int)finishedTaskData.taskId,
						process = (int)finishedTaskData.value,
						state = (EGameActTaskState)finishedTaskData.status
					};
					m_taskDic.set_Item(value.id, value);
				}
			}
		}
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().Dispatch(EGameActReDungeonStoreEvent.refreshTask);
		AzurWorld.RedDotMgr.MarkDirty("GameAct_RepeatEventTaskReward");
		AzurWorld.RedDotMgr.MarkDirty("GameAct");
	}

	public void SyncRepeatEventTaskModify(int errorCode, SCRepeatEventTaskSync protoData)
	{
		if (errorCode > 0)
		{
			return;
		}
		if (protoData.finishedTaskDatas != null)
		{
			foreach (RepeatEventTaskFinishedDataClient finishedTaskData in protoData.finishedTaskDatas)
			{
				if (finishedTaskData.eventId == m_repeatEventId)
				{
					GameActTaskData value = new GameActTaskData
					{
						id = (int)finishedTaskData.taskId,
						process = (int)finishedTaskData.value,
						state = (EGameActTaskState)finishedTaskData.status
					};
					m_taskDic.set_Item(value.id, value);
				}
			}
		}
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().Dispatch(EGameActReDungeonStoreEvent.refreshTask);
		AzurWorld.RedDotMgr.MarkDirty("GameAct_RepeatEventTaskReward");
		AzurWorld.RedDotMgr.MarkDirty("GameAct");
	}

	public void ReqRepeatEventTaskReward()
	{
		CSRepeatedUint32 data = ProtoFactory.Get<CSRepeatedUint32>();
		NetManager.SendMessage(CSProtoIDType.CSProtoRepeatEventGetTaskReward, data, null, isMask: false);
	}

	private void SyncRepeatEventGetTaskReward(int errorCode, Rewards rewards)
	{
		if (rewards != null)
		{
			List<WorldRewardData> list = new List<WorldRewardData>();
			WorldHelper.GetRewardData(rewards, list);
			if (list.Count != 0)
			{
				m_cacheRewardList = list;
			}
		}
	}

	public void ShowCommonRewards()
	{
		if (m_cacheRewardList != null)
		{
			WorldAdapter.ShowCommonRewardsWithShowType(m_cacheRewardList, 3);
			ClearCommonRewards();
		}
	}

	public void ClearCommonRewards()
	{
		m_cacheRewardList = null;
	}

	public int GetEventId()
	{
		return m_repeatEventId;
	}

	public List<GameActReDungeonChapterData> GetChapterDataList()
	{
		return m_chapterDtaList;
	}

	public List<int> GetChapterLevelIds(int chapterId)
	{
		foreach (GameActReDungeonChapterData chapterDta in m_chapterDtaList)
		{
			if (chapterDta.id == chapterId)
			{
				return chapterDta.levelIds;
			}
		}
		return null;
	}

	public int GetChapterByLevelId(int levelId)
	{
		int num = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(levelId).group;
		foreach (GameActReDungeonChapterData chapterDta in m_chapterDtaList)
		{
			if (chapterDta.levelGroupId == num)
			{
				return chapterDta.id;
			}
		}
		return -1;
	}

	public int GetChapterNextLevelId(int levelId)
	{
		int chapterByLevelId = GetChapterByLevelId(levelId);
		if (chapterByLevelId <= 0)
		{
			return 0;
		}
		List<int> chapterLevelIds = GetChapterLevelIds(chapterByLevelId);
		if (chapterLevelIds == null)
		{
			return 0;
		}
		int num = -1;
		for (int i = 0; i < chapterLevelIds.Count; i++)
		{
			if (levelId == chapterLevelIds.get_Item(i))
			{
				num = i + 1;
				break;
			}
		}
		if (num >= 0 && num < chapterLevelIds.Count)
		{
			return chapterLevelIds.get_Item(num);
		}
		return 0;
	}

	public bool IsUnLockChapter(int chapterId)
	{
		TDRepeatEventChapter data = TDBaseTable<TDRepeatEventChapterTable, TDRepeatEventChapter, int>.GetData(chapterId);
		if (data.preLevel > 0 && data.preLevelDiff > 0)
		{
			if (!m_levelDataDic.ContainsKey(data.preLevel))
			{
				return false;
			}
			if (data.preLevelDiff == 1)
			{
				return m_levelDataDic.get_Item(data.preLevel).normalStar > 0;
			}
			if (data.preLevelDiff == 2)
			{
				return m_levelDataDic.get_Item(data.preLevel).hardStar > 0;
			}
			return false;
		}
		return true;
	}

	public bool IsUnLockLevel(int levelId)
	{
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(levelId);
		if (data.preLevel > 0 && data.preLevelDiff > 0)
		{
			if (!m_levelDataDic.ContainsKey(data.preLevel))
			{
				return false;
			}
			if (data.preLevelDiff == 1)
			{
				return m_levelDataDic.get_Item(data.preLevel).normalStar > 0;
			}
			if (data.preLevelDiff == 2)
			{
				return m_levelDataDic.get_Item(data.preLevel).hardStar > 0;
			}
			return false;
		}
		return true;
	}

	public GameActReDungeonLevelData GetLevelData(int levelId)
	{
		if (!m_levelDataDic.ContainsKey(levelId))
		{
			return null;
		}
		return m_levelDataDic.get_Item(levelId);
	}

	public bool IsLevelPass(int levelId)
	{
		if (m_levelDataDic.ContainsKey(levelId))
		{
			return true;
		}
		return false;
	}

	public int GetCurLevelStarNum(int levelId)
	{
		if (!m_levelDataDic.ContainsKey(levelId))
		{
			return 0;
		}
		return GetLevelModel(levelId) switch
		{
			RepeatEventLevelMode.Normal => m_levelDataDic.get_Item(levelId).normalStar, 
			RepeatEventLevelMode.Hard => m_levelDataDic.get_Item(levelId).hardStar, 
			_ => 0, 
		};
	}

	public int GetLevelStarNumByMode(int levelId, RepeatEventLevelMode model)
	{
		if (!m_levelDataDic.ContainsKey(levelId))
		{
			return 0;
		}
		return model switch
		{
			RepeatEventLevelMode.Normal => m_levelDataDic.get_Item(levelId).normalStar, 
			RepeatEventLevelMode.Hard => m_levelDataDic.get_Item(levelId).hardStar, 
			_ => 0, 
		};
	}

	public int GetLevelStarNum(int levelId)
	{
		if (!m_levelDataDic.ContainsKey(levelId))
		{
			return 0;
		}
		GameActReDungeonLevelData gameActReDungeonLevelData = m_levelDataDic.get_Item(levelId);
		int num = gameActReDungeonLevelData.normalStar;
		if (gameActReDungeonLevelData.hardStar > num)
		{
			num = gameActReDungeonLevelData.hardStar;
		}
		return num;
	}

	public int GetLevelStarCount(int levelId)
	{
		int levelStarNum = GetLevelStarNum(levelId);
		if (levelStarNum <= 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			int num2 = 1 << i;
			if ((num2 & levelStarNum) == num2)
			{
				num++;
			}
		}
		return num;
	}

	public int GetLevelStarCountByModel(int levelId, RepeatEventLevelMode model)
	{
		int levelStarNumByMode = GetLevelStarNumByMode(levelId, model);
		if (levelStarNumByMode <= 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			int num2 = 1 << i;
			if ((num2 & levelStarNumByMode) == num2)
			{
				num++;
			}
		}
		return num;
	}

	public int GetLevelPassTime(int levelId)
	{
		if (!m_levelDataDic.ContainsKey(levelId))
		{
			return 0;
		}
		GameActReDungeonLevelData gameActReDungeonLevelData = m_levelDataDic.get_Item(levelId);
		int num = gameActReDungeonLevelData.normalPassTime;
		if (gameActReDungeonLevelData.hardPassTime > num)
		{
			num = gameActReDungeonLevelData.hardPassTime;
		}
		return num;
	}

	public int GetExtraDropNum()
	{
		if (m_extraDropNumTime > 0 && !TimeUtility.IsSameBusinessDay(TimeUtility.TimestampToDateTime(m_extraDropNumTime), TimeUtility.TimestampToDateTime(TimeUtility.NowServer)))
		{
			return 0;
		}
		return m_extraDropNum;
	}

	public int GetExtraDropNumMax()
	{
		return TDGameTable.QueryInt(ConstType.REPEAT_EVENT_EXTRA_DAILY_MAX);
	}

	public int GetLastExtraDropNum()
	{
		int extraDropNumMax = GetExtraDropNumMax();
		if (extraDropNumMax <= 0)
		{
			return 0;
		}
		return Math.Max(extraDropNumMax - GetExtraDropNum(), 0);
	}

	public RepeatEventLevelMode GetLevelModel(int levelId)
	{
		if (IsLevelPass(levelId))
		{
			TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(levelId);
			if (data.isHardOpen == 1 && data.hardDungeonId > 0)
			{
				int localIntVal = GameUtil.GetLocalIntVal($"ACT_REPEAT_LEVEL_MODEL_{m_repeatEventId}_{levelId}");
				if (localIntVal > 0)
				{
					return (RepeatEventLevelMode)localIntVal;
				}
			}
		}
		return RepeatEventLevelMode.Normal;
	}

	public int GetLevelDungeonId(int levelId)
	{
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(levelId);
		if (GetLevelModel(levelId) == RepeatEventLevelMode.Hard)
		{
			return data.hardDungeonId;
		}
		return data.normalDungeonId;
	}

	public void SetLevelModel(int levelId, RepeatEventLevelMode model)
	{
		GameUtil.SetLocalValue($"ACT_REPEAT_LEVEL_MODEL_{m_repeatEventId}_{levelId}", (int)model);
		VarList varList = VarList.Get();
		varList.AddInt(levelId);
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().Dispatch(EGameActReDungeonStoreEvent.refreshLevelModel, varList);
	}

	public int GetLevelFightNum(int levelId)
	{
		if (!m_levelDataDic.ContainsKey(levelId))
		{
			return 0;
		}
		return m_levelDataDic.get_Item(levelId).fightNum;
	}

	public int GetCurChallengeLevelId()
	{
		return m_curChallengeLevelId;
	}

	public bool IsCurChallengeLevelPass()
	{
		return m_curChallengeLevelIsPass;
	}

	public void OpenLevelUnlockMsg(int levelId)
	{
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(levelId);
		TDRepeatEventLevel data2 = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(data.preLevel);
		string data3 = string.Empty;
		if (data.preLevelDiff == 1)
		{
			data3 = string.Format(TDWordsTable.GetValue("notice_repeat_event_level_lock"), data2.normalName.value);
		}
		else if (data.preLevelDiff == 2)
		{
			data3 = string.Format(TDWordsTable.GetValue("notice_repeat_event_level_lock"), data2.hardName.value);
		}
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", data3);
	}

	public bool IsLevelFirstPassRewardFetched(int levelId)
	{
		if (m_levelDataDic.ContainsKey(levelId))
		{
			return m_levelDataDic.get_Item(levelId).isFirstPassRewardFetched;
		}
		return false;
	}

	public bool IsLevelFreeStaminaFetched(int levelId, RepeatEventLevelMode model)
	{
		if (m_levelDataDic.ContainsKey(levelId))
		{
			if (model == RepeatEventLevelMode.Normal)
			{
				return m_levelDataDic.get_Item(levelId).isNormalFreeStaminaUsed;
			}
			return m_levelDataDic.get_Item(levelId).isHardFreeStaminaUsed;
		}
		return false;
	}

	public override void Initialize()
	{
		m_chapterDtaList = new List<GameActReDungeonChapterData>(4);
		m_levelDataDic = new Dictionary<int, GameActReDungeonLevelData>();
		RuntimeDebugActionHelper.RegisterInput("GM Tools", "复刷中活显示章节索引", (string input) =>
		{
			int curChangeIndex = (int.TryParse(input, out curChangeIndex) ? curChangeIndex : 0);
			SetCurChangeIndex(curChangeIndex);
		});
		NetManager.AddListener<GetRankDetailRsp>(CSProtoIDType.CSProtoGetRankDetailNtf, OnGetRankDetailNtf);
		NetManager.AddListener<GetRankListRsp>(CSProtoIDType.CSProtoGetRankListNtf, OnGetRankListNtf);
		NetManager.AddListener<SCRepeatEventTaskSync>(CSProtoIDType.CSProtoRepeatEventTaskSync, SyncRepeatEventTaskSync);
		NetManager.AddListener<SCRepeatEventTaskSync>(CSProtoIDType.CSProtoRepeatEventTaskModify, SyncRepeatEventTaskModify);
		NetManager.AddListener<Rewards>(CSProtoIDType.CSProtoRepeatEventGetTaskReward, SyncRepeatEventGetTaskReward);
		m_curChallengeLevelId = PlayerPrefsUtility.GetInt("ACT_REPEAT_CHALLENGE_LEVEL");
	}

	public void InitActivityData(int eventId)
	{
		m_repeatEventId = eventId;
		TDRepeatEventActivity data = TDBaseTable<TDRepeatEventActivityTable, TDRepeatEventActivity, int>.GetData(m_repeatEventId);
		m_chapterGroupId = data.chapterGroup;
		m_taskGroupId = data.taskGroup;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<TDRepeatEventChapter> list = new List<TDRepeatEventChapter>(4);
		foreach (KeyValuePair<int, TDRepeatEventChapter> item2 in TDBaseTable<TDRepeatEventChapterTable, TDRepeatEventChapter, int>.GetInstance())
		{
			if (item2.Value.group == m_chapterGroupId)
			{
				list.Add(item2.Value);
				if (!dictionary.ContainsKey(item2.Value.levelGroup))
				{
					dictionary.Add(item2.Value.levelGroup, item2.Value.id);
				}
			}
		}
		Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, TDRepeatEventLevel> item3 in TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance())
		{
			TDRepeatEventLevel value = item3.Value;
			if (dictionary.ContainsKey(value.group))
			{
				int key = dictionary.get_Item(value.group);
				List<int> list2;
				if (dictionary2.ContainsKey(key))
				{
					list2 = dictionary2.get_Item(key);
				}
				else
				{
					list2 = new List<int>(6);
					dictionary2.Add(key, list2);
				}
				list2.Add(item3.Value.id);
			}
		}
		m_chapterDtaList.Clear();
		for (int i = 0; i < 4; i++)
		{
			GameActReDungeonChapterData item = default;
			if (i < list.Count)
			{
				TDRepeatEventChapter tDRepeatEventChapter = list.get_Item(i);
				item.id = tDRepeatEventChapter.id;
				item.levelGroupId = tDRepeatEventChapter.levelGroup;
				item.levelIds = dictionary2.get_Item(item.id);
			}
			else
			{
				item.id = 0;
			}
			m_chapterDtaList.Add(item);
		}
		if (!isInit)
		{
			RegisterReddot();
			if (AzurWorld.playerMgr != null)
			{
				AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshDayChange, OnDayChange);
			}
		}
		isInit = true;
	}

	public void SetCurChallenge(int challengeLevelId)
	{
		m_curChallengeLevelId = challengeLevelId;
		m_curChallengeLevelIsPass = IsLevelPass(challengeLevelId);
		PlayerPrefsUtility.SetInt("ACT_REPEAT_CHALLENGE_LEVEL", challengeLevelId);
	}

	private void OnDayChange(EPlayerEvent id, VarList args)
	{
		if (m_levelDataDic != null)
		{
			foreach (KeyValuePair<int, GameActReDungeonLevelData> item in m_levelDataDic)
			{
				item.Value.OnChangeDay();
			}
		}
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().Dispatch(EGameActReDungeonStoreEvent.refreshLevelData);
	}

	public void ClearCurChallenge()
	{
		m_curChallengeLevelId = 0;
		m_curChallengeLevelIsPass = false;
	}

	public override void Clear()
	{
		m_chapterDtaList.Clear();
		foreach (KeyValuePair<int, GameActReDungeonLevelData> item in m_levelDataDic)
		{
			ClassManager.Free(item.Value);
		}
		m_levelDataDic.Clear();
		ClearRandDatas();
		ClearCommonRewards();
		NetManager.RemoveListener<GetRankDetailRsp>(CSProtoIDType.CSProtoGetRankDetailNtf, OnGetRankDetailNtf);
		NetManager.RemoveListener<GetRankListRsp>(CSProtoIDType.CSProtoGetRankListNtf, OnGetRankListNtf);
		NetManager.RemoveListener<SCRepeatEventTaskSync>(CSProtoIDType.CSProtoRepeatEventTaskSync, SyncRepeatEventTaskSync);
		NetManager.RemoveListener<SCRepeatEventTaskSync>(CSProtoIDType.CSProtoRepeatEventTaskModify, SyncRepeatEventTaskModify);
		NetManager.RemoveListener<Rewards>(CSProtoIDType.CSProtoRepeatEventGetTaskReward, SyncRepeatEventGetTaskReward);
		if (AzurWorld.playerMgr != null)
		{
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshDayChange, OnDayChange);
		}
		ClearCurChallenge();
		UnRegisterReddot();
		isInit = false;
	}

	public void RegisterReddot()
	{
		if (AzurWorld.RedDotMgr != null)
		{
			AzurWorld.RedDotMgr.RegistRedDot("GameAct_RepeatEventTaskReward", null, IsHaveTaskReward);
		}
	}

	public void UnRegisterReddot()
	{
		if (AzurWorld.RedDotMgr != null)
		{
			AzurWorld.RedDotMgr.UnRegistRedDot("GameAct_RepeatEventTaskReward");
		}
	}

	public void SetCurChangeIndex(int changeIndex)
	{
		m_curChangeIndex = changeIndex;
	}

	public int GetCurChangeIndex()
	{
		return m_curChangeIndex;
	}

	public void SetReqDataTime(int level, double time)
	{
		m_levelReqTimeDic.set_Item(level, time);
	}

	public double GetReqDataTime(int level)
	{
		if (m_levelReqTimeDic.TryGetValue(level, out var value))
		{
			return value;
		}
		return 0.0;
	}

	public List<GameActRankData> GetRandDataList(int level)
	{
		if (m_levelRandListDic.TryGetValue(level, out var value))
		{
			return value;
		}
		return null;
	}

	public int GetSelfRandNum(int level)
	{
		if (m_levelSelfRankDic.TryGetValue(level, out var value))
		{
			return value;
		}
		return -1;
	}

	public void ClearRandDatas()
	{
		foreach (KeyValuePair<int, List<GameActRankData>> item in m_levelRandListDic)
		{
			item.Value.Clear();
		}
		m_levelRandListDic.Clear();
		m_levelSelfRankDic.Clear();
		m_levelReqTimeDic.Clear();
		ClearPlayerDatas();
	}

	public void ReqRankPlayerInfoData(uint playerId)
	{
		if (!reqPlayerInfoDataDict.ContainsKey(playerId))
		{
			reqPlayerInfoDataDict.set_Item(playerId, (byte)1);
			reqPlayerInfoList.Add(playerId);
		}
	}

	public void CheckReqRankPlayerInfoDatas()
	{
		if (reqPlayerInfoList.Count > 0 && !isRankPlayerInfoRequesting && TimeUtility.Now >= nextRankPlayerInfoReqTime)
		{
			int count = Math.Min(50, reqPlayerInfoList.Count);
			List<uint> range = reqPlayerInfoList.GetRange(0, count);
			reqPlayerInfoList.RemoveRange(0, count);
			AzurWorld.IntegrateMgr.FriendModule.ReqPlayersInfoByType(range, EReqPlayerBaseInfoSource.RankListPlayerInfo);
			isRankPlayerInfoRequesting = true;
		}
	}

	public void OnReqRankPlayerInfoDataResponse(VarList varList)
	{
		if (!isRankPlayerInfoRequesting)
		{
			return;
		}
		string reqKeyByEType = AzurWorld.IntegrateMgr.FriendModule.GetReqKeyByEType(EReqPlayerBaseInfoSource.RankListPlayerInfo);
		for (int i = 0; i < varList.count; i++)
		{
			if (varList.GetString(i) == reqKeyByEType)
			{
				isRankPlayerInfoRequesting = false;
				nextRankPlayerInfoReqTime = TimeUtility.Now + 1.0;
				break;
			}
		}
	}

	public void UpdateRankPlayerDatas()
	{
		foreach (KeyValuePair<uint, PlayerInfoData> item in StoreManager.GetStore<FriendStore>().GetPlayerInfoDataDict())
		{
			playerInfoDataDict.set_Item(item.Key, item.Value);
		}
	}

	public PlayerInfoData GetPlayerBaseInfo(int playerId)
	{
		if (playerId == AzurWorld.playerMgr.myPlayerId)
		{
			return AzurWorld.playerMgr.myPlayerData.baseInfoData;
		}
		if (playerInfoDataDict.TryGetValue((uint)playerId, out var value))
		{
			return value;
		}
		return null;
	}

	public void ClearPlayerDatas()
	{
		playerInfoDataDict.Clear();
		reqPlayerInfoDataDict.Clear();
		reqPlayerInfoList.Clear();
		nextRankPlayerInfoReqTime = 0.0;
		isRankPlayerInfoRequesting = false;
	}

	public GameActTaskData GetTaskData(int taskId)
	{
		if (m_taskDic.TryGetValue(taskId, out var value))
		{
			return value;
		}
		return default;
	}

	public EGameActTaskState GetTaskState(int taskId)
	{
		if (m_taskDic.TryGetValue(taskId, out var value))
		{
			return value.state;
		}
		return EGameActTaskState.Active;
	}

	public int GetTaskProcess(int taskId)
	{
		if (m_taskDic.TryGetValue(taskId, out var value))
		{
			return value.process;
		}
		return 0;
	}

	public bool IsHaveTaskReward(RedDotNode node)
	{
		int eventId = GetEventId();
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		foreach (KeyValuePair<int, TDGameEventsReward> item in TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance())
		{
			if (item.Value.groupId == eventId && store.GetTaskState(item.Value.id) == EGameActTaskState.Finish)
			{
				return true;
			}
		}
		return false;
	}
}
