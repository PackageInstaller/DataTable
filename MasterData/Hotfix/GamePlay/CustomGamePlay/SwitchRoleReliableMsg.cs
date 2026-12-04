using CSnap.Core;

namespace CustomGamePlay;

public class SwitchRoleReliableMsg : BaseReliableMsg
{
	public uint RoleId;

	public override void OnReset()
	{
		RoleId = 0u;
	}
}
