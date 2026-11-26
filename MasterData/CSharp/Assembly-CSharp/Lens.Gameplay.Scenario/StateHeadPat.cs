using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class StateHeadPat : StateBase
{
	public override void OnEnter()
	{
		AzurWorld.scenarioManager.ScenarioStage.Play("caressstart");
	}

	public override void OnExit()
	{
		AzurWorld.scenarioManager.ScenarioStage.Play("idle");
	}
}
