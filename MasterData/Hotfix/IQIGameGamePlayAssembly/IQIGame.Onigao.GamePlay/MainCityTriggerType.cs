using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public enum MainCityTriggerType
{
	[InspectorName("交互")]
	Interact = 1,
	[InspectorName("靠近远离")]
	MoveInRange,
	[InspectorName("气泡结束")]
	SpeechBubbleEnd,
	[InspectorName("寻路结束")]
	NavigationArrived,
	[InspectorName("区域触发")]
	Area
}
