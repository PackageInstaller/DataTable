using Entitas;

namespace CSnap.Client;

public abstract class AIHumanoidBaseState : IState, IResetable
{
	protected HumanoidBaseLayerFSM fsm;

	protected HumanoidFsmParameter parameter;

	public AIHumanoidBaseState()
	{
	}

	public AIHumanoidBaseState Init(HumanoidBaseLayerFSM fsm)
	{
		this.fsm = fsm;
		parameter = fsm.Parameter;
		return this;
	}

	public abstract void OnEnter(float fadeinTime = 0.25f);

	public virtual void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			UpdateBaseLayer();
		}
	}

	public abstract void OnExit();

	protected virtual bool CheckTransition()
	{
		return false;
	}

	protected virtual void UpdateBaseLayer()
	{
	}

	public void Reset()
	{
	}
}
