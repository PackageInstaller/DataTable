using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class StandalonePlayerDataComponent : BaseComponent
{
	public RoleInfo SelectRoleInfo;

	public override void OnReset()
	{
		SelectRoleInfo = null;
	}
}
