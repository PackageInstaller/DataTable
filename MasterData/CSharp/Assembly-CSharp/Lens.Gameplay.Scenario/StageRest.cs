using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public class StageRest : StateBase
{
	private int oldStamina;

	private int oldCurrency;

	public override void OnEnter()
	{
		oldStamina = AzurWorld.scenarioManager.RuntimeData.Stamina;
		oldCurrency = AzurWorld.scenarioManager.RuntimeData.Currency;
		AzurWorld.scenarioManager.Requester.ActivityGrowUpRestReq(OnActivityGrowUpRestRsp);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCRestResult, ResetResult);
	}

	public override void OnExit()
	{
		UIManager.Close<PageScenarioTipBar>();
		if (UIManager.IsPageShowed("pageScenarioRest"))
		{
			UIManager.Close("pageScenarioRest");
		}
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCRestResult, ResetResult);
	}

	private void ResetResult(EScenarioEvent id, VarList args)
	{
		AzurWorld.scenarioManager.Requester.ActivityGrowUpRestInteractSubmitReq(OnActivityGrowUpRestInteractSubmitRsp, args.GetBool(0));
	}

	private void OnActivityGrowUpRestRsp(int errorCode, object msgData)
	{
		if (errorCode != 0)
		{
			machine.ChangeState(EStateType.StateMain);
			return;
		}
		CSActivityGrowUpRestRsp cSActivityGrowUpRestRsp = msgData as CSActivityGrowUpRestRsp;
		if (cSActivityGrowUpRestRsp.activityId != AzurWorld.scenarioManager.RuntimeData.ActivityID)
		{
			return;
		}
		if (cSActivityGrowUpRestRsp.restId == 3)
		{
			if (cSActivityGrowUpRestRsp.activityId == 60001)
			{
				UIManager.Open("pageScenarioRest");
			}
			else
			{
				AzurWorld.scenarioManager.Requester.ActivityGrowUpRestInteractSubmitReq(OnActivityGrowUpRestInteractSubmitRsp, hasReward: false);
			}
			return;
		}
		PageScenarioTipBarOptions pageScenarioTipBarOptions = ClassManager.Get<PageScenarioTipBarOptions>();
		pageScenarioTipBarOptions.OldStamina = oldStamina;
		pageScenarioTipBarOptions.OldCurrency = oldCurrency;
		pageScenarioTipBarOptions.ShowType = PageScenarioTipBarOptions.EShowType.Rest;
		pageScenarioTipBarOptions.OnClose = () =>
		{
			machine.ChangeState(EStateType.StateMain);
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

	private void OnActivityGrowUpRestInteractSubmitRsp(int errorCode, object msgData)
	{
		if (errorCode == 0 && (msgData as CSActivityGrowUpRestRsp).activityId == AzurWorld.scenarioManager.RuntimeData.ActivityID)
		{
			PageScenarioTipBarOptions pageScenarioTipBarOptions = ClassManager.Get<PageScenarioTipBarOptions>();
			pageScenarioTipBarOptions.OldStamina = oldStamina;
			pageScenarioTipBarOptions.OldCurrency = oldCurrency;
			pageScenarioTipBarOptions.ShowType = PageScenarioTipBarOptions.EShowType.Rest;
			pageScenarioTipBarOptions.OnHitAreaClick = () =>
			{
				AzurWorld.scenarioManager.StateMachine.ChangeState(EStateType.StateMain);
			};
			ShowTipBar(pageScenarioTipBarOptions);
		}
	}
}
