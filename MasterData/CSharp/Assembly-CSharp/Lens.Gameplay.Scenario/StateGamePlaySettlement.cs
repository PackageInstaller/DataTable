using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Scenario;

namespace Lens.Gameplay.Scenario;

public class StateGamePlaySettlement : StateBase
{
	private bool _isFightSuccess;

	private int _saveIndex;

	private bool _canGoEndless;

	private bool _hasSave;

	private bool _hasGivenUpSave;

	private bool _isSaving;

	private bool _waitingManualSave;

	private bool _hasOpenSavePage;

	private bool _hasExited;

	private string SettlementEndInfoPageName
	{
		get
		{
			if (AzurWorld.scenarioManager.RuntimeData.ActivityID != 60002)
			{
				return "PageScenarioSettlementEndInfo";
			}
			return "PageScenarioSettlementEndInfo_Qiandai";
		}
	}

	private string EndlessTrialSavePageName
	{
		get
		{
			if (AzurWorld.scenarioManager.RuntimeData.ActivityID != 60002)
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
			if (AzurWorld.scenarioManager.RuntimeData.ActivityID != 60002)
			{
				return "PageScenarioEndlessInfo";
			}
			return "PageScenarioEndlessInfo_Qiandai";
		}
	}

	public override void OnEnter()
	{
		InitState();
		RegisterEvents();
		if (AzurWorld.scenarioManager.RuntimeData.PlayDone)
		{
			_isFightSuccess = true;
			OpenSuccessFlow();
		}
	}

	public override void OnEnter(VarList varList)
	{
		InitState();
		RegisterEvents();
		_isFightSuccess = varList.GetBool(0);
		if (_isFightSuccess)
		{
			OpenSuccessFlow();
		}
		else
		{
			OpenFailureFlow();
		}
	}

	public override void OnExit()
	{
		_hasExited = true;
		UnregisterEvents();
		AutoSaveOnExitIfNeeded();
		_saveIndex = 0;
		_waitingManualSave = false;
		_hasOpenSavePage = false;
		AzurWorld.scenarioManager.SettlementScenario();
	}

	private void InitState()
	{
		_hasExited = false;
		_hasSave = false;
		_hasGivenUpSave = false;
		_isSaving = false;
		_waitingManualSave = false;
		_hasOpenSavePage = false;
		_saveIndex = 0;
		_canGoEndless = false;
	}

