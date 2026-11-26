using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public class GlobalData
{
	private const int XiaoyuEventsRewardGroup = 6000101;

	private const int XiaoyuEventsRewardGroupPT = 6000102;

	private const int XiaoyuSoulRewardGroup = 6000103;

	private const int QiandaiEventsRewardGroup = 6000201;

	private const int QiandaiEventsRewardGroupPT = 6000202;

	private const int QiandaiSoulRewardGroup = 6000203;

	private int _endlessTrailId;

	public bool shouldShowTrialRank = true;

	public float highestGlobalRank = 0.12f;

	private int _curSelectionID = 60001;

	private Dictionary<int, int> _trialDungeonDic = new Dictionary<int, int>();

	private Dictionary<int, ActivityRewardState> _soulRewards = new Dictionary<int, ActivityRewardState>();

	private Dictionary<int, Dictionary<int, ActivityRewardState>> _eventRewards = new Dictionary<int, Dictionary<int, ActivityRewardState>>();

	private readonly Dictionary<int, Dictionary<int, ActivityRewardState>> _currentEventRewards = new Dictionary<int, Dictionary<int, ActivityRewardState>>();

	private readonly Dictionary<int, ScenarioActivityData> _activityDatas = new Dictionary<int, ScenarioActivityData>();

	public Dictionary<int, ActivityConf> ActivityConfs = new Dictionary<int, ActivityConf>();

	private readonly Dictionary<int, string> _reddotNamesByRewardGroup = new Dictionary<int, string>();

	private readonly Dictionary<int, string> _soulReddotNamesByActivity = new Dictionary<int, string>();

	[Obsolete("当前局外选中页签用CurSelectionID，ActivityId仅暂留避免3.5合并成功编译报错")]
	public int ActivityId => CurSelectionID;

	public int CurrencyId
	{
		get
		{
			if (CurSelectionID == 60002)
			{
				return 2;
			}
			MJLog.LogError("這個活動沒有貨幣{0}", CurSelectionID);
			return 0;
		}
	}

	public int EventsRewardGroup => GetEventsRewardGroup(CurSelectionID);

	public int EventsRewardGroupPT => GetEventsRewardGroupPT(CurSelectionID);

	public int SoulRewardGroup => GetSoulRewardGroup(CurSelectionID);

	public int GetMaxSaveNum
	{
		get
		{
			if (TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(CurSelectionID) == null)
			{
				return 4;
			}
			return TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(CurSelectionID).maxArchiveCount;
		}
	}

	public int CurSelectionID
	{
		get
		{
			return _curSelectionID;
		}
		set
		{
			if (_curSelectionID != value)
			{
				_curSelectionID = value;
				AzurWorld.scenarioManager?.DispatchEvent(EScenarioEvent.CVActivitySelectionChanged, VarList.Get() < value);
			}
		}
	}

	public bool IsContinue
	{
		get
		{
			if (TryGetStartingId(CurSelectionID, out var startingId))
			{
				return startingId > 0;
			}
			return false;
		}
	}

	public IReadOnlyDictionary<int, ActivityRewardState> SoulRewards => _soulRewards;

	public IReadOnlyDictionary<int, ScenarioActivityData> ActivityDatas => _activityDatas;

	public IReadOnlyDictionary<int, Dictionary<int, ActivityRewardState>> EventRewards
	{
		get
		{
			_currentEventRewards.Clear();
			if (_eventRewards.TryGetValue(EventsRewardGroup, out var value))
			{
				_currentEventRewards.set_Item(EventsRewardGroup, value);
			}
			if (_eventRewards.TryGetValue(EventsRewardGroupPT, out var value2))
			{
				_currentEventRewards.set_Item(EventsRewardGroupPT, value2);
			}
			return _currentEventRewards;
		}
	}

	public int GetEventsRewardGroup(int activityId)
	{
		if (activityId != 60002)
		{
			return 6000101;
		}
		return 6000201;
	}

	public int GetEventsRewardGroupPT(int activityId)
	{
		if (activityId != 60002)
		{
			return 6000102;
		}
		return 6000202;
	}

	public int GetSoulRewardGroup(int activityId)
	{
		if (activityId != 60002)
		{
			return 6000103;
		}
		return 6000203;
	}

	public void UpdateActivityConf(ActivityConf conf)
	{
		if (conf != null)
		{
			ActivityConfs.set_Item((int)conf.activityId, conf);
		}
	}

	public ActivityConf GetActivityConf(int activityId)
	{
		return ActivityConfs.GetValueOrDefault(activityId);
	}

	public void SyncCondAccumData(int activityId, GrowUpCondAccumData data)
	{
		ScenarioAccumCondData condAccumData = GetOrCreateActivityData(activityId).CondAccumData;
		condAccumData.Clear();
		if (data == null)
		{
			return;
		}
		foreach (GrowUpCondKV trainCount in data.trainCounts)
		{
			if (trainCount != null)
			{
				condAccumData.TrainCounts.set_Item((int)trainCount.key, (int)trainCount.value);
			}
		}
		condAccumData.RestCount = (int)data.restCount;
		condAccumData.EventStepCount = (int)data.eventStepCount;
		condAccumData.TrainStamina = (int)data.trainStamina;
		foreach (GrowUpCondKV eventMoney in data.eventMoneys)
		{
			if (eventMoney != null)
			{
				condAccumData.EventMoneys.set_Item((EScenarioMoneyObtainType)eventMoney.key, (int)eventMoney.value);
			}
		}
	}

	public int GetTrainCount(int activityId, int trainType)
	{
		if (!_activityDatas.TryGetValue(activityId, out var value))
		{
			MJLog.LogError("无法找到活动编号{0}的活动数据", activityId);
			return 0;
		}
		int num = 0;
		if (trainType == 0)
		{
			foreach (var (_, num4) in value.CondAccumData.TrainCounts)
			{
				num += num4;
			}
		}
		else
		{
			num = value.CondAccumData.TrainCounts.GetValueOrDefault(trainType);
		}
		return num;
	}

	public int GetRestCount(int activityId)
	{
		if (!_activityDatas.TryGetValue(activityId, out var value))
		{
			return 0;
		}
		return value.CondAccumData.RestCount;
	}

	public int GetEventStepCount(int activityId)
	{
		if (!_activityDatas.TryGetValue(activityId, out var value))
		{
			return 0;
		}
		return value.CondAccumData.EventStepCount;
	}

	public int GetTrainStamina(int activityId)
	{
		if (!_activityDatas.TryGetValue(activityId, out var value))
		{
			return 0;
		}
		return value.CondAccumData.TrainStamina;
	}

	public int GetTotalMoneyObtained(int activityId, EScenarioMoneyObtainType obtainWay = EScenarioMoneyObtainType.All)
	{
		if (!_activityDatas.TryGetValue(activityId, out var value))
		{
			return 0;
		}
		if (obtainWay != EScenarioMoneyObtainType.All)
		{
			return value.CondAccumData.EventMoneys.GetValueOrDefault(obtainWay);
		}
		int num = 0;
		foreach (int value2 in value.CondAccumData.EventMoneys.Values)
		{
			num += value2;
		}
		return num;
	}

	public IReadOnlyDictionary<int, EndBookSave> GetEndBookDic(int activityID)
	{
		ScenarioActivityData orCreateActivityData = GetOrCreateActivityData(activityID);
		ScenarioActivityData scenarioActivityData = orCreateActivityData;
		if (scenarioActivityData.EndBookSavesStorage == null)
		{
			scenarioActivityData.EndBookSavesStorage = new Dictionary<int, EndBookSave>();
		}
		Dictionary<int, EndBookSave> endBookSavesStorage = orCreateActivityData.EndBookSavesStorage;
		if (!orCreateActivityData.EndBookConfigInitialized)
		{
			foreach (var (num2, tDGameEventsCulEnd2) in TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance())
			{
				if (tDGameEventsCulEnd2.systemId == activityID && !endBookSavesStorage.TryGetValue(num2, out var value))
				{
					value = ClassManager.Get<EndBookSave>();
					value.InitializeAttributes(activityID);
					value.State = GrowUpEndStateType.GrowupEndInvalid;
					value.Id = num2;
					endBookSavesStorage.set_Item(num2, value);
				}
			}
			orCreateActivityData.EndBookConfigInitialized = true;
		}
		return endBookSavesStorage;
	}

	public void SyncActivityProgress(int activityId, int startingId, int curTrainStage, List<GrowUpFinalWinStartList> completedStartings)
	{
		ScenarioActivityData orCreateActivityData = GetOrCreateActivityData(activityId);
		orCreateActivityData.StartingId = startingId;
		orCreateActivityData.CurTrainStage = curTrainStage;
		orCreateActivityData.HasStartingId = true;
		orCreateActivityData.CompletedStartingsStorage = completedStartings;
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVDataStartingChange);
	}

	public void ResetActivityProgress(int activityId)
	{
		ScenarioActivityData orCreateActivityData = GetOrCreateActivityData(activityId);
		orCreateActivityData.StartingId = 0;
		orCreateActivityData.CurTrainStage = 0;
		orCreateActivityData.HasStartingId = false;
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVDataStartingChange);
	}

	public bool TryGetStartingId(int activityId, out int startingId)
	{
		if (_activityDatas.TryGetValue(activityId, out var value) && value.HasStartingId)
		{
			startingId = value.StartingId;
			return true;
		}
		startingId = 0;
		return false;
	}

	public bool TryGetTrainStage(int activityId, out int trainStage)
	{
		if (_activityDatas.TryGetValue(activityId, out var value))
		{
			trainStage = value.CurTrainStage;
			return true;
		}
		trainStage = 0;
		return false;
	}

	public bool TryGetCompletedStartings(int activityId, out IReadOnlyList<GrowUpFinalWinStartList> completedStartings)
	{
		if (_activityDatas.TryGetValue(activityId, out var value) && value.CompletedStartingsStorage != null)
		{
			completedStartings = value.CompletedStartingsStorage;
			return true;
		}
		completedStartings = null;
		return false;
	}

	public bool TryGetAssistCharacterUnlocks(int activityId, out IReadOnlyList<int> unlocks)
	{
		if (_activityDatas.TryGetValue(activityId, out var value) && value.AssistCharacterUnlocksStorage != null)
		{
			unlocks = value.AssistCharacterUnlocksStorage;
			return true;
		}
		unlocks = null;
		return false;
	}

	public bool IsAssistCharacterUnlocked(int activityId, int assistCharacterId)
	{
		if (_activityDatas.TryGetValue(activityId, out var value) && value.AssistCharacterUnlocksStorage != null)
		{
			return value.AssistCharacterUnlocksStorage.Contains(assistCharacterId);
		}
		return false;
	}

	private ScenarioActivityData GetOrCreateActivityData(int activityId)
	{
		if (!_activityDatas.TryGetValue(activityId, out var value))
		{
			value = new ScenarioActivityData();
			_activityDatas.Add(activityId, value);
		}
		return value;
	}

	public bool IsStartingComplete(int activityId, int starting)
	{
		if (!TryGetCompletedStartings(activityId, out var completedStartings))
		{
			return false;
		}
		foreach (GrowUpFinalWinStartList item in completedStartings)
		{
			if (item.startingId == starting)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsStartingEnd(int activityId, int starting)
	{
		if (!TryGetCompletedStartings(activityId, out var completedStartings))
		{
			return false;
		}
		foreach (GrowUpFinalWinStartList item in completedStartings)
		{
			if (item.startingId == starting)
			{
				return item.finishEnds.Length != 0;
			}
		}
		return false;
	}

	public EndBookSave GetHighestEnding(int activityId)
	{
		EndBookSave endBookSave = null;
		foreach (KeyValuePair<int, EndBookSave> item in GetEndBookDic(activityId))
		{
			if (endBookSave == null || item.Value.HistoryTopRating > endBookSave.HistoryTopRating)
			{
				endBookSave = item.Value;
			}
		}
		return endBookSave;
	}

	public EndBookSave GetEndBookData(int activityId, int endingID)
	{
		if (!GetEndBookDic(activityId).TryGetValue(endingID, out var value))
		{
			return null;
		}
		return value;
	}

	public int GetEndBookNum(int activityId, GrowUpEndStateType stateType)
	{
		IReadOnlyDictionary<int, EndBookSave> endBookDic = GetEndBookDic(activityId);
		int num = 0;
		foreach (KeyValuePair<int, EndBookSave> item in endBookDic)
		{
			if (item.Value.State == stateType)
			{
				num++;
			}
		}
		return num;
	}

	public int GetEndBookCptNum(int activityId)
	{
		return GetEndBookNum(activityId, GrowUpEndStateType.GrowupEndComplete);
	}

	public GlobalData()
	{
		InitData_HistoryTrialInfo();
		InitData_Rewards();
	}

	private void InitData_HistoryTrialInfo()
	{
		_trialDungeonDic = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDGameEventsCulTrial> item in TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance())
		{
			_trialDungeonDic.set_Item(item.Value.dungeonId, item.Key);
		}
	}

	private void InitData_Rewards()
	{
		if (_soulRewards == null)
		{
			_soulRewards = new Dictionary<int, ActivityRewardState>();
		}
		if (_eventRewards == null)
		{
			_eventRewards = new Dictionary<int, Dictionary<int, ActivityRewardState>>();
		}
		_soulRewards.Clear();
		_eventRewards.Clear();
		foreach (KeyValuePair<int, TDGameEventsReward> item in TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance())
		{
			TDGameEventsReward value = item.Value;
			if (!(value != null))
			{
				continue;
			}
			if (IsSoulRewardGroup(value.showType))
			{
				_soulRewards.set_Item(item.Key, ActivityRewardState.ArsNone);
			}
			else if (IsEventRewardGroup(value.showType))
			{
				if (!_eventRewards.TryGetValue(value.showType, out var value2))
				{
					value2 = new Dictionary<int, ActivityRewardState>();
					_eventRewards.set_Item(value.showType, value2);
				}
				value2.set_Item(item.Key, ActivityRewardState.ArsNone);
			}
		}
		InitRedDot();
	}

	private static bool IsSoulRewardGroup(int groupId)
	{
		if (groupId != 6000103)
		{
			return groupId == 6000203;
		}
		return true;
	}

	private static bool IsEventRewardGroup(int groupId)
	{
		if (groupId != 6000101 && groupId != 6000102 && groupId != 6000201)
		{
			return groupId == 6000202;
		}
		return true;
	}

	private void InitRedDot()
	{
		RegisterScenarioActivityRedDot(60001);
		RegisterScenarioActivityRedDot(60002);
	}

	private void RegisterScenarioActivityRedDot(int activityId)
	{
		string id = $"ScenarioQuestReward_{activityId}";
		RedDotNode parentNode = AzurWorld.RedDotMgr.RegistRedDot(id);
		string text = $"ScenarioSoulReward_{activityId}";
		_soulReddotNamesByActivity.set_Item(activityId, text);
		AzurWorld.RedDotMgr.RegistRedDot(text, (RedDotNode node) => CheckScenarioSoulRewardRed(activityId));
		RegisterScenarioRewardGroupRedDot(parentNode, GetEventsRewardGroup(activityId));
		RegisterScenarioRewardGroupRedDot(parentNode, GetEventsRewardGroupPT(activityId));
	}

	private void RegisterScenarioRewardGroupRedDot(RedDotNode parentNode, int groupId)
	{
		string text = $"ScenarioQuestRewardTab_{groupId}";
		_reddotNamesByRewardGroup.set_Item(groupId, text);
		AzurWorld.RedDotMgr.RegistRedDot(text, parentNode, (RedDotNode node) => CheckScenarioRewardGroup(groupId));
	}

	private bool CheckScenarioRewardGroup(int groupId)
	{
		if (_eventRewards.TryGetValue(groupId, out var value))
		{
			foreach (KeyValuePair<int, ActivityRewardState> item in value)
			{
				if (item.Value == ActivityRewardState.ArsFinish)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckScenarioSoulRewardRed(int activityId)
	{
		int soulRewardGroup = GetSoulRewardGroup(activityId);
		foreach (var (key, activityRewardState2) in _soulRewards)
		{
			if (activityRewardState2 == ActivityRewardState.ArsFinish)
			{
				TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(key);
				if (data != null && data.showType == soulRewardGroup)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void OnSyncReward(List<ActivityReward> rewards)
	{
		foreach (ActivityReward reward in rewards)
		{
			int id = (int)reward.id;
			if (_soulRewards.ContainsKey(id))
			{
				_soulRewards.set_Item(id, reward.state);
				continue;
			}
			TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(id);
			if (data != null && _eventRewards.TryGetValue(data.showType, out var value) && value.ContainsKey(id))
			{
				value.set_Item(id, reward.state);
			}
		}
		AzurWorld.scenarioManager.Dispatch(EScenarioEvent.CVRewardDataChange);
		foreach (string value2 in _reddotNamesByRewardGroup.Values)
		{
			AzurWorld.RedDotMgr.MarkDirty(value2);
		}
		foreach (string value3 in _soulReddotNamesByActivity.Values)
		{
			AzurWorld.RedDotMgr.MarkDirty(value3);
		}
	}

	public int GetExcultivationLevel(int activityID, int type)
	{
		if (_activityDatas.TryGetValue(activityID, out var value) && value.ExcultivationLevelsStorage != null && value.ExcultivationLevelsStorage.TryGetValue(type, out var value2))
		{
			return value2;
		}
		return 1;
	}

	public void OnSyncAssistHeroData(List<GrowUpExcultivation> data)
	{
		if (data == null)
		{
			return;
		}
		foreach (GrowUpExcultivation datum in data)
		{
			if (datum == null || datum.datas == null || datum.datas.Count == 0)
			{
				continue;
			}
			int activityId = (int)datum.activityId;
			ScenarioActivityData orCreateActivityData = GetOrCreateActivityData(activityId);
			ScenarioActivityData scenarioActivityData = orCreateActivityData;
			if (scenarioActivityData.ExcultivationLevelsStorage == null)
			{
				scenarioActivityData.ExcultivationLevelsStorage = new Dictionary<int, int>();
			}
			foreach (GrowUpExcultivationData data2 in datum.datas)
			{
				orCreateActivityData.ExcultivationLevelsStorage.set_Item((int)data2.type, (int)data2.level);
			}
		}
		AzurWorld.scenarioManager.Dispatch(EScenarioEvent.ScenarioAssistHeroGrowUp);
	}

	public void OnSyncGrowupExcultivationAssistCharData(SyncGrowupExcultivationAssistCharData ntf)
	{
		if (ntf == null)
		{
			return;
		}
		ScenarioActivityData orCreateActivityData;
		ScenarioActivityData scenarioActivityData = (orCreateActivityData = GetOrCreateActivityData((int)ntf.activityId));
		if (orCreateActivityData.AssistCharacterUnlocksStorage == null)
		{
			orCreateActivityData.AssistCharacterUnlocksStorage = new List<int>();
		}
		List<int> assistCharacterUnlocksStorage = scenarioActivityData.AssistCharacterUnlocksStorage;
		assistCharacterUnlocksStorage.Clear();
		if (ntf.excultivationAssistChars != null)
		{
			uint[] excultivationAssistChars = ntf.excultivationAssistChars;
			for (int i = 0; i < excultivationAssistChars.Length; i++)
			{
				int item = (int)excultivationAssistChars[i];
				assistCharacterUnlocksStorage.Add(item);
			}
		}
	}

	public void OnEndDataSync(SCActivityGrowUpEndQueryRsp data)
	{
		uint activityId = data.activityId;
		List<GrowUpEnd> endDatas = data.endDatas;
		OnGrowupEndDataSync((int)activityId, endDatas);
	}

	public void OnGrowupEndDataSync(int activityId, IList<GrowUpEnd> ends)
	{
		ScenarioActivityData orCreateActivityData = GetOrCreateActivityData(activityId);
		ScenarioActivityData scenarioActivityData = orCreateActivityData;
		if (scenarioActivityData.EndBookSavesStorage == null)
		{
			scenarioActivityData.EndBookSavesStorage = new Dictionary<int, EndBookSave>();
		}
		Dictionary<int, EndBookSave> endBookSavesStorage = orCreateActivityData.EndBookSavesStorage;
		foreach (EndBookSave value in endBookSavesStorage.Values)
		{
			ClassManager.Free(value);
		}
		endBookSavesStorage.Clear();
		orCreateActivityData.EndBookConfigInitialized = false;
		if (ends == null || ends.Count == 0)
		{
			return;
		}
		for (int i = 0; i < ends.Count; i++)
		{
			GrowUpEnd growUpEnd = ends.get_Item(i);
			if (growUpEnd != null)
			{
				EndBookSave endBookSave = ClassManager.Get<EndBookSave>();
				endBookSave.InitializeAttributes(activityId);
				RebuildGrowupEndSave(endBookSave, growUpEnd);
				endBookSavesStorage.set_Item(endBookSave.Id, endBookSave);
			}
		}
	}

	private void RebuildGrowupEndSave(EndBookSave dst, GrowUpEnd src)
	{
		dst.Id = (int)src.id;
		dst.State = (GrowUpEndStateType)src.state;
		dst.HistoryTopRating = src.historyTopRating;
		if (src.creditCard != null)
		{
			int curMoney = (int)src.creditCard.curMoney;
			int num = -1 * (int)src.creditCard.curLiability;
			dst.Currency = ((curMoney == 0) ? num : curMoney);
		}
		List<GrowUpTrainAssistCharData> chrs = src.chrs;
		if (chrs != null && chrs.Count > 0)
		{
			if (dst.Chars.Capacity < chrs.Count)
			{
				dst.Chars.Capacity = chrs.Count;
			}
			for (int i = 0; i < chrs.Count; i++)
			{
				GrowUpTrainAssistCharData growUpTrainAssistCharData = chrs.get_Item(i);
				if (growUpTrainAssistCharData != null)
				{
					CulAssistCharData item = default;
					item.MergeFrom(growUpTrainAssistCharData);
					dst.Chars.Add(item);
				}
			}
		}
		List<GrowUpTrainAttr> attrs = src.attrs;
		if (attrs != null && attrs.Count > 0)
		{
			for (int j = 0; j < attrs.Count; j++)
			{
				GrowUpTrainAttr growUpTrainAttr = attrs.get_Item(j);
				if (growUpTrainAttr != null)
				{
					int attrId = (int)growUpTrainAttr.attrId;
					dst.AttrDic.set_Item(attrId, (int)growUpTrainAttr.attrValue);
				}
			}
		}
		List<GrowUpTrailData> trails = src.trails;
		if (trails == null || trails.Count <= 0)
		{
			return;
		}
		for (int k = 0; k < trails.Count; k++)
		{
			GrowUpTrailData growUpTrailData = trails.get_Item(k);
			if (growUpTrailData != null)
			{
				dst.TrialInfos.Add(new TrialInfo
				{
					trialId = (int)growUpTrailData.trailId,
					star = (int)growUpTrailData.star,
					score = (int)growUpTrailData.score
				});
			}
		}
	}
}
