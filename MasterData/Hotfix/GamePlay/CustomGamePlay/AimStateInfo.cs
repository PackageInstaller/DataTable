namespace CustomGamePlay;

public struct AimStateInfo
{
	public AimState curState;

	public void Reset()
	{
		curState = AimState.None;
	}
}
