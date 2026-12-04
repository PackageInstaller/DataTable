using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class WeaponTagComponent : BaseComponent
{
	public uint WeaponId;

	public override void OnReset()
	{
		WeaponId = 0u;
	}
}
