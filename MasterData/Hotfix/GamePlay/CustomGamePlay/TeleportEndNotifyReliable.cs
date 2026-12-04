using CSnap.Core;

namespace CustomGamePlay;

public class TeleportEndNotifyReliable : BaseReliableMsg
{
	public uint RoleEntityId;

	public override void OnReset()
	{
		RoleEntityId = 0u;
	}
}
