using System;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct CustomDisplacementCurveStruct
{
	[Header("位移是否具有目标")]
	public bool HasTarget;

	[Header("位移的目标transform")]
	public float3 TargetLocation;

	[Header("指定运动方向")]
	public float3 customMoveRotationEuler;

	[Header("位移缩放")]
	public float3 movementScale;

	[Header("位移时间")]
	public float Duration;

	[Header("附加被动组")]
	public int PassiveGroupId;

	public void Reset()
	{
		movementScale = float3.zero;
		Duration = 0f;
		PassiveGroupId = 0;
		customMoveRotationEuler = float3.zero;
		TargetLocation = float3.zero;
		HasTarget = false;
	}
}
