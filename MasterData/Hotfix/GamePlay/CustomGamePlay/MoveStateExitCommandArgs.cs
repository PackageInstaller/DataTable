namespace CustomGamePlay;

public class MoveStateExitCommandArgs : PassiveCommandArgs
{
	public int MoveStateIndex;

	public MoveStateExitCommandArgs()
	{
		OwnerCommandID = CommandID.EOnMoveStateExit;
	}

	public void Init(int moveStateIndex)
	{
		MoveStateIndex = moveStateIndex;
	}

	public override void OnReset()
	{
		base.OnReset();
		MoveStateIndex = 0;
	}
}
