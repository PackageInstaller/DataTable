namespace CustomGamePlay;

public class OutAIStateCommandArgs : PassiveCommandArgs
{
	public int AIStateIndex;

	public OutAIStateCommandArgs()
	{
		OwnerCommandID = CommandID.EOutAIState;
	}

	public void Init(int stateIndex)
	{
		AIStateIndex = stateIndex;
	}

	public override void OnReset()
	{
		base.OnReset();
		AIStateIndex = 0;
	}
}
