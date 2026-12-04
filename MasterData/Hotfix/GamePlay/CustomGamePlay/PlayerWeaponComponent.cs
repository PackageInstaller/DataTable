using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class PlayerWeaponComponent : BaseComponent
{
	[ContainerCapcitySize(5)]
	public VersionList<uint> WeaponEntityIds = new VersionList<uint>();

	public override void OnReset()
	{
		WeaponEntityIds.Clear();
	}
}
