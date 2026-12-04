using CSnap.Core;

public class TauntBasedTargetNotifyReliable : BaseReliableMsg
{
	public uint TargetEntityId;

	public uint OwnerEntityId;

	public override void OnReset()
	{
		TargetEntityId = 0u;
		OwnerEntityId = 0u;
	}
}
