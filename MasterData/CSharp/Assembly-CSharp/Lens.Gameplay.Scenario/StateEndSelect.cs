using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.EndingSelection;

namespace Lens.Gameplay.Scenario;

public class StateEndSelect : StateBase
{
	public override void OnEnter()
	{
		runtimeData.PendingDayChange = false;
		PageScenarioEndingSelectionOption pageScenarioEndingSelectionOption = ClassManager.Get<PageScenarioEndingSelectionOption>();
		pageScenarioEndingSelectionOption.OnClose = OnPageClose;
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
		{
			UIManager.Open<PageScenarioEndingSelection>(pageScenarioEndingSelectionOption);
		}
		else if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60002)
		{
			UIManager.Open<PageScenarioEndingSelection_Qiandai>(pageScenarioEndingSelectionOption);
		}
	}

	public override void OnExit()
	{
	}

	private void OnPageClose()
	{
		machine.ChangeState(EStateType.StateRaisingMainTrial);
	}
}
