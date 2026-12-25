namespace BlackJack.ProjectU.Utility;

public class EasyStateMachine
{
	public EasyState CurrentState { get; set; }

	public EasyState PreState { get; set; }

	public void ChangeStateTo(EasyState p1)
	{
		if (p1 != null && p1 != CurrentState)
		{
			PreState = CurrentState;
			if (PreState != null)
			{
				PreState.OnExit();
			}
			CurrentState = p1;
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
