using System;

namespace FluxEnum;

[Serializable]
public enum ETransformType
{
	InitByOwner,
	FollowOwner,
	WorldPos,
	InitByFirePoint,
	FollowFirePoint,
	PointDistributeAsTargetAndFirePointAsStart,
	FollowFirePointOffset
}
