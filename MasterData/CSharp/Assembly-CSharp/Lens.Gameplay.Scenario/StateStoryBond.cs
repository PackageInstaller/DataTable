using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class StateStoryBond : StateBase
{
	private int storyID;

	public override void OnEnter()
	{
		TryPlayStory();
	}

	public override void OnExit()
	{
	}

	private void TryPlayStory()
	{
		if (runtimeData.storyPending.Count == 0)
		{
			machine.ChangeState(EStateType.StateMain);
			return;
		}
		storyID = runtimeData.storyPending.Dequeue();
		AzurWorld.scenarioManager.ScenarioStory.PlayStory(storyID, TryPlayStory, runtimeData.storyPending.Count > 0);
	}
}
