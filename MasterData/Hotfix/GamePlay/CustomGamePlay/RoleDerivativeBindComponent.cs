using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class RoleDerivativeBindComponent : BaseComponent
{
	public VersionList<uint> MinionEntityIdList = new VersionList<uint>();

	public VersionList<uint> ObstacleEntityIdList = new VersionList<uint>();

	[DontSerialize]
	public Dictionary<int, List<uint>> SpawnedObstacleItemDict = new Dictionary<int, List<uint>>();

	public override void OnReset()
	{
		MinionEntityIdList.Clear();
		ObstacleEntityIdList.Clear();
	}
}
