namespace CustomGamePlay;

public class SwitchRoleCommandArgs : PassiveCommandArgs
{
	public uint CurrentRoleID;

	public SwitchRoleCommandArgs()
	{
		OwnerCommandID = CommandID.ESwitchRole;
	}

	public void Init(uint RoleID)
	{
		CurrentRoleID = RoleID;
	}

	public override void OnReset()
	{
		CurrentRoleID = 0u;
	}
}
