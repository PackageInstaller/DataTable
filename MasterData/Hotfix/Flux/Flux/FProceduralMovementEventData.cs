using System;
using CustomGamePlay;
using UnityEngine;

namespace Flux;

[Serializable]
public struct FProceduralMovementEventData
{
	[Header("持续时间")]
	public float duration;

	[Header("旋转方式")]
	public DisplacementCurveConfig.EMoveRotationMode RotationMode;

	[Header("位移运动曲线，time值应在0~1之间")]
	[Header("X曲线")]
	public AnimationCurve axisXCurve;

	[Header("X曲线是否归一化处理（1表示100%的相对距离）")]
	public bool NormalzieX;

	[Header("Y曲线")]
	public AnimationCurve axisYCurve;

	[Header("Y曲线是否归一化处理（1表示100%的相对距离）")]
	public bool NormalzieY;

	[Header("Z曲线")]
	public AnimationCurve axisZCurve;

	[Header("Z曲线是否归一化处理（1表示100%的相对距离）")]
	public bool NormalzieZ;
}
