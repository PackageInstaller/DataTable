using System;

namespace FluxEnum;

[Serializable]
public enum ESpawnPositionType
{
	InitByOwner,
	FollowOwner,
	WorldPos,
	InitByFirePoint,
	FollowFirePoint,
	PointDistribution,
	CurrentTarget,
	PointDistributionData
}
