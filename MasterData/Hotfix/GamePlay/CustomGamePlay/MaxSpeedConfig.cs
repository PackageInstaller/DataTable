using System;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class MaxSpeedConfig
{
	public const float LerpSpeed = 4f;

	[Header("向前最大移动速度(m/s)")]
	[Min(0f)]
	public float maxSpeedForward = 5f;

	[Header("向后最大移动速度(m/s)")]
	[Min(0f)]
	public float maxSpeedBackward = 5f;

	[Header("向左向右最大移动速度(m/s)")]
	[Min(0f)]
	public float maxSpeedLeftRight = 5f;

	public MaxSpeedConfig()
	{
	}

	public MaxSpeedConfig(MaxSpeedConfig source)
	{
		maxSpeedForward = source.maxSpeedForward;
		maxSpeedBackward = source.maxSpeedBackward;
		maxSpeedLeftRight = source.maxSpeedLeftRight;
	}

	public void LerpTo(MaxSpeedConfig targetConfig, float deltaTime)
	{
		maxSpeedForward = math.lerp(maxSpeedForward, targetConfig.maxSpeedForward, deltaTime * 4f);
		maxSpeedBackward = math.lerp(maxSpeedBackward, targetConfig.maxSpeedBackward, deltaTime * 4f);
		maxSpeedLeftRight = math.lerp(maxSpeedLeftRight, targetConfig.maxSpeedLeftRight, deltaTime * 4f);
	}

	public float GetDirectionSpeed(EMovementDirection movementDirection)
	{
		float num = 0f;
		return movementDirection switch
		{
			EMovementDirection.Forward => maxSpeedForward, 
			EMovementDirection.Backward => maxSpeedBackward, 
			_ => maxSpeedLeftRight, 
		};
	}
}
