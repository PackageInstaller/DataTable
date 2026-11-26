using System;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.RotateLight;

[Flags]
public enum EPointState
{
	[InspectorName("未激活")]
	None = 0,
	[InspectorName("被照射")]
	Light = 1,
	[InspectorName("已激活")]
	Active = 2
}
