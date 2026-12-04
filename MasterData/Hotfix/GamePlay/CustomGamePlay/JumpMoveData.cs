using UnityEngine;

namespace CustomGamePlay;

public struct JumpMoveData
{
	[Tooltip("如果当前处于下落中，是否至少将跳跃速度重置到JumpSpeed，false的话速度则是基于伽罗速度+jumpSpeed")]
	public bool OverrideFallingSpeed = false;

	public float JumpSpeed = 0f;

	[Header("起跳阶段（真正跳跃起来之前）的时间")]
	public float JumpStartPhaseTime = 0.2f;

	[HideInInspector]
	public float ContinuousJumpCoolDownTime = 0.3f;

	public JumpMoveData()
	{
	}
}
