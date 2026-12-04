using System;
using System.Collections.Generic;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class VaultMoveTarget
{
	[Header("XZ平面上速度变化的快慢")]
	[Tooltip("速度curve应该是一个归一化的曲线，只代表了速度变化的快慢")]
	public AnimationCurve speedCurveOnXZ = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	[Header("Y轴上速度变化的快慢")]
	[Tooltip("速度curve应该是一个归一化的曲线，只代表了速度变化的快慢")]
	public AnimationCurve speedCurveOnY = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	[Header("旋转速度变化的快慢")]
	[Tooltip("速度curve应该是一个归一化的曲线，只代表了速度变化的快慢")]
	public AnimationCurve speedCurveOnRotation = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	[Header("不同高度对应的运动时间")]
	[SerializeField]
	public List<ObstacleHeight> obstacleType = new List<ObstacleHeight>
	{
		ObstacleHeight.Low,
		ObstacleHeight.Medium,
		ObstacleHeight.High
	};

	[SerializeField]
	public List<float> moveTime = new List<float> { 0.1f, 0.1f, 0.1f };

	[HideInInspector]
	public float3 targetPoint;

	[HideInInspector]
	public quaternion targetRotation;
}
