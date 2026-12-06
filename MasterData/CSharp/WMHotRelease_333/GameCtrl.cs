using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class GameCtrl : ITrigger
{
	public enum LoginScript
	{
		LoginLocal,
		LoginWMSDK,
		LoginNetease
	}

	public bool isBattleFinished;

	private BattleStateCtrl _battleStateCtrl;

	private MapData _mapInfo;

	private string _lastTeamCardPos;

	private List<int> _deadCards = new List<int>();

	private List<int> _deadCardsWithoutNPC = new List<int>();

	private List<int> _enterBattleCardIdList = new List<int>();

	private List<int> _settlementCardIdList = new List<int>();

	private UnitsFrameLoader _unitsLoader;

	public static GameCtrl inst => BaseBattleScene.inst.gameCtrl;

	public bool isInFighting { get; set; }

	public BattleStateType State { get; private set; }

	public MapData MapInfo
	{
		[CompilerGenerated]
		get
		{
			return _mapInfo;
		}
	}

	public MapRecord MapRecord { get; private set; }

	public List<CardBaseModel> EnterBattleCardList { get; private set; } = new List<CardBaseModel>();

	public int BattleTeamId { get; private set; }

	public BattleStateType curBattleStateType
	{
		[CompilerGenerated]
		get
		{
			return _battleStateCtrl.StateType;
		}
	}

	public static bool isWMSDK => Startup.buildConfig.logonScript == "LoginWMSDK";

	public GameCtrl(MapData mapData)
	{
		_mapInfo = mapData;
		InitBattleState();
		BattleEventSystem.Inst.AddEventListener(0, NextRound, this);
		BattleEventSystem.Inst.AddEventListener(4, OnArmyDead, this);
	}

	public void OnDestroy()
	{
		WMAntiCheat.timeScale = 1f;
		_battleStateCtrl.OnDestroy();
		BattleEventSystem.Inst.RemoveEventListener(0, NextRound, this);
		BattleEventSystem.Inst.RemoveEventListener(4, OnArmyDead, this);
	}

	private void InitBattleState()
	{
		_battleStateCtrl = new BattleStateCtrl();
		State = _battleStateCtrl.StateType;
	}

	public void StartLoop()
	{
		BaseBattleScene.inst.StartCoroutine(_battleStateCtrl.BattleStateLoop());
	}

	public void SetBattleStateEvent(BattleStateEventType type, BattleStateEventParam param)
	{
		_battleStateCtrl.SetBattleStateEvent(type, param);
	}

	public void ClearStateQueue()
	{
		_battleStateCtrl.ClearQueue();
	}

	public void ClearAndAddStateToQueue(BattleStateType type, BattleStateEventParam param)
	{
		_battleStateCtrl.ClearAndAddStateToQueue(type, param);
	}

	public void SetBattleFinish(BattleCompleteEventParam param)
	{
		_battleStateCtrl.SetBattleFinish(param);
	}

	public void RemoveStateInQueue(BattleStateType typeKey)
	{
		_battleStateCtrl.RemoveStateInQueue(typeKey);
	}

	public void InsertStateToQueue(BattleStateTypeData data, int index)
	{
		_battleStateCtrl.InsetStateToQueue(data, index);
	}

	public void AddStateToQueue(BattleStateType type, BattleStateEventParam data)
	{
		_battleStateCtrl.AddStateToQueue(type, data);
	}

	public BaseUnitCtrl CreateSelfCharacter(UnitInfo info, bool addToUnitManager = true)
	{
		return UnitFactory.CreateCardCorpUnit(info, addToUnitManager);
	}

	public BaseUnitCtrl CreateMonsterUnit(UnitInfo info, bool addToUnitManager = true)
	{
		return UnitFactory.CreateMonsterUnit(info, addToUnitManager);
	}

	public UnitsFrameLoader CreateUnitsInMapV2(int teamId, string teamUnitPos, int recommendLevel, int recommendElite)
	{
		_unitsLoader = MapCtrl.inst.gameObject.AddHotComponent<UnitsFrameLoader>();
		if (!_mapInfo.isLockUnits)
		{
			BattleTeamId = teamId;
			_lastTeamCardPos = teamUnitPos;
		}
		_unitsLoader.Init(_mapInfo);
		_unitsLoader.CreateUnitsInMap(teamUnitPos, recommendLevel, recommendElite);
		_deadCards.Clear();
		_deadCardsWithoutNPC.Clear();
		return _unitsLoader;
	}

	public void AfterOnCropsUnitCreate(CardBaseModel cardInfo)
	{
		EnterBattleCardList.Add(cardInfo);
		_enterBattleCardIdList.Add(cardInfo.CardId);
		_settlementCardIdList.Add(cardInfo.CardId);
	}

	public void AfterOnMapUnitsCreate(int corpsIndex, CardBaseModel card, bool showHead = true)
	{
		if (_mapInfo.isLockUnits && UnitForcesManager.Inst.IsPlayerFriend(corpsIndex))
		{
			if (showHead)
			{
				EnterBattleCardList.Add(card);
			}
			_enterBattleCardIdList.Add(card.CardId);
		}
		_settlementCardIdList.Add(card.CardId);
	}

	private void NextRound(int eventId, IParam param)
	{
		int currentRound = (param as BattleRoundEvtParam).currentRound;
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in UnitManager.Inst.DicUnits)
		{
			dicUnit.Value.UnitAI.SetNotActed();
		}
	}

	public void OnBattleStart()
	{
		if (BaseBattleScene.inst.FromVideo || (IsTestModel() && Define.EntryTestMap))
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("mapId", (object)_mapInfo.id);
		dictionary.set_Item("typeId", (object)(int)_mapInfo.type);
		if (!_mapInfo.isLockUnits)
		{
			List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces);
			Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
			for (int i = 0; i < allAliveUnitByType.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
				if (!baseUnitCtrl.model.isBlock && !baseUnitCtrl.model.isFromMap)
				{
					dictionary2.Add(baseUnitCtrl.model.cardId, baseUnitCtrl.model.pos.ToString());
				}
			}
			string text = WMJson.Serialize(dictionary2);
			if (text != _lastTeamCardPos)
			{
				dictionary.set_Item("pos_info", (object)text);
			}
		}
		if (LocalPlayer.inst.model.CheckPlayerIsExist())
		{
			Cookie.SetPrivate("battleStartTime", RpcClient.inst.ServerTime.ToString());
			RpcClient.inst.RpcWithoutBack("main.logic_chapter.on_battle_start", dictionary);
		}
	}

	public void OnBattleComplete(bool isVictory, float delay = 1f)
	{
		BattleUI.inst.OnBattleFinish();
		SetMapRecord(isVictory);
		BattleCompleteEventParam battleCompleteEventParam = new BattleCompleteEventParam();
		battleCompleteEventParam.IsVictory = isVictory;
		battleCompleteEventParam.StoryTableName = _mapInfo.storyTableName;
		battleCompleteEventParam.WinStoryId = _mapInfo.winStoryId;
		battleCompleteEventParam.Delay = delay;
		battleCompleteEventParam.IsForceDestroy = false;
		battleCompleteEventParam.WinTip = _mapInfo.desc;
		SetBattleFinish(battleCompleteEventParam);
		_battleStateCtrl.EndCurrentState();
	}

	public void OnQuitBattle()
	{
		BattleUI.inst.OnBattleFinish();
		SetMapRecord(isVictory: false);
		BattleCompleteEventParam battleCompleteEventParam = new BattleCompleteEventParam();
		battleCompleteEventParam.IsVictory = false;
		battleCompleteEventParam.IsQuit = true;
		battleCompleteEventParam.StoryTableName = _mapInfo.storyTableName;
		battleCompleteEventParam.WinStoryId = _mapInfo.winStoryId;
		battleCompleteEventParam.Delay = 1f;
		battleCompleteEventParam.IsForceDestroy = false;
		battleCompleteEventParam.WinTip = _mapInfo.desc;
		SetBattleFinish(battleCompleteEventParam);
		_battleStateCtrl.EndCurrentState();
	}

	public void OnReturnGroup()
	{
		BattleUI.inst.OnBattleFinish();
		SetMapRecord(isVictory: false);
		BattleCompleteEventParam battleCompleteEventParam = new BattleCompleteEventParam();
		battleCompleteEventParam.IsVictory = false;
		battleCompleteEventParam.IsQuit = true;
		battleCompleteEventParam.StoryTableName = _mapInfo.storyTableName;
		battleCompleteEventParam.WinStoryId = _mapInfo.winStoryId;
		battleCompleteEventParam.Delay = 0f;
		battleCompleteEventParam.IsForceDestroy = false;
		battleCompleteEventParam.WinTip = _mapInfo.desc;
		battleCompleteEventParam.IsQuitCardGroup = true;
		SetBattleFinish(battleCompleteEventParam);
		_battleStateCtrl.EndCurrentState();
	}

	public BattleCompleteEventParam GetBattleCompleteEventParam(bool isVictory, float delay = 1f)
	{
		SetMapRecord(isVictory);
		BattleCompleteEventParam battleCompleteEventParam = new BattleCompleteEventParam();
		battleCompleteEventParam.IsVictory = isVictory;
		battleCompleteEventParam.StoryTableName = _mapInfo.storyTableName;
		battleCompleteEventParam.WinStoryId = _mapInfo.winStoryId;
		battleCompleteEventParam.Delay = delay;
		battleCompleteEventParam.IsForceDestroy = false;
		return battleCompleteEventParam;
	}

	public BattleCompleteEventParam GetBattleCompleteEventParam(bool isVictory, float delay, int startCount)
	{
		SetMapRecord(isVictory, startCount);
		BattleCompleteEventParam battleCompleteEventParam = new BattleCompleteEventParam();
		battleCompleteEventParam.IsVictory = isVictory;
		battleCompleteEventParam.StoryTableName = _mapInfo.storyTableName;
		battleCompleteEventParam.WinStoryId = _mapInfo.winStoryId;
		battleCompleteEventParam.Delay = delay;
		battleCompleteEventParam.IsForceDestroy = false;
		return battleCompleteEventParam;
	}

	public void SetMapRecord(bool isVictory, int stars = 0)
	{
		MapRecord = new MapRecord();
		MapRecord.AliveCount = _enterBattleCardIdList.Count - _deadCardsWithoutNPC.Count;
		MapRecord.AliveCardList = new List<int>();
		foreach (int enterBattleCardId in _enterBattleCardIdList)
		{
			if (!MapRecord.AliveCardList.Contains(enterBattleCardId) && !_deadCardsWithoutNPC.Contains(enterBattleCardId))
			{
				MapRecord.AliveCardList.Add(enterBattleCardId);
			}
		}
		MapRecord.BattleRound = RoundManager.inst.CurRound;
		if (!isVictory)
		{
			MapRecord.Stars = 0;
		}
		else if (stars == 0)
		{
			switch ((_mapInfo.type != MapType.Gainden) ? _deadCards.Count : _deadCardsWithoutNPC.Count)
			{
			case 0:
				MapRecord.Stars = 3;
				break;
			case 1:
				MapRecord.Stars = 2;
				break;
			default:
				MapRecord.Stars = 1;
				break;
			}
		}
		else
		{
			MapRecord.Stars = stars;
		}
	}

	public void ForceBattleComplete(string sceneCmd)
	{
		if (_battleStateCtrl.StateType == BattleStateType.CompleteState)
		{
			SetBattleStateEvent(BattleStateEventType.ForceDestroyBattle, null);
			return;
		}
		GameAudioManger.Inst.StopBattleSoundEffect();
		BattleUI.inst.OnBattleFinish();
		BattleCompleteEventParam battleCompleteEventParam = new BattleCompleteEventParam();
		battleCompleteEventParam.IsVictory = false;
		battleCompleteEventParam.StoryTableName = _mapInfo.storyTableName;
		battleCompleteEventParam.WinStoryId = _mapInfo.winStoryId;
		battleCompleteEventParam.Delay = 0f;
		battleCompleteEventParam.IsForceDestroy = true;
		battleCompleteEventParam.IsClearClient = string.IsNullOrEmpty(sceneCmd);
		battleCompleteEventParam.TargetSceneCmd = sceneCmd;
		battleCompleteEventParam.WinTip = _mapInfo.desc;
		SetBattleFinish(battleCompleteEventParam);
		_battleStateCtrl.ForceBattleComplete();
	}

	public void LogState(string log)
	{
		if (!(MapCtrl.inst == null))
		{
			LogStackManager.Log(MapCtrl.inst.gameObject, LogType.BattlefieldState, log);
		}
	}

	public BattleBaseState GetCurBattleState()
	{
		return _battleStateCtrl.GetBattleState(curBattleStateType);
	}

	private void OnArmyDead(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		int dynamicId = unitCtrl.model.dynamicId;
		if (UnitForcesManager.Inst.IsPlayerFriend(unitCtrl.model.unitForce) && _settlementCardIdList.Contains(unitCtrl.model.cardId))
		{
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = dynamicId;
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.GameCtrl, 0, 0, battleData, finishOnTrigger: false);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		int intValue = param.IntValue;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(intValue);
		if (!_deadCards.Contains(unitCtrl.model.cardId))
		{
			_deadCards.Add(unitCtrl.model.cardId);
		}
		if (!unitCtrl.model.isFromMap && !_deadCardsWithoutNPC.Contains(unitCtrl.model.cardId))
		{
			_deadCardsWithoutNPC.Add(unitCtrl.model.cardId);
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public static bool IsTestModel()
	{
		return WMUtilPlatform.IsOpenTestButton || WMUtilPlatform.IsEditor;
	}
}
