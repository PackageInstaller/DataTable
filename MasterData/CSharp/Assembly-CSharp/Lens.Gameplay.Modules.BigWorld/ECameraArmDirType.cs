using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ECameraArmDirType
{
	[InspectorName("当前时刻相机朝向")]
	Current,
	[InspectorName("实时相机朝向")]
	ContinuousCurrent,
	[InspectorName("目标旋转 + 偏移")]
	FixedTargetDirection,
	[InspectorName("指定角度")]
	FixedDirection
}
