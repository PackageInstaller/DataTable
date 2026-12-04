using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class PlayerRoleComponent : BaseComponent
{
	public VersionList<uint> RoleEntityIds = new VersionList<uint>();

	public override void OnReset()
	{
		RoleEntityIds.Clear();
	}
}
