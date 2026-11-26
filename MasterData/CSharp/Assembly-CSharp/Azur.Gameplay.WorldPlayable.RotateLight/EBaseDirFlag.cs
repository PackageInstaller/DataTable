using System;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.RotateLight;

[Flags]
public enum EBaseDirFlag
{
	[InspectorName("不可旋转")]
	None = 0,
	[InspectorName("左旋转")]
	Left = 1,
	[InspectorName("右旋转")]
	Right = 2,
	[InspectorName("双向旋转")]
	All = Left | Right
}
