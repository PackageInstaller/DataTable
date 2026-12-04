using CSnap.Core;

namespace CustomGamePlay;

public class ClientCancelAbilityReliable : BaseReliableMsg
{
	public uint TargetEntityID;

	public uint CasterEntityID;

	public int AbilityID;

	public override void OnReset()
	{
		TargetEntityID = 0u;
		CasterEntityID = 0u;
		AbilityID = 0;
	}
}
