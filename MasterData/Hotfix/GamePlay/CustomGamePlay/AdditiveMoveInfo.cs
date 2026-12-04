using Entitas;

namespace CustomGamePlay;

public struct AdditiveMoveInfo(uint targetEntityID, uint casterEntityID, uint moveConfigId = 0u) : IResetable
{
	public uint TargetEntityID = targetEntityID;

	public uint CasterEntityID = casterEntityID;

	public uint MoveConfigId = moveConfigId;

	public uint Priority = 0u;

	public void Reset()
	{
		OnReset();
	}

	private void OnReset()
	{
		TargetEntityID = 0u;
		CasterEntityID = 0u;
		MoveConfigId = 0u;
		Priority = 0u;
	}
}
