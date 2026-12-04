namespace CustomGamePlay;

public class EnterAIStateCommandArgs : PassiveCommandArgs
{
	public int AIStateIndex;

	public EnterAIStateCommandArgs()
	{
		OwnerCommandID = CommandID.EEnterAIState;
	}

	public void Init(int aiStateIndex)
	{
		AIStateIndex = aiStateIndex;
	}

	public override void OnReset()
	{
		AIStateIndex = 0;
	}
}
