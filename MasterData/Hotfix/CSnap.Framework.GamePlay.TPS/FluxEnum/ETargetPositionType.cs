using System;

namespace FluxEnum;

[Serializable]
public enum ETargetPositionType
{
	InitByOwner,
	WorldPos,
	CurrentTarget,
	PointDistribution,
	PointDistributionData
}
