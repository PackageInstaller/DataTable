using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public class RuntimeData
{
	private const int _maxStage = 3;

	private int _curActivityID;

	private Dictionary<int, GrowUpStatus> _growUpStatus = new Dictionary<int, GrowUpStatus>();

	private int _trialConfigActivityId;

	private int _trialConfigStartId;

	private int _trialConfigDifficult;

	private Dictionary<int, TrialInfo> _trialInfos = new Dictionary<int, TrialInfo>();

	private Dictionary<int, GrowUp> growUpDatas = new Dictionary<int, GrowUp>();

	public int RoleID;

	public int[] attributeKeys;

	public Dictionary<int, int> attributeValue = new Dictionary<int, int>();

	public Dictionary<GrowupAttrChangeType, Dictionary<int, int>> attributeChanged = new Dictionary<GrowupAttrChangeType, Dictionary<int, int>>();

	public Dictionary<GrowupAttrChangeType, int> currencyChanged = new Dictionary<GrowupAttrChangeType, int>();

	public Dictionary<int, CulAssistCharData> assistCharData = new Dictionary<int, CulAssistCharData>();

	public Dictionary<int, int> trainOptionLV = new Dictionary<int, int>();

	public Dictionary<int, uint[]> trainOptionAssits = new Dictionary<int, uint[]>();

	public List<int> statusBuffList = new List<int>();

	public List<uint> eventFinishList = new List<uint>();

	public List<GrowUpEventData> eventList = new List<GrowUpEventData>();

	public DayStartSnapshot DayStartSnapshot = new DayStartSnapshot();

	public SkillTreeData skillTree = new SkillTreeData();

	public GrowUpShopData growUpShopData = new GrowUpShopData();

	public Queue<int> storyPending = new Queue<int>();

	public readonly List<CreditCardBillInfo> CreditCardBills = new List<CreditCardBillInfo>();

	public readonly List<CreditCardHistoryInfo> CreditCardHistories = new List<CreditCardHistoryInfo>();

	public int ExpeditionMax;

	public int StaminaMax = 100;

	private int _stamina;

	private readonly Dictionary<int, ActivityConf> _timeInfos = new Dictionary<int, ActivityConf>();

	public int ActivityID
	{
		get
		{
			return _curActivityID;
		}
		set
		{
			if (_curActivityID != value)
			{
				if (value == 0)
				{
					ResetData();
					_curActivityID = value;
				}
				else
				{
					_curActivityID = value;
					ResetData();
				}
				AzurWorld.scenarioManager?.DispatchEvent(EScenarioEvent.CVActivityIdChanged, VarList.Get() < value);
			}
		}
	}

	public RuntimeCondData CondData { get; } = new RuntimeCondData();

	public int TravalCount => (int)growUpDatas.get_Item(ActivityID).curCostExpeditionCount;

	public int Stamina
	{
		get
		{
			return _stamina;
		}
		private set
		{
			if (_stamina != value)
			{
				_stamina = value;
				AzurWorld.scenarioManager?.DispatchEvent(EScenarioEvent.CVStaminaChanged);
			}
		}
	}

	public bool IsTouchedHead { get; private set; }

	public int CurStage { get; private set; }

	public int CurTrainStage { get; private set; }

	public int CurTrialStage { get; private set; }

	public int ActionDoCount { get; private set; }

	public int MoodLevel { get; private set; }

	public int RealTimeScore { get; private set; }

	public int LeftDay { get; private set; }

	public ulong FinalScore { get; private set; }

	public int LastTrialID { get; private set; }

	public bool CanGoSweep => GetCanSweep();

	public int Difficult { get; private set; }

	public int Currency { get; private set; }

	public int CurrencyChanged { get; private set; }

	public ActivitymoneyType CurrencySource { get; private set; }

	public int TotalLoanMoney { get; private set; }

	public int StartId { get; private set; }

	public int DataId => GetSelectedDataID();

	public bool IsLastTrialDay => CurTrialStage == 3;

	public bool PlayDone => CurTrialStage > 3;

	public int MaxStage => 3;

	public bool PendingDayChange { get; set; }

	public bool PreviousDayWasTrial { get; private set; }

	public bool ShowDayChangeSettlement => DayStartSnapshot.IsInit;

	public IReadOnlyDictionary<int, GrowUpStatus> GetGrowUpStatus => _growUpStatus;

	public long StartTimeStamp { get; set; }

	public string ScenarioUUID { get; set; }

	public IDictionary<int, TrialInfo> GetTrialInfos => _trialInfos;

	public ActivityConf TimeInfo
	{
		get
		{
			int curSelectionID = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
			return _timeInfos.GetValueOrDefault(curSelectionID);
		}
		set
		{
			if (value != null)
			{
				_timeInfos.set_Item((int)value.activityId, value);
			}
		}
	}

	public uint LastEventID { get; set; }

	public int LastEventStep { get; set; } = -1;

	public List<GrowUpEventInfo> LastEventOptions { get; set; }

	public bool IsInTrial => CurStage == CurTrialStage;

	public bool GetUIRootData(out ProxyDefine.UIRootData uiRootData)
	{
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		switch (activityID)
		{
		case 60001:
			uiRootData = new ProxyDefine.UIRootData
			{
				PageName = "PageRaisingScenarioMain",
				ExitClose = true
			};
			return true;
		case 60002:
			uiRootData = new ProxyDefine.UIRootData
			{
				PageName = "PageRaisingScenarioMain_Qiandai",
				ExitClose = true
			};
			return true;
		default:
			MJLog.LogError("找不到activityID={0}对应的PageRoot，请确保是否增加了新类型", activityID);
			uiRootData = default;
			return false;
		}
	}

	public int GetCurTrialID()
	{
		if (IsLastTrialDay || PlayDone)
		{
			return LastTrialID;
		}
		if (_trialInfos.TryGetValue(CurTrialStage, out var value))
		{
			return value.trialId;
		}
		return 0;
	}

	public int GetCurTrialStar()
	{
		if (IsLastTrialDay)
		{
			foreach (KeyValuePair<int, TrialInfo> trialInfo in _trialInfos)
			{
				if (trialInfo.Value.trialId == LastTrialID)
				{
					return trialInfo.Value.star;
				}
			}
		}
		if (_trialInfos.TryGetValue(CurTrialStage, out var value))
		{
			return value.star;
		}
		return 0;
	}

	public void ResetCurTrialStar()
	{
		if (_trialInfos.TryGetValue(CurTrialStage, out var value))
		{
			value.star = 0;
		}
		else
		{
			MJLog.LogError("未获取到当前试炼数据", CurTrainStage, ELogModule.Scenario);
		}
	}

	public bool TryGetGrowUpStatus(int id, out GrowUpStatus growUpStatus)
	{
		return _growUpStatus.TryGetValue(id, out growUpStatus);
	}

	public TDGameEventsCulAttrRate GetAttrRankData(int attrVal)
	{
		return GetAttrRankData(ActivityID, attrVal);
	}

	public TDGameEventsCulAttrRate GetAttrRankData(int activityId, int attrVal)
	{
		return TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetDataByValue(activityId, attrVal);
	}

	public int GetMaxSkillCount()
	{
		return skillTree.skillStatus?.Count ?? 0;
	}

	public int GetCurrentSkillCount()
	{
		int num = 0;
		if (skillTree.skillStatus == null)
		{
			return num;
		}
		foreach (KeyValuePair<int, bool> item in skillTree.skillStatus)
		{
			if (item.Value)
			{
				num++;
			}
		}
		return num;
	}

	public float GetPointsRate()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in attributeValue)
		{
			num += item.Value;
		}
		TDGameEventsCulRank dataByTotalAttr = TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>.GetInstance().GetDataByTotalAttr(ActivityID, num);
		if (!(dataByTotalAttr != null))
		{
			return 1f;
		}
		return (float)dataByTotalAttr.coefficient / 10000f;
	}

	public int GetSubRank()
	{
		int num = 0;
		int num2 = 1;
		foreach (KeyValuePair<int, int> item in attributeValue)
		{
			num += item.Value;
		}
		foreach (KeyValuePair<int, TDGameEventsCulRank> item2 in TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>.GetInstance())
		{
			if (item2.Value.systemid == ActivityID && num2 < item2.Value.rank && num >= item2.Value.needTotalAttr)
			{
				num2 = item2.Value.rank;
			}
		}
		return num2;
	}

	public int GetSubAttrValue()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in attributeValue)
		{
			num += item.Value;
		}
		return num;
	}

	public int GetSubAttrValueWithTargetRank(int targetRank)
	{
		int num = 0;
		foreach (KeyValuePair<int, TDGameEventsCulRank> item in TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>.GetInstance())
		{
			if (item.Value.systemid == ActivityID && item.Value.rank == targetRank)
			{
				num = item.Value.needTotalAttr;
				break;
			}
		}
		int subAttrValue = GetSubAttrValue();
		return Math.Clamp(num - subAttrValue, 0, num);
	}

	public void GetDiceStatus(ref List<(int, int)> diceIDValue)
	{
		if (diceIDValue == null)
		{
			return;
		}
		foreach (KeyValuePair<int, GrowUpStatus> item in _growUpStatus)
		{
			TDGameEventsCulStatus data = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(item.Value.id);
			if (data == null || data.activityid != ActivityID)
			{
				continue;
			}
			using List<int>.Enumerator enumerator2 = data.effect.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				int current2 = enumerator2.Current;
				int diceValue = AzurWorld.scenarioManager.EffectExcuter.GetDiceValue(current2, item.Value.curCount);
				diceIDValue.Add((data.statusID, diceValue));
			}
		}
	}

	public int GetNextStageLiability()
	{
		int num = 0;
		foreach (CreditCardBillInfo creditCardBill in CreditCardBills)
		{
			if (((creditCardBill.stage > 0) ? creditCardBill.stage : GetStageByTrainDay(creditCardBill.day)) == CurStage)
			{
				num += creditCardBill.money;
			}
		}
		return num;
	}

	public int GetTotalLiability()
	{
		int num = 0;
		foreach (CreditCardBillInfo creditCardBill in CreditCardBills)
		{
			num += creditCardBill.money;
		}
		return num;
	}

	public int GetStageByTrainDay(int trainDay)
	{
		if (trainDay <= 0)
		{
			return 0;
		}
		TDGameEventsCul data = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(ActivityID);
		if (data == null)
		{
			return 0;
		}
		if (trainDay <= data.trainingDayNum1)
		{
			return 1;
		}
		if (trainDay <= data.trainingDayNum1 + data.trainingDayNum2)
		{
			return 2;
		}
		if (trainDay <= data.trainingDayNum1 + data.trainingDayNum2 + data.trainingDayNum3)
		{
			return 3;
		}
		return 0;
	}

	public int GetTotalMoneyObtained(EScenarioMoneyObtainType obtainWay = EScenarioMoneyObtainType.All)
	{
		int value = 0;
		if (obtainWay == EScenarioMoneyObtainType.All)
		{
			foreach (var (_, num2) in CondData.EventMoneys)
			{
				value += num2;
			}
			return value;
		}
		CondData.EventMoneys.TryGetValue(obtainWay, out value);
		return value;
	}

	public int GetTotalMoneySpent(EScenarioMoneySpendType spendWay = EScenarioMoneySpendType.All, int typeId = 0)
	{
		int num = 0;
		int value2;
		int key2;
		if (spendWay == EScenarioMoneySpendType.All)
		{
			foreach (KeyValuePair<EScenarioMoneySpendType, Dictionary<int, int>> spendMoney in CondData.SpendMoneys)
			{
				spendMoney.Deconstruct(out var _, out var value);
				foreach (KeyValuePair<int, int> item in value)
				{
					item.Deconstruct(out value2, out key2);
					int num2 = key2;
					num += num2;
				}
			}
			return num;
		}
		if (CondData.SpendMoneys.TryGetValue(spendWay, out var value3))
		{
			if (typeId == 0)
			{
				foreach (KeyValuePair<int, int> item2 in value3)
				{
					item2.Deconstruct(out key2, out value2);
					int num3 = value2;
					num += num3;
				}
			}
			else
			{
				num = value3.GetValueOrDefault(typeId, 0);
			}
		}
		return num;
	}

	public int GetCompletedEventCount(int activityId)
	{
		if (!growUpDatas.TryGetValue(activityId, out var value) || value?.evtRecords == null)
		{
			return 0;
		}
		int num = 0;
		foreach (GrowUpEventRecord evtRecord in value.evtRecords)
		{
			if (evtRecord != null)
			{
				num += (int)evtRecord.completeCnt;
			}
		}
		return num;
	}

	public bool TryGetRandValue(int activityId, int id, out int value)
	{
		if (growUpDatas.TryGetValue(activityId, out var value2) && value2?.randInfoes != null)
		{
			foreach (GrowUpRandIdInfo randInfo in value2.randInfoes)
			{
				if (randInfo != null && randInfo.id == id)
				{
					value = (int)randInfo.value;
					return true;
				}
			}
		}
		value = 0;
		return false;
	}

	public void RefreshData()
	{
		GrowUp growUp = growUpDatas.get_Item(ActivityID);
		CondData.Refresh(growUp.condRoundData);
		Span<int> data = stackalloc int[16];
		data.Clear();
		CheckAttrStoryUnlock(ref data);
		foreach (GrowUpTrainAttr growupTrainAttr in growUp.growupTrainAttrs)
		{
			int attrId = (int)growupTrainAttr.attrId;
			int attrValue = (int)growupTrainAttr.attrValue;
			attributeValue.set_Item(attrId, attrValue);
		}
		Span<int> data2 = stackalloc int[16];
		data2.Clear();
		CheckAttrStoryUnlock(ref data2);
		Span<int> span = data2;
		for (int i = 0; i < span.Length; i++)
		{
			int num = span.get_Item(i);
			if (num == 0)
			{
				continue;
			}
			bool flag = false;
			Span<int> span2 = data;
			for (int j = 0; j < span2.Length; j++)
			{
				int num2 = span2.get_Item(j);
				if (num2 != 0 && num2 == num)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				storyPending.Enqueue(num);
			}
		}
		foreach (GrowUpTrainOptionData trainOption in growUp.trainOptions)
		{
			int trainOptionId = (int)trainOption.trainOptionId;
			int num3 = trainOptionLV.get_Item(trainOptionId);
			int num4 = Math.Max((int)trainOption.trainLv, 1);
			trainOptionLV.set_Item(trainOptionId, num4);
			if (trainOption.assistCharIds != null)
			{
				trainOptionAssits.set_Item(trainOptionId, trainOption.assistCharIds);
			}
			else
			{
				trainOptionAssits.Remove(trainOptionId);
			}
			if (num3 != num4)
			{
				AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVDataTrainLvUp, VarList.Get().AddInt(trainOptionId).AddInt(num3));
			}
		}
		eventFinishList.Clear();
		eventList.Clear();
		foreach (GrowUpEventData eventData in growUp.eventDatas)
		{
			if (eventData.finish)
			{
				eventFinishList.Add(eventData.eventId);
			}
			else
			{
				eventList.Add(eventData);
			}
		}
		StartId = (int)growUp.curStartingId;
		IsTouchedHead = growUp.isTouchHead == 1;
		CurStage = (int)growUp.curStage;
		CurTrialStage = (int)growUp.curGrowupTrailStage;
		CurTrainStage = (int)growUp.curGrowupStage;
		ActionDoCount = (int)growUp.actionCount;
		FinalScore = growUp.finalScore;
		MoodLevel = (int)((growUp.growupMood == null) ? 1 : growUp.growupMood.moodLevel);
		LastTrialID = (int)growUp.selectTrailId;
		ScenarioUUID = growUp.guid.ToString();
		if (growUp.growupStamina != null)
		{
			Stamina = (int)growUp.growupStamina.stamina;
			if ((int)growUp.growupStamina.maxStamina > 0)
			{
				StaminaMax = (int)growUp.growupStamina.maxStamina;
			}
		}
		foreach (Protocal.Cs.GrowUpStatus item in growUp.growupStatus)
		{
			int statusId = (int)item.statusId;
			if (!_growUpStatus.ContainsKey(statusId))
			{
				AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVDataNewStatus, VarList.Get().AddInt(statusId));
			}
		}
		foreach (KeyValuePair<int, GrowUpStatus> item2 in _growUpStatus)
		{
			ClassManager.Free(item2.Value);
		}
		_growUpStatus.Clear();
		statusBuffList.Clear();
		foreach (Protocal.Cs.GrowUpStatus item3 in growUp.growupStatus)
		{
			int statusId2 = (int)item3.statusId;
			GrowUpStatus growUpStatus = ClassManager.Get<GrowUpStatus>();
			growUpStatus.id = statusId2;
			growUpStatus.curCount = (int)item3.curCount;
			growUpStatus.curDurationTime = (int)item3.curDurationTime;
			growUpStatus.curEnableTime = (int)item3.curEnableTime;
			_growUpStatus.set_Item(statusId2, growUpStatus);
			statusBuffList.Add(statusId2);
		}
		AzurWorld.scenarioManager?.EffectExcuter?.OnGrowUpStatusSynced();
		Difficult = (int)growUp.curStartingDifficultLv;
		RefreshData_LeftDay();
		InitializeTrialData();
		UpdateTrialData(growUp.trails);
		skillTree.Refresh(ActivityID);
		AzurWorld.scenarioManager.Dispatch(EScenarioEvent.CVDataChange);
	}

	public void CacheData(int activityID, GrowUp growUp)
	{
		if (growUp == null)
		{
			return;
		}
		if (growUpDatas.ContainsKey(activityID))
		{
			if (growUpDatas.get_Item(activityID) != growUp)
			{
				growUpDatas.get_Item(activityID)?.Release();
				growUpDatas.set_Item(activityID, growUp);
				growUpDatas.get_Item(activityID).Retain();
			}
		}
		else
		{
			growUpDatas.set_Item(activityID, growUp);
			growUpDatas.get_Item(activityID).Retain();
		}
		if (activityID == ActivityID)
		{
			RefreshData();
		}
	}

	public void OnSync_DayChange(SCActivityGrowUpDayChangeSync data)
	{
		if (data.activityId == ActivityID)
		{
			PreviousDayWasTrial = IsInTrial;
			DayStartSnapshot.RefreshData(data.snapshot, ActivityID);
			PendingDayChange = true;
		}
	}

	public void OnSync_CreditCardData(SyncGrowupCreditCardData syncData)
	{
		ActivityCreditCard activityCreditCard = syncData?.data;
		if (activityCreditCard == null || activityCreditCard.datas == null || activityCreditCard.activityId != ActivityID)
		{
			return;
		}
		int curMoney = (int)activityCreditCard.datas.curMoney;
		int num = -1 * (int)activityCreditCard.datas.curLiability;
		int currency = ((curMoney == 0) ? num : curMoney);
		Currency = currency;
		CurrencySource = (ActivitymoneyType)activityCreditCard.datas.type;
		TotalLoanMoney = (int)activityCreditCard.datas.totalLoanMoney;
		CreditCardBills.Clear();
		foreach (CardBase cardBasis in activityCreditCard.datas.cardBases)
		{
			if (cardBasis != null)
			{
				CreditCardBills.Add(new CreditCardBillInfo((int)cardBasis.day, (int)cardBasis.stage, (int)cardBasis.money, (int)cardBasis.type));
			}
		}
		CreditCardHistories.Clear();
		foreach (ActivityCreditCardUseHistory history2 in activityCreditCard.datas.histories)
		{
			if (history2?.history != null)
			{
				CardBase history = history2.history;
				CreditCardHistories.Add(new CreditCardHistoryInfo((int)history.day, (int)history.stage, (int)history.money, (int)history.type, (int)history2.cardType));
			}
		}
		AzurWorld.scenarioManager.Dispatch(EScenarioEvent.CVDataChange);
	}

	public void OnSync_AssistCharacter(SyncGrowupTrainAssistCharData data)
	{
		if (data.activityId != ActivityID)
		{
			return;
		}
		foreach (GrowUpTrainAssistCharData trainData in data.trainDatas)
		{
			int assistCharId = (int)trainData.assistCharId;
			TDGameEventsCulAssist data2 = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(assistCharId);
			if (data2 == null || data2.systemId != ActivityID)
			{
				continue;
			}
			bool flag = assistCharData.TryGetValue(assistCharId, out var value);
			CulAssistCharData value2 = default;
			value2.MergeFrom(trainData);
			assistCharData.set_Item(assistCharId, value2);
			if (flag)
			{
				if (value2.level != value.level)
				{
					TDGameEventsCulAssistlevel data3 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistCharId, value2.level);
					if (data3 != null && data3.storyId > 0)
					{
						storyPending.Enqueue(data3.storyId);
					}
					if (data2.assisttype == 2)
					{
						AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVDataPetUpgrade, VarList.Get().AddInt(assistCharId));
					}
					if (data2.assisttype == 1 && value2.value != value.value)
					{
						AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVDataHeroBondUp, VarList.Get().AddInt(assistCharId));
					}
				}
			}
			else
			{
				AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVDataNewAssist, VarList.Get().AddInt(assistCharId));
			}
		}
	}

	public void OnSync_AttrChange(ActivityGrowUpAttrChangeSync data)
	{
		if (data.activityId != ActivityID)
		{
			return;
		}
		GrowupAttrChangeType changeType = data.changeType;
		if (!attributeChanged.ContainsKey(changeType))
		{
			attributeChanged.set_Item(changeType, new Dictionary<int, int>());
		}
		attributeChanged.get_Item(changeType).Clear();
		Dictionary<int, int> dictionary = attributeChanged.get_Item(changeType);
		foreach (GrowUpAttrChange growupAttrChange in data.growupAttrChanges)
		{
			int attrId = (int)growupAttrChange.attrId;
			int attrValue = growupAttrChange.attrValue;
			dictionary.set_Item(attrId, attrValue);
		}
		CurrencyChanged = (int)data.money;
		currencyChanged.set_Item(changeType, CurrencyChanged);
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVAttributeChange);
	}

	public int UseAttrChange(GrowupAttrChangeType reason, int attrID)
	{
		if (attributeChanged.TryGetValue(reason, out var value) && value.TryGetValue(attrID, out var value2))
		{
			value.Remove(attrID);
			return value2;
		}
		return 0;
	}

	public void SetRealTimeScore(int score)
	{
		if (RealTimeScore != score)
		{
			RealTimeScore = score;
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.CVDataChange);
		}
	}

	private void RefreshData_LeftDay()
	{
		if (IsInTrial)
		{
			LeftDay = 0;
			return;
		}
		TDGameEventsCul data = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(ActivityID);
		if (data == null)
		{
			LeftDay = 0;
			return;
		}
		int num = 0;
		switch (CurStage)
		{
		case 1:
			num = data.trainingDayNum1;
			break;
		case 2:
			num = data.trainingDayNum1 + data.trainingDayNum2;
			break;
		case 3:
			num = data.trainingDayNum1 + data.trainingDayNum2 + data.trainingDayNum3;
			break;
		}
		LeftDay = num - CurTrainStage + 1;
	}

	private void InitializeTrialData()
	{
		if (ActivityID <= 0 || StartId <= 0 || (_trialConfigActivityId == ActivityID && _trialConfigStartId == StartId && _trialConfigDifficult == Difficult))
		{
			return;
		}
		_trialConfigActivityId = ActivityID;
		_trialConfigStartId = StartId;
		_trialConfigDifficult = Difficult;
		_trialInfos.Clear();
		for (int i = 1; i <= 2; i++)
		{
			TDGameEventsCulTrial trialByDifAndStage = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetTrialByDifAndStage(ActivityID, StartId, Difficult, i);
			if (trialByDifAndStage == null)
			{
				MJLog.LogError("GameEventsCulTrial config missing: activity={0}, starting={1}, difficult={2}, stage={3}", ActivityID, StartId, Difficult, i, ELogModule.Scenario);
				continue;
			}
			if (!_trialInfos.TryGetValue(i, out var value))
			{
				value = default;
			}
			value.trialId = trialByDifAndStage.trialId;
			_trialInfos.set_Item(i, value);
		}
	}

	private void UpdateTrialData(List<GrowUpTrailData> data)
	{
		if (data == null || data.Count == 0)
		{
			return;
		}
		for (int i = 0; i < data.Count; i++)
		{
			int key = i + 1;
			GrowUpTrailData growUpTrailData = data.get_Item(i);
			if (growUpTrailData != null)
			{
				if (!_trialInfos.TryGetValue(key, out var value))
				{
					value = default;
				}
				if (growUpTrailData.ShouldSerializeTrailId())
				{
					value.trialId = (int)growUpTrailData.trailId;
				}
				if (growUpTrailData.ShouldSerializeStar())
				{
					value.star = (int)growUpTrailData.star;
				}
				if (growUpTrailData.ShouldSerializeScore())
				{
					value.score = (int)growUpTrailData.score;
				}
				_trialInfos.set_Item(key, value);
			}
		}
	}

	private bool GetCanSweep()
	{
		if (!IsInTrial)
		{
			return false;
		}
		int curTrialID = GetCurTrialID();
		if (AzurWorld.scenarioManager.EndlessTrial.Data.TryGetActivitySave(ActivityID, out var data) && data.TrialDungeonData.TryGetValue(curTrialID, out var value))
		{
			TDGameEventsCulTrial data2 = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetData(curTrialID);
			if (data2 == null || data2.systemId != ActivityID)
			{
				return false;
			}
			if (AzurWorld.scenarioManager.RuntimeData.GetSubRank() >= data2.rankLevel)
			{
				return value.Star >= 3;
			}
			return false;
		}
		return false;
	}

	public void Destroy()
	{
		foreach (KeyValuePair<int, GrowUp> growUpData in growUpDatas)
		{
			growUpData.Value.Release();
		}
		_trialInfos.Clear();
		_trialConfigActivityId = 0;
		_trialConfigStartId = 0;
		_trialConfigDifficult = 0;
		growUpDatas.Clear();
	}

	public void ResetData()
	{
		TDGameEventsCulAttrTable instance = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance();
		attributeValue.Clear();
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, TDGameEventsCulAttr> item in instance)
		{
			if (item.Value.systemId == ActivityID)
			{
				attributeValue.set_Item(item.Key, 0);
				list.Add(item.Key);
			}
		}
		attributeKeys = list.ToArray();
		AzurCollectionPool<List<int>, int>.Release(list);
		foreach (KeyValuePair<int, TDGameEventsCulTrain> item2 in TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance())
		{
			if (item2.Value.systemId == ActivityID && !trainOptionLV.ContainsKey(item2.Value.trainOption))
			{
				trainOptionLV.set_Item(item2.Value.trainOption, 1);
			}
		}
		_trialInfos.Clear();
		_trialConfigActivityId = 0;
		_trialConfigStartId = 0;
		_trialConfigDifficult = 0;
		StartId = 0;
		LastEventID = 0u;
		LastEventStep = -1;
		LastEventOptions = null;
		CurStage = 1;
		CurTrainStage = 1;
		RefreshData_LeftDay();
		growUpShopData.Reset();
		Currency = 0;
		CurrencyChanged = 0;
		currencyChanged.Clear();
		CurrencySource = ActivitymoneyType.ActivityMoneyNone;
		TotalLoanMoney = 0;
		CreditCardBills.Clear();
		CreditCardHistories.Clear();
		assistCharData.Clear();
		CondData.Clear();
		storyPending.Clear();
		DayStartSnapshot.Clear();
		PendingDayChange = false;
		PreviousDayWasTrial = false;
		skillTree.Reset(ActivityID);
		TDGameEventsCul data = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(ActivityID);
		if (data == null)
		{
			MJLog.LogError("GameEventCul Config Error: {0}", ActivityID, ELogModule.Scenario);
			ExpeditionMax = 0;
			RoleID = 0;
		}
		else
		{
			ExpeditionMax = data.expeditionCount;
			RoleID = data.defaulthero;
		}
	}

	public void ResetLastEventData()
	{
		LastEventID = 0u;
		LastEventOptions = null;
		LastEventStep = 0;
	}

	public int GetSelectedDataID()
	{
		foreach (var (result, tDGameEventsCulStarting2) in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
		{
			if (tDGameEventsCulStarting2.systemId == ActivityID && tDGameEventsCulStarting2.startingId == StartId && tDGameEventsCulStarting2.difficult == Difficult)
			{
				return result;
			}
		}
		return 0;
	}

	private void CheckAttrStoryUnlock(ref Span<int> data)
	{
		TDGameEventsCulStarting data2 = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(DataId);
		if (data2 == null || data2.systemId != ActivityID)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < data2.stroycondition.Count && i < data2.storyId.Count; i++)
		{
			if (num >= data.Length)
			{
				break;
			}
			if (AzurWorld.ConditionMgr.CheckCond(data2.stroycondition.get_Item(i)))
			{
				data.get_Item(num++) = data2.storyId.get_Item(i);
			}
		}
	}
}
