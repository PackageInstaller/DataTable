using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public enum EBuiltinStageType
{
	None = 0,
	[InspectorName("开场表演阶段")]
	CommonIntroPerform = 50001,
	[InspectorName("获胜结束表演阶段")]
	SuccessOutroPerform = 50002,
	[InspectorName("失败结束表演阶段")]
	FailOutroPerform = 50003,
	[InspectorName("领奖阶段")]
	AcquireReward = 50004
}
