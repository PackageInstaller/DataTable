namespace Lens.Gameplay.Scenario;

public class StateMain : StateBase
{
	public override void OnEnter()
	{
		Transaction();
	}

	public override void OnExit()
	{
	}

	private void Transaction()
	{
		_ = machine.prevStateType;
		EStateType type;
		if (runtimeData.PlayDone)
		{
			type = EStateType.StateGamePlaySettlement;
		}
		else if (runtimeData.IsLastTrialDay && runtimeData.LastTrialID == 0)
		{
			type = ((runtimeData.storyPending.Count <= 0) ? EStateType.StateEndingSelect : EStateType.StateStoryBond);
		}
		else if (runtimeData.PendingDayChange)
		{
			type = ((runtimeData.storyPending.Count <= 0) ? EStateType.StateDayChange : EStateType.StateStoryBond);
		}
		else if (runtimeData.IsInTrial)
		{
			type = EStateType.StateRaisingMainTrial;
		}
		else
		{
			type = ((runtimeData.TravalCount <= 0 && runtimeData.LastEventID == 0) ? EStateType.StateRaisingMainTrain : EStateType.StateTravelReady);
		}
		machine.ChangeState(type);
	}
}
