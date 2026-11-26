using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ERotationBlendType
{
	[InspectorName("Aim目标融合")]
	LookAtBlend,
	[InspectorName("旋转角度融合")]
	RotationBlend,
	[InspectorName("视野内目标融合，视野外旋转融合")]
	Auto
}
