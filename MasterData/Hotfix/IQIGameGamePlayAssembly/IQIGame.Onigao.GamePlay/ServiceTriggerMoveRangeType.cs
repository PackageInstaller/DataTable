using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public enum ServiceTriggerMoveRangeType
{
	[InspectorName("接近触发")]
	Approach,
	[InspectorName("远离触发")]
	FarAway,
	[InspectorName("接近远离都触发")]
	AnyWay
}
