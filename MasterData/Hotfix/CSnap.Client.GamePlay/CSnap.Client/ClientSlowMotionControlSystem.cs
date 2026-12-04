using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientSlowMotionControlSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, ILeaveStateSystem
{
	public void EnterState()
	{
		TimeScaleComponent singletonComponent = GetWorld().GetSingletonComponent<TimeScaleComponent>();
		float timeScale = 0.2f;
		singletonComponent.SetTimeScale(timeScale);
	}

	public void LeaveState()
	{
		GetWorld().GetSingletonComponent<TimeScaleComponent>().OnReset();
	}
}
