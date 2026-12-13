namespace BlackJack.ProjectU.Utility;

public class EasyStateMachine
{
	public EasyState CurrentState { get; set; }

	public EasyState PreState { get; set; }

	public void ChangeStateTo(EasyState _1)
	{
		if (_1 != null && _1 != CurrentState)
		{
			PreState = CurrentState;
			if (PreState != null)
			{
				PreState.OnExit();
			}
			CurrentState = _1;
			CurrentState.OnEnter();
		}
	}

	public void Update()
	{
		if (CurrentState != null)
		{
			CurrentState.OnUpdate();
		}
	}
}