	private void RegisterEvents()
	{
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCQuitGameSettlement, OnVCQuitGameSettlement);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCSaveEndless, OnVCSaveEndless);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCGoSaveEndless, OnVCGoEndless);
	}

	private void UnregisterEvents()
	{
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCQuitGameSettlement, OnVCQuitGameSettlement);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCSaveEndless, OnVCSaveEndless);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCGoSaveEndless, OnVCGoEndless);
	}

	private void OpenSuccessFlow()
	{
		UIManager.Open(SettlementEndInfoPageName);
		StartSaveFlowOnEnter();
	}

	private void StartSaveFlowOnEnter()
	{
		if (!AzurWorld.scenarioManager.RuntimeData.PlayDone)
		{
			_canGoEndless = false;
			return;
		}
		RefreshCanGoEndless();
		if (_canGoEndless)
		{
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
		if (_isFightSuccess && AzurWorld.scenarioManager.RuntimeData.PlayDone && !_hasSave && !_hasGivenUpSave && !_isSaving && _canGoEndless)
		{
			if (!TryGetLowestScoreSaveIndex(out var saveIndex))
			{
				MJLog.LogError("退出时自动存档失败：找不到可覆盖的存档位");
			}
			else
			{
				DoSave(saveIndex, openInfoAfterSuccess: false);
			}
		}
	}

	private void OpenFailureFlow()
	{
		OnFailureGo();
	}

	private void OnFailureGo()
	{
		UIManager.Open<PageActivityScenarioMain>();
		PageScenarioTipBarOptions pageScenarioTipBarOptions = ClassManager.Get<PageScenarioTipBarOptions>();
		pageScenarioTipBarOptions.ShowType = PageScenarioTipBarOptions.EShowType.Fail;
		pageScenarioTipBarOptions.OnClose = () =>
		{
			machine.ChangeState(EStateType.None);
		};
		ShowTipBar(pageScenarioTipBarOptions);
	}

	private void ShowTipBar(PageScenarioTipBarOptions op)
	{
		switch (AzurWorld.scenarioManager.RuntimeData.ActivityID)
		{
		case 60001:
			UIManager.Open<PageScenarioTipBar>(op);
			break;
		case 60002:
			UIManager.Open<PageScenarioTipBar_Qiandai>(op);
			break;
		}
	}

	private bool TryGetEmptySaveIndex(out int saveIndex)
	{
		saveIndex = 1;
		int getMaxSaveNum = AzurWorld.scenarioManager.GlobalData.GetMaxSaveNum;
		if (!AzurWorld.scenarioManager.EndlessTrial.Data.TryGetCurActivitySave(out var data))
		{
			return true;
		}
		for (int i = 1; i <= getMaxSaveNum; i++)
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
		int getMaxSaveNum = AzurWorld.scenarioManager.GlobalData.GetMaxSaveNum;
		if (!AzurWorld.scenarioManager.EndlessTrial.Data.TryGetCurActivitySave(out var data))
		{
			saveIndex = 1;
			return true;
		}
		ulong num = ulong.MaxValue;
		bool result = false;
		for (int i = 1; i <= getMaxSaveNum; i++)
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
		int endless = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(AzurWorld.scenarioManager.RuntimeData.ActivityID).endless;
		ulong finalScore = AzurWorld.scenarioManager.RuntimeData.FinalScore;
		int num = 0;
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		foreach (KeyValuePair<int, TDGameEventsCulFinalrecord> item in TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance())
		{
			if (activityID == item.Value.activityid)
			{
				int needScore = item.Value.needScore;
				int rating = item.Value.rating;
				if (finalScore >= (ulong)needScore && rating > num)
				{
					num = rating;
				}
			}
		}
		_canGoEndless = num >= endless;
	}

	private void OnVCQuitGameSettlement(EScenarioEvent id, VarList args)
	{
		UIManager.Open<PageActivityScenarioMain>();
		machine.ChangeState(EStateType.None);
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
				CloseSettlementEndInfoPageForEndlessSave();
				machine.ChangeState(EStateType.None);
				UIManager.Open(EndlessInfoPageName, options);
			}
			else
			{
				RefreshCanGoEndless();
				_waitingManualSave = true;
				_hasOpenSavePage = true;
				PageScenarioEndlessTrialSaveOptions pageScenarioEndlessTrialSaveOptions = ClassManager.Get<PageScenarioEndlessTrialSaveOptions>();
				pageScenarioEndlessTrialSaveOptions.ForSave = true;
				CloseSettlementEndInfoPageForEndlessSave();
				UIManager.Open(EndlessTrialSavePageName, pageScenarioEndlessTrialSaveOptions);
			}
		}
	}

	private void CloseSettlementEndInfoPageForEndlessSave()
	{
		if (UIManager.GetPage(SettlementEndInfoPageName) is PageScenarioSettlementEndInfo pageScenarioSettlementEndInfo)
		{
			pageScenarioSettlementEndInfo.PrepareForEndlessSaveClose();
		}
		UIManager.Close(SettlementEndInfoPageName);
	}

	private void OnVCSaveEndless(EScenarioEvent id, VarList args)
	{
		if (args == null || args.count < 1)
		{
			_waitingManualSave = false;
			_hasOpenSavePage = false;
			_hasGivenUpSave = true;
			machine.ChangeState(EStateType.None);
		}
		else if (!_hasSave && !_isSaving)
		{
			int num = args.GetInt(0);
			if (!IsValidSaveIndex(num))
			{
				MJLog.LogError("存档位非法：", num);
				return;
			}
			_saveIndex = num;
			DoSave(num, openInfoAfterSuccess: true);
		}
	}

	private bool IsValidSaveIndex(int saveIndex)
	{
		if (saveIndex >= 1)
		{
			return saveIndex <= AzurWorld.scenarioManager.GlobalData.GetMaxSaveNum;
		}
		return false;
	}

	private void DoSave(int saveIndex, bool openInfoAfterSuccess)
	{
		if (!_hasSave && !_isSaving && _canGoEndless)
		{
			_saveIndex = saveIndex;
			_isSaving = true;
			AzurWorld.scenarioManager.Requester.ReqSaveEndlessTrail((bool success) =>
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
		if (openInfoAfterSuccess && !_hasExited)
		{
			PageScenarioEndlessInfoOption options = new PageScenarioEndlessInfoOption
			{
				saveId = saveIndex
			};
			machine.ChangeState(EStateType.None);
			UIManager.Open(EndlessInfoPageName, options, (bool b) =>
			{
				UIManager.Close(SettlementEndInfoPageName);
			});
		}
	}
}
