using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public abstract class StateBase
{
	protected StateMachine machine => AzurWorld.scenarioManager.StateMachine;

	protected RuntimeData runtimeData => AzurWorld.scenarioManager.RuntimeData;

	protected NetRequester requester => AzurWorld.scenarioManager.Requester;

	public abstract void OnEnter();

	public virtual void OnEnter(VarList varList)
	{
		OnEnter();
	}

	public abstract void OnExit();

	public virtual void OnEnterScenario()
	{
	}

	public virtual void OnExitScenario()
	{
	}

	public virtual void Destroy()
	{
	}
}
