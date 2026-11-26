using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Scenario;

public class StateRaisingMainTrial : StateBase
{
	public const string Name = "StateRaisingMain";

	private bool _hasShownSweepTip;

	private int _requestedTrialStage = -1;

	public override void OnEnterScenario()
	{
		_requestedTrialStage = -1;
		_hasShownSweepTip = false;
	}

	public override void OnEnter()
	{
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCTrialOpen, OnTrialPre);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCTrialGo, OnTrialGo);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCTrialSweep, OnTrialSweep);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnDataRefresh);
		int curTrialStage = runtimeData.CurTrialStage;
		if (_requestedTrialStage != curTrialStage)
		{
			_requestedTrialStage = curTrialStage;
			requester.ReqEnterTrialDay(null);
		}
		TipShow();
	}

	public override void OnExit()
	{
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCTrialOpen, OnTrialPre);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCTrialGo, OnTrialGo);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCTrialSweep, OnTrialSweep);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnDataRefresh);
	}

	private void OnDataRefresh(EScenarioEvent id, VarList args)
	{
		if (AzurWorld.scenarioManager.StateMachine.curStateType == EStateType.StateRaisingMainTrial)
		{
			TipShow();
		}
	}

	private void TipShow()
	{
		if (AzurWorld.scenarioManager.RuntimeData.IsLastTrialDay)
		{
			ShowTip(PageScenarioTipBarOptions.EShowType.TrialDay, OnTrialDayTipClose);
		}
		else if (AzurWorld.scenarioManager.RuntimeData.CanGoSweep && !_hasShownSweepTip)
		{
			ShowTip(PageScenarioTipBarOptions.EShowType.Sweep, OnSweepTipClose);
		}
	}

	private void OnTrialDayTipClose()
	{
		if (AzurWorld.scenarioManager.RuntimeData.CanGoSweep && !_hasShownSweepTip)
		{
			ShowTip(PageScenarioTipBarOptions.EShowType.Sweep, OnSweepTipClose);
		}
		else
		{
			TryPlayLastTrialDialog();
		}
	}

	private void OnSweepTipClose()
	{
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVTrialSweepTipClosed);
		TryPlayLastTrialDialog();
	}

	private void TryPlayLastTrialDialog()
	{
		if (runtimeData.IsLastTrialDay)
		{
			AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVPlayDialog, VarList.Get().AddInt((runtimeData.ActivityID == 60001) ? 4 : 8));
		}
	}

	private void ShowTip(PageScenarioTipBarOptions.EShowType showType, Action onClose = null)
	{
		string pName;
		switch (AzurWorld.scenarioManager.RuntimeData.ActivityID)
		{
		default:
			return;
		case 60001:
			pName = "PageScenarioTipBar";
			break;
		case 60002:
			pName = "PageScenarioTipBar_Qiandai";
			break;
		}
		if (!UIManager.IsPageOpeningOrOpened(pName))
		{
			PageScenarioTipBarOptions pageScenarioTipBarOptions = ClassManager.Get<PageScenarioTipBarOptions>();
			pageScenarioTipBarOptions.ShowType = showType;
			pageScenarioTipBarOptions.OnClose = onClose;
			UIManager.Open(pName, pageScenarioTipBarOptions);
			if (showType == PageScenarioTipBarOptions.EShowType.Sweep)
			{
				_hasShownSweepTip = true;
			}
		}
	}

	private void OnTrialPre(EScenarioEvent id, VarList args)
	{
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		if (activityID != 60001 && activityID == 60002)
		{
			UIManager.Open<PageScenarioFormation_Qiandai>();
		}
		else
		{
			UIManager.Open<PageScenarioFormation>();
		}
	}

	private void OnTrialGo(EScenarioEvent id, VarList args)
	{
		machine.ChangeState(EStateType.StateFightLoading);
	}

	private void OnTrialSweep(EScenarioEvent id, VarList args)
	{
		if (!AzurWorld.scenarioManager.RuntimeData.CanGoSweep)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg("");
		}
		else
		{
			AzurWorld.scenarioManager.Requester.ActivityGrowUpTrialSweep(NetCallBack);
		}
	}

	private void NetCallBack(bool success)
	{
		if (success)
		{
			machine.ChangeState(EStateType.StateDungeonSettlement, VarList.Get() < value: true < value: true);
		}
	}
}
