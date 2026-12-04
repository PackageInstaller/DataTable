using Entitas;

namespace CSnap.Client;

public class StateBase : IState, IResetable
{
	public float elapsedTime;

	public virtual void OnEnter(float fadeinTime = 0.25f)
	{
		elapsedTime = 0f;
	}

	public virtual void OnUpdate(float deltaTime)
	{
		elapsedTime += deltaTime;
	}

	public virtual void OnExit()
	{
		elapsedTime = 0f;
	}

	public void Reset()
	{
	}
}
