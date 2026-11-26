namespace Azur.Gameplay.Timeline;

public interface IStateMachineRuntime
{
	string GetCurrentStateName();

	float GetTransitionProgress();
}
