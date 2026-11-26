using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public sealed class ScenarioEndlessTrial
{
	private readonly ScenarioManager _manager;

	private bool _trialEventsRegistered;

	private bool _settlementEventsRegistered;

	private bool _isFightQuit;

	private bool _isFightSuccess;

	private bool _isSaving;

	private bool _hasSave;

	private bool _hasGivenUpSave;

	private bool _waitingManualSave;

	private bool _hasOpenSavePage;

	private bool _hasExitedSettlement;

	private bool _isInGamePlaySettlement;

	private bool _canGoEndless;

	private AliveEntity _waitingSkillEndEntity;

	private bool _isWaitingSkillEnd;

	private int _historyScore;

	private int _saveIndex;

	private readonly Dictionary<int, int> _trialIds = new Dictionary<int, int>();

	private uint _trialId;

	private uint _activityId;

	private string _waitingFormationClosePage;

	public ScenarioEndlessTrialData Data { get; }

	public int SaveId { get; private set; }

	public bool IsInTrial { get; private set; }

	public int TrialId
	{
		get
		{
			if (!IsInTrial || _trialId == 0)
			{
				return GetTrialId(_manager.GlobalData.CurSelectionID);
			}
			return (int)_trialId;
		}
	}

	private string EndlessTrialSavePageName
	{
		get
		{
			if (_manager.GlobalData.CurSelectionID != 60002)
			{
				return "PageScenarioEndlessTrialSave";
			}
			return "PageScenarioEndlessTrialSave_Qiandai";
		}
	}

	private string EndlessInfoPageName
	{
		get
		{
			if (_manager.GlobalData.CurSelectionID != 60002)
			{
				return "PageScenarioEndlessInfo";
			}
			return "PageScenarioEndlessInfo_Qiandai";
		}
	}

	private string SettlementEndInfoPageName
	{
		get
		{
			if (_manager.GlobalData.CurSelectionID != 60002)
			{
				return "PageScenarioSettlementEndInfo";
			}
			return "PageScenarioSettlementEndInfo_Qiandai";
		}
	}

	private string FormationPageName
	{
		get
		{
			if (_manager.GlobalData.CurSelectionID != 60002)
			{
				return "pageScenarioFormation";
			}
			return "PageScenarioFormation_Qiandai";
		}
	}

	public int GetTrialId(int activityId)
	{
		if (_trialIds.TryGetValue(activityId, out var value))
		{
			return value;
		}
		foreach (KeyValuePair<int, TDGameEventsCulTrial> item in TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance())
		{
			if (item.Value.systemId == activityId && item.Value.phase == 4)
			{
				value = item.Value.trialId;
				break;
			}
		}
		_trialIds.set_Item(activityId, value);
		return value;
	}

	public ScenarioEndlessTrial(ScenarioManager manager)
	{
		_manager = manager;
		Data = new ScenarioEndlessTrialData(manager);
	}

	public void SetSaveIdForCompatibility(int saveId)
	{
		SaveId = saveId;
	}

	public void EnterTrial(int saveId)
	{
		SaveId = saveId;
		_isFightQuit = false;
		_historyScore = 0;
		_activityId = (uint)_manager.GlobalData.CurSelectionID;
		_trialId = (uint)GetTrialId((int)_activityId);
		IsInTrial = true;
		if (Data.TryGetCurActivitySave(out var data))
		{
			_historyScore = data.EndlessMaxScore;
		}
		RegisterTrialEvents();
		_manager.Requester.ReqEnterEndlessTrail(OnEnterTrial, saveId);
	}

	public bool RestoreTrial(int activityId, int trialId, int saveId)
	{
		if (IsInTrial)
		{
			return false;
		}
		if (activityId <= 0 || trialId <= 0)
		{
			return false;
		}
		SaveId = saveId;
		_isFightQuit = false;
		_historyScore = 0;
		_activityId = (uint)activityId;
		_trialId = (uint)trialId;
		IsInTrial = true;
		if (Data.TryGetActivitySave(activityId, out var data))
		{
			_historyScore = data.EndlessMaxScore;
		}
		RegisterTrialEvents();
		return true;
	}

	public void BeginGamePlaySettlement(bool isFightSuccess)
	{
		EndGamePlaySettlement();
		_isInGamePlaySettlement = true;
		_isFightSuccess = isFightSuccess;
		_hasExitedSettlement = false;
		_hasSave = false;
		_hasGivenUpSave = false;
		_isSaving = false;
		_waitingManualSave = false;
		_hasOpenSavePage = false;
		_saveIndex = 0;
		_canGoEndless = false;
		RegisterSettlementEvents();
		if (_isFightSuccess)
		{
			StartSaveFlowOnEnter();
		}
	}

	public void EndGamePlaySettlement()
	{
		if (_isInGamePlaySettlement)
		{
			_hasExitedSettlement = true;
			UnregisterSettlementEvents();
			AutoSaveOnExitIfNeeded();
			_isInGamePlaySettlement = false;
			_saveIndex = 0;
			_waitingManualSave = false;
			_hasOpenSavePage = false;
		}
	}

	public void OnGrowupSaveDataSync(SyncArchiveGrowupData data)
	{
		if (Data.Sync(data))
		{
			_manager.Dispatch(EScenarioEvent.CVDataEndlessSave);
		}
	}

	public void SetRank(int activityId, int permyriad)
	{
		Data.SetRank(activityId, permyriad);
	}

	public void Dispose()
	{
		EndGamePlaySettlement();
		ExitTrial();
		Data.Dispose();
	}

	private void OnEnterTrial(bool success)
	{
		if (!success)
		{
			ExitTrial();
		}
	}

	private void RegisterTrialEvents()
	{
		if (!_trialEventsRegistered)
		{
			_trialEventsRegistered = true;
			GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnDungeonComplete);
			GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnDungeonComplete);
			_manager.RegisterEvent(EScenarioEvent.FightQuit, OnFightQuit);
			_manager.RegisterEvent(EScenarioEvent.FightCharacterDeath, ShowSettlementUI);
			_manager.RegisterEvent(EScenarioEvent.FightSettlement, ShowSettlementUI);
		}
	}

	private void UnregisterTrialEvents()
	{
		if (_trialEventsRegistered)
		{
			_trialEventsRegistered = false;
			GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnDungeonComplete);
			GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnDungeonComplete);
			_manager.UnregisterEvent(EScenarioEvent.FightQuit, OnFightQuit);
			_manager.UnregisterEvent(EScenarioEvent.FightCharacterDeath, ShowSettlementUI);
			_manager.UnregisterEvent(EScenarioEvent.FightSettlement, ShowSettlementUI);
		}
	}

	private void ExitTrial()
	{
		UnregisterTrialEvents();
		RemoveSkillStopHandler();
		if (!string.IsNullOrEmpty(_waitingFormationClosePage))
		{
			UIManager.UnregisterEvent(EUIStatus.Closed, OnFormationPageClosed);
			_waitingFormationClosePage = null;
		}
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.CulDungeon);
		IsInTrial = false;
		SaveId = 0;
		_isFightQuit = false;
	}

	private void OnFightQuit(EScenarioEvent id, VarList args)
	{
		_isFightQuit = true;
	}

	private void ShowSettlementUI(EScenarioEvent id, VarList args)
	{
		TryShowSettlementUI();
	}

	private void TryShowSettlementUI()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.IsValid())
		{
			AliveEntity entity = controllingHeroEntity.GetEntity<AliveEntity>();
			if (entity != null && entity.data.skillSyncInfo.curSkillSlot == 4)
			{
				InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.CulDungeon);
				RegisterSkillStopHandler(entity);
				return;
			}
		}
		ShowSuccessUI();
	}

	private void RegisterSkillStopHandler(AliveEntity aliveEntity)
	{
		if (!_isWaitingSkillEnd)
		{
			_isWaitingSkillEnd = true;
			_waitingSkillEndEntity = aliveEntity;
			_waitingSkillEndEntity.handler.skillEventHandler.RegisterSkillStopHandler(OnEntitySkillEnd);
		}
	}

	private void RemoveSkillStopHandler()
	{
		if (_isWaitingSkillEnd)
		{
			if (_waitingSkillEndEntity != null)
			{
				_waitingSkillEndEntity.handler.skillEventHandler.RemoveSkillStopHandler(OnEntitySkillEnd);
			}
			_waitingSkillEndEntity = null;
			_isWaitingSkillEnd = false;
		}
	}

	private void OnEntitySkillEnd(SkillStopInfo obj)
	{
		RemoveSkillStopHandler();
		TryShowSettlementUI();
	}

	private void ShowSuccessUI()
	{
		RemoveSkillStopHandler();
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.CulDungeon);
		int settlementScore = AzurWorld.culTrialMgr.GetSettlementScore();
		int dungeonId = AzurWorld.culTrialMgr.dungeonId;
		ScenarioBattleSuccessDataEndless scenarioBattleSuccessDataEndless = ClassManager.Get<ScenarioBattleSuccessDataEndless>();
		scenarioBattleSuccessDataEndless.Score = settlementScore;
		scenarioBattleSuccessDataEndless.DungeonId = dungeonId;
		scenarioBattleSuccessDataEndless.IsMaxScore = settlementScore > _historyScore;
		scenarioBattleSuccessDataEndless.Rank = Data.GetHighestGlobalRank();
		scenarioBattleSuccessDataEndless.RaisingScore = 0;
		scenarioBattleSuccessDataEndless.FightScore = settlementScore;
		if (Data.TryGetEndlessSaveData((int)_activityId, SaveId, out var data))
		{
			scenarioBattleSuccessDataEndless.RaisingScore = (int)data.FinalScore;
			scenarioBattleSuccessDataEndless.FightScore = settlementScore - (int)data.FinalScore;
		}
		else
		{
			int battleScore = AzurWorld.culTrialMgr.GetBattleScore();
			if (battleScore > 0 && battleScore <= settlementScore)
			{
				scenarioBattleSuccessDataEndless.FightScore = battleScore;
				scenarioBattleSuccessDataEndless.RaisingScore = settlementScore - battleScore;
			}
		}
		scenarioBattleSuccessDataEndless.QuitAction = RequestExit;
		scenarioBattleSuccessDataEndless.RestartAction = RequestRestart;
		UIManager.Close<PageScenarioFightMain>();
		UIManager.Open<PageScenarioBattleSuccessEndless>(scenarioBattleSuccessDataEndless);
	}

	private void RequestExit()
	{
		AzurWorld.culTrialMgr.ReqExitCulTrial();
	}

	private void RequestRestart()
	{
		AzurWorld.culTrialMgr.ReqReEnterCulTrial(_activityId, _trialId, (uint)SaveId, includeArchive: true);
	}

	private void OnDungeonComplete(EGameFlowEvent id, VarList args)
	{
		SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
		if (curProxy != null && curProxy.proxyType == EWorldType.CulTrial)
		{
			if (!AzurWorld.culTrialMgr.IsReconnectResume)
			{
				OpenFormationPage();
			}
			return;
		}
		bool isFightQuit = _isFightQuit;
		ExitTrial();
		if (!isFightQuit)
		{
			UIManager.Close(EndlessInfoPageName);
			UIManager.Close(EndlessTrialSavePageName);
			UIManager.Open<PageActivityScenarioMain>();
		}
	}

	public void TryShowFormationPageOnEnter()
	{
		if (IsInTrial)
		{
			SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
			if (curProxy != null && curProxy.proxyType == EWorldType.CulTrial && !AzurWorld.culTrialMgr.IsReconnectResume)
			{
				OpenFormationPage();
			}
		}
	}

	private void OpenFormationPage()
	{
		string formationPageName = FormationPageName;
		if (!UIManager.IsPageOpeningOrOpened(formationPageName))
		{
			if (!string.IsNullOrEmpty(_waitingFormationClosePage))
			{
				UIManager.UnregisterEvent(EUIStatus.Closed, OnFormationPageClosed);
			}
			_waitingFormationClosePage = formationPageName;
			UIManager.RegisterEvent(EUIStatus.Closed, OnFormationPageClosed);
			UIManager.Open(formationPageName);
		}
	}

	private void OnFormationPageClosed(EUIStatus id, VarList args)
	{
		if (args == null || args.GetString(0) != _waitingFormationClosePage)
		{
			return;
		}
		UIManager.UnregisterEvent(EUIStatus.Closed, OnFormationPageClosed);
		_waitingFormationClosePage = null;
		if (IsInTrial)
		{
			PageScenarioTipBarOptions pageScenarioTipBarOptions = ClassManager.Get<PageScenarioTipBarOptions>();
			pageScenarioTipBarOptions.ShowType = PageScenarioTipBarOptions.EShowType.FightGo;
			pageScenarioTipBarOptions.SaveID = SaveId;
			string tipBarPageName;
			switch (_manager.GlobalData.CurSelectionID)
			{
			default:
				return;
			case 60001:
				tipBarPageName = "PageScenarioTipBar";
				break;
			case 60002:
				tipBarPageName = "PageScenarioTipBar_Qiandai";
				break;
			}
			UIManager.Open<PageScenarioFightMain>();
			UIManager.Open(tipBarPageName, pageScenarioTipBarOptions);
			TimerMgr.instance.Once((float t) =>
			{
				UIManager.Close(tipBarPageName);
			}, 3f);
		}
	}

	private void RegisterSettlementEvents()
	{
		if (!_settlementEventsRegistered)
		{
			_settlementEventsRegistered = true;
			_manager.RegisterEvent(EScenarioEvent.VCQuitGameSettlement, OnVCQuitGameSettlement);
			_manager.RegisterEvent(EScenarioEvent.VCSaveEndless, OnVCSaveEndless);
			_manager.RegisterEvent(EScenarioEvent.VCGoSaveEndless, OnVCGoEndless);
		}
	}

	private void UnregisterSettlementEvents()
	{
		if (_settlementEventsRegistered)
		{
			_settlementEventsRegistered = false;
			_manager.UnregisterEvent(EScenarioEvent.VCQuitGameSettlement, OnVCQuitGameSettlement);
			_manager.UnregisterEvent(EScenarioEvent.VCSaveEndless, OnVCSaveEndless);
			_manager.UnregisterEvent(EScenarioEvent.VCGoSaveEndless, OnVCGoEndless);
		}
	}

	private void StartSaveFlowOnEnter()
	{
		if (_manager.RuntimeData.PlayDone)
		{
			RefreshCanGoEndless();
			if (TryGetEmptySaveIndex(out var saveIndex))
			{
				DoSave(saveIndex, openInfoAfterSuccess: false);
			}
			else
			{
				_waitingManualSave = true;
			}
		}
	}

	private void AutoSaveOnExitIfNeeded()
	{
		if (_isFightSuccess && _manager.RuntimeData.PlayDone && !_hasSave && !_hasGivenUpSave && !_isSaving && _canGoEndless)
		{
			if (!TryGetLowestScoreSaveIndex(out var saveIndex))
			{
				MJLog.LogError("状态退出时自动存档失败：找不到可覆盖的存档位");
			}
			else
			{
				DoSave(saveIndex, openInfoAfterSuccess: false);
			}
		}
	}

	private bool TryGetEmptySaveIndex(out int saveIndex)
	{
		saveIndex = 1;
		if (!Data.TryGetCurActivitySave(out var data))
		{
			return true;
		}
		for (int i = 1; i <= _manager.GlobalData.GetMaxSaveNum; i++)
		{
			if (!data.ArchiveDic.ContainsKey(i))
			{
				saveIndex = i;
				return true;
			}
		}
		return false;
	}

	private bool TryGetLowestScoreSaveIndex(out int saveIndex)
	{
		if (TryGetEmptySaveIndex(out saveIndex))
		{
			return true;
		}
		if (!Data.TryGetCurActivitySave(out var data))
		{
			saveIndex = 1;
			return true;
		}
		ulong num = ulong.MaxValue;
		bool result = false;
		for (int i = 1; i <= _manager.GlobalData.GetMaxSaveNum; i++)
		{
			if (data.ArchiveDic.TryGetValue(i, out var value) && value.FinalScore < num)
			{
				num = value.FinalScore;
				saveIndex = i;
				result = true;
			}
		}
		return result;
	}

	private void RefreshCanGoEndless()
	{
		int activityID = _manager.RuntimeData.ActivityID;
		TDGameEventsCul data = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(activityID);
		if (data == null)
		{
			_canGoEndless = false;
			return;
		}
		int rankByScore = TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetRankByScore(activityID, _manager.RuntimeData.FinalScore);
		_canGoEndless = rankByScore >= data.endless;
	}

	private void OnVCQuitGameSettlement(EScenarioEvent id, VarList args)
	{
		if (_waitingManualSave)
		{
			if (!_hasOpenSavePage)
			{
				OnVCGoEndless(id, args);
			}
		}
		else
		{
			UIManager.Open<PageActivityScenarioMain>();
			_manager.StateMachine.ChangeState(EStateType.None);
		}
	}

	private void OnVCGoEndless(EScenarioEvent id, VarList args)
	{
		if (!_isSaving)
		{
			if (_hasSave)
			{
				PageScenarioEndlessInfoOption options = new PageScenarioEndlessInfoOption
				{
					saveId = _saveIndex
				};
				UIManager.Close(SettlementEndInfoPageName);
				_manager.StateMachine.ChangeState(EStateType.None);
				UIManager.Open(EndlessInfoPageName, options);
			}
			else
			{
				RefreshCanGoEndless();
				_waitingManualSave = true;
				_hasOpenSavePage = true;
				PageScenarioEndlessTrialSaveOptions pageScenarioEndlessTrialSaveOptions = ClassManager.Get<PageScenarioEndlessTrialSaveOptions>();
				pageScenarioEndlessTrialSaveOptions.ForSave = true;
				UIManager.Close(SettlementEndInfoPageName);
				UIManager.Open(EndlessTrialSavePageName, pageScenarioEndlessTrialSaveOptions);
			}
		}
	}

	private void OnVCSaveEndless(EScenarioEvent id, VarList args)
	{
		if (args == null || args.count < 1)
		{
			_waitingManualSave = false;
			_hasOpenSavePage = false;
			_hasGivenUpSave = true;
			_manager.StateMachine.ChangeState(EStateType.None);
		}
		else if (!_hasSave && !_isSaving)
		{
			int num = args.GetInt(0);
			if (num < 1 || num > _manager.GlobalData.GetMaxSaveNum)
			{
				MJLog.LogError("存档位非法：", num);
			}
			else
			{
				DoSave(num, openInfoAfterSuccess: true);
			}
		}
	}

	private void DoSave(int saveIndex, bool openInfoAfterSuccess)
	{
		if (!_hasSave && !_isSaving && _canGoEndless)
		{
			_saveIndex = saveIndex;
			_isSaving = true;
			_manager.Requester.ReqSaveEndlessTrail((bool success) =>
			{
				OnRspSaveEndless(success, saveIndex, openInfoAfterSuccess);
			}, saveIndex);
		}
	}

	private void OnRspSaveEndless(bool success, int saveIndex, bool openInfoAfterSuccess)
	{
		_isSaving = false;
		if (!success)
		{
			MJLog.LogError("存档失败，存档位：", saveIndex);
			return;
		}
		_hasSave = true;
		_waitingManualSave = false;
		if (_hasOpenSavePage)
		{
			UIManager.Close(EndlessTrialSavePageName);
			_hasOpenSavePage = false;
		}
		if (openInfoAfterSuccess && !_hasExitedSettlement)
		{
			PageScenarioEndlessInfoOption options = new PageScenarioEndlessInfoOption
			{
				saveId = saveIndex
			};
			UIManager.Close(SettlementEndInfoPageName);
			_manager.StateMachine.ChangeState(EStateType.None);
			UIManager.Open(EndlessInfoPageName, options);
		}
	}
}
