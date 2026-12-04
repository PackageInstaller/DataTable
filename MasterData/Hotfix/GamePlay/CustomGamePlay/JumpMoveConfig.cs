using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "JumpMoveConfig.asset", menuName = "移动配置/基础移动配置/JumpMoveConfig")]
public class JumpMoveConfig : CommonMovementConfigBase
{
	[Tooltip("如果当前处于下落中，是否至少将跳跃速度重置到JumpSpeed，false的话速度则是基于伽罗速度+jumpSpeed")]
	public bool OverrideFallingSpeed;

	public float JumpSpeed;

	[Header("起跳阶段（真正跳跃起来之前）的时间")]
	public float JumpStartPhaseTime = 0.2f;

	[HideInInspector]
	public float ContinuousJumpCoolDownTime = 0.3f;

	public override byte eMoveState => 2;
}
