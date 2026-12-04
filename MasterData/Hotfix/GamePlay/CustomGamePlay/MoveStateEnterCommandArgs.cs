namespace CustomGamePlay;

public class MoveStateEnterCommandArgs : PassiveCommandArgs
{
	public int MoveStateIndex;

	public MoveStateEnterCommandArgs()
	{
		OwnerCommandID = CommandID.EOnMoveStateEnter;
	}

	public void Init(int index)
	{
		MoveStateIndex = index;
	}

	public override void OnReset()
	{
		MoveStateIndex = 0;
	}
}
