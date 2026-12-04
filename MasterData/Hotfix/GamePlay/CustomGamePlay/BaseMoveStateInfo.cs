namespace CustomGamePlay;

public struct BaseMoveStateInfo
{
	public uint TargetEntityId;

	public uint CasterEntityId;

	public uint MoveConfigId;

	public void Reset()
	{
		TargetEntityId = 0u;
		CasterEntityId = 0u;
		MoveConfigId = 0u;
	}
}
