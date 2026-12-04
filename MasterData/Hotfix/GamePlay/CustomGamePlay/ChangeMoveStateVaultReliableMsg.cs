using CSnap.Core;

namespace CustomGamePlay;

public class ChangeMoveStateVaultReliableMsg : BaseReliableMsg
{
	public uint TargetEntityId;

	public VaultMoveTargetInfo Info;

	public override void OnReset()
	{
		TargetEntityId = 0u;
		Info.Reset();
	}
}
