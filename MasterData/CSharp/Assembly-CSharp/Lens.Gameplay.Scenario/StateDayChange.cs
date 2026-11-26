using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Scenario;

public class StateDayChange : StateBase
{
	public override void OnEnter()
	{
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60002)
		{
			UIManager.Open<PageRaisingScenarioDayChange_QianDai>();
		}
		else
		{
			UIManager.Open<PageRaisingScenarioDayChange>();
		}
	}

	public override void OnExit()
	{
		AzurWorld.scenarioManager.RuntimeData.PendingDayChange = false;
		UIManager.Close<PageRaisingScenarioDayChange>();
		UIManager.Close<PageRaisingScenarioDayChange_QianDai>();
	}
}
