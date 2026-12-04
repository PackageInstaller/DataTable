using System;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class DisplacementCurveConfig
{
	public enum EMoveRotationMode
	{
		InputRotation,
		TransformRotation,
		ControllerRotation,
		CustomRotation
	}

	public EMoveRotationMode moveRotationMode;

	[Header("朝向基于哪个平面，如果是0,0,0则直接基于空间")]
	public Vector3 baseOnPlaneNormal = Vector3.up;

	[Header("持续时间")]
	public float duration = 1f;

	[Header("强制转身")]
	public bool forceRotate;

	[Header("移动中是否能够旋转")]
	public bool CanRotateWhileMove;

	[Header("结束移动时是否继承速度")]
	public bool InheritFinalVelocity;

	[Header("位移运动曲线，time值应在0~1之间")]
	public AnimationCurve axisXCurve;

	public bool NormalzieX;

	public AnimationCurve axisYCurve;

	public bool NormalzieY;

	public AnimationCurve axisZCurve;

	public bool NormalzieZ;

	[Header("XYZ轴的缩放倍率，对锁定目标的normalizeXYZ模式无效")]
	public float3 MovementScale = new float3(1f, 1f, 1f);

	[Header("位移是否受bd buff影响，对于有锁定目标的动态位移，恒定不会受buff影响")]
	public bool AffectedByBuff = true;
}
