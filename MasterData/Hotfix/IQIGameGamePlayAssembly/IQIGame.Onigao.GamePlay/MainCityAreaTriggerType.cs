using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public enum MainCityAreaTriggerType
{
	[InspectorName("离开触发")]
	Leave,
	[InspectorName("进入触发")]
	Enter,
	[InspectorName("进入离开都触发")]
	AnyWay
}
