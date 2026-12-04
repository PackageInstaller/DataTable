using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class PlayerRoleConfigComponent : BaseComponent
{
	public VersionList<RoleInfo> RoleDatas = new VersionList<RoleInfo>(4);

	public int initRoleIndex;

	public override void OnReset()
	{
		initRoleIndex = 0;
		RoleDatas.Clear();
	}
}
