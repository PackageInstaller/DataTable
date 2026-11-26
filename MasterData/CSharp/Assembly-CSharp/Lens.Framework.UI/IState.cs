namespace Lens.Framework.UI;

public interface IState
{
	void SetStateMachine(StackStateMachine stackStateMachine)
	{
	}

	void OnEnter(TransitionReason reason)
	{
	}

	void OnPause(TransitionReason reason)
	{
	}

	void OnResume(TransitionReason reason)
	{
	}

	void OnExit(TransitionReason reason)
	{
	}

	string GetName()
	{
		return GetType().Name;
	}
}
