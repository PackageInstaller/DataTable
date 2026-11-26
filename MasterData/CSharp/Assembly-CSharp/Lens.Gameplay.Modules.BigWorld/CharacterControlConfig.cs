using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CharacterControlConfig : ScriptableObject
{
	[Tooltip("每秒旋转变化量（度/秒）")]
	public float rotationRate;

	[Tooltip("低速旋转变化量（度/秒）")]
	public float lowSpeedRotationRate;

	[Tooltip("疾跑转身旋转的变化量(度/秒) ")]
	public float fastRunTurnBackRotationRate;

	[Tooltip("每秒旋转回正变化量（度/秒）")]
	public float rotationResetRate;

	[Tooltip("每秒动画旋转角度变化量（度/秒）")]
	public float animRotationAngleRate;

	[Tooltip("飞行坐骑冲刺动画融合时间")]
	public float sprintTransientTime;

	[Tooltip("疾跑转身锁住旋转的时间(秒)")]
	public float fastRunTurnBackLockRotateTime;

	[Tooltip("动画旋转角比例Limit(度)")]
	public float animRotationLimitAngle;

	[Tooltip("转身角度（度）")]
	public float turnAngle;

	[Tooltip("游泳转身角度（度）")]
	public float swimTurnAngle;

	[Tooltip("上下坡动画角度的变化量（度/秒）")]
	public float slopRotationAngle;

	[Tooltip("疾跑速度变化量")]
	public float runningSpeedDelta;

	[Space(15f)]
	[Tooltip("行走时的最大地面速度.\n也决定了下落时的最大横向速度.")]
	public float maxWalkSpeed;

	[Tooltip("当模拟摇杆倾斜最小时，我们应该加速到的行走地面速度.")]
	public float minAnalogWalkSpeed;

	[Tooltip("最大加速度（速度变化率）.")]
	public float maxAcceleration;

	[Tooltip("当行走时没有加速的时候减速.\n这是一个直接降低速度的恒定反作用力.")]
	public float brakingDecelerationWalking;

	[Tooltip("影响移动控制的设置.\n较高的值允许更快地改变方向.\n如果useSeparateBrakingFriction为false,也会影响刹车时更快停止的能力（当加速度为零时.")]
	public float groundFriction;

	[Space(15f)]
	[Tooltip("角色下落时能达到的最大垂直速度. Eg: Terminal velocity.")]
	public float maxFallSpeed;

	[Tooltip("下落且没有加速度时的横向减速.")]
	public float brakingDecelerationFalling;

	[Tooltip("下落时适用于横向运动的摩擦力. \n如果useSeparateBrakingFriction是false的，也会影响到刹车时更快地停止的能力（只要加速度为零）.")]
	public float fallingLateralFriction;

	[Range(0f, 1f)]
	[Tooltip("下落时，角色可用的横向移动控制量.\n0 = no control, 1 = 最大加速度下的完全控制.")]
	public float airControl;

	[Space(15f)]
	[Tooltip("最大飞行速度.")]
	public float maxFlySpeed;

	[Tooltip("飞行时减速且未应用加速.")]
	public float brakingDecelerationFlying;

	[Tooltip("飞行时应用于运动的摩擦力.")]
	public float flyingFriction;

	[Space(15f)]
	[Tooltip("如果为 True，则此角色能够在流体体积中游泳或移动.")]
	public bool canEverSwim;

	[Tooltip("最大游泳速度.")]
	public float maxSwimSpeed;

	[Tooltip("游泳时减速且不应用加速.")]
	public float brakingDecelerationSwimming;

	[Tooltip("游泳时加速度（速度变化率）.")]
	public float swimmingMaxAcceleration;

	[Tooltip("游泳时应用于运动的摩擦力.")]
	public float swimmingFriction;

	[Tooltip("水的浮力比率。1=中性浮力，0=无浮力.")]
	public float buoyancy;

	[Tooltip("留在水下的比例,按人物碰撞体高度的比例")]
	public float underWaterRatio;

	[Tooltip("可以游泳的水深的比例，按人物碰撞体高度的比例")]
	public float swimmingDepthRatio;

	[Tooltip("离开游泳的水深比例，按人物碰撞体高度的比例")]
	public float leaveSwimmingDepthRatio;

	[Tooltip("浅水区的比例，按人物碰撞体高度的比例")]
	public float shallowWaterDepthRatio;

	[Space(15f)]
	public bool useSeparateBrakingFriction;

	public float brakingFriction;

	[Space(15f)]
	public bool canEverSprint;

	[Tooltip("冲刺时的行走速度倍数.")]
	public float sprintSpeedModifier;

	[Tooltip("冲刺时的行走加速倍数.")]
	public float sprintAccelerationModifier;

	[Space(15f)]
	public bool canEverCrouch;

	public float unCrouchedHeight;

	public float crouchedHeight;

	[Range(0f, 1f)]
	public float crouchingSpeedModifier;

	[Space(15f)]
	[Tooltip("角色是否能够跳跃?")]
	public bool canEverJump;

	[Tooltip("蹲下时可以跳跃?")]
	public bool jumpWhileCrouching;

	[Tooltip("角色可以执行的最大跳跃次数.")]
	public int jumpMaxCount;

	[Tooltip("跳跃时的初始速度（瞬时垂直速度）.")]
	public float jumpImpulse;

	[Tooltip("保持跳跃的最长时间（以秒为单位）。例如：可变高度跳跃.")]
	public float jumpMaxHoldTime;

	[Tooltip("在落地前多久可以触发跳跃（以秒为单位）.")]
	public float jumpPreGroundedTime;

	[Tooltip("离开地面后多久可以触发跳跃（以秒为单位）.")]
	public float jumpPostGroundedTime;

	[Space(15f)]
	public Vector3 gravity;

	[Space(15f)]
	[Tooltip("动画应该决定角色的运动吗 ?")]
	public bool useRootMotion;

	[Space(15f)]
	[Tooltip("角色是否随其所站的移动平台移动.")]
	public bool impartPlatformMovement;

	[Tooltip("角色是否接收到它所站立的平台的旋转变化.")]
	public bool impartPlatformRotation;

	[Tooltip("如果为true，则在跳跃或从平台上掉下来时施加平台的速度.")]
	public bool impartPlatformVelocity;

	[Space(15f)]
	[Tooltip("如果启用，玩家在走进动态刚体时将与之互动.")]
	public bool enablePhysicsInteraction;

	[Tooltip("走向角色时应该对他们施加推力 ?")]
	public bool applyPushForceToCharacters;

	[Tooltip("应该对我们所站的刚体施加一个向下的力 ?")]
	public bool applyStandingDownwardForce;

	[Tooltip("这个角色的质量（以千克为单位）.决定了角色与其他角色或动态刚体之间的互动，如果enablePhysicsInteraction == true.")]
	public float mass;

	[Tooltip("当走进刚体时，施加在刚体上的力（由于质量和相对速度的原因）按这个量进行缩放.")]
	public float pushForceScale;

	[Tooltip("我们站在上面的刚体（由于质量和重力）所受到的力会按照这个数量进行缩放.")]
	public float standingDownwardForceScale;

	[Space(15f)]
	[Tooltip("允许约束角色，不允许沿锁定的轴运动.")]
	[SerializeField]
	public PlaneConstraint planeConstraint;

	[Tooltip("When perching on a ledge, add this additional distance to stepOffset when determining how high above a walkable ground we can perch.\nNote that we still enforce stepOffset to start the step up, this just allows the Character to hang off the edge or step slightly higher off the ground.")]
	[SerializeField]
	public float perchAdditionalHeight;

	[Space(15f)]
	[Tooltip("如果启用，具有 SlopeLimitBehavior 组件的碰撞器将能够覆盖这个坡度限制.")]
	[SerializeField]
	public bool slopeLimitOverride;

	[Tooltip("启用后，将把头部碰撞当作角色使用平顶的形状来处理.")]
	[SerializeField]
	public bool useFlatTop;

	[Tooltip("执行地面检查，就像角色使用的是一个有平底的形状一样.这避免了角色慢慢从悬崖边上滑下来的情况（因为它们的胶囊在边缘“平衡”）.")]
	[SerializeField]
	public bool useFlatBaseForGroundChecks;

	[Space(15f)]
	[Tooltip("Character collision layers mask.")]
	[SerializeField]
	public LayerMask collisionLayers = 1;

	[Tooltip("默认覆盖全局的 Physics.queriesHitTriggers，来指定查询（射线投射、球形投射、重叠测试等）是否命中触发器. 对于查询忽略触发器碰撞器，请使用 Ignore.")]
	[SerializeField]
	public QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;

	[Tooltip("冲刺速度曲线")]
	[SerializeField]
	public AnimationCurve sprintVelocityCurve = new AnimationCurve(new Keyframe(0f, 10f), new Keyframe(5f, 10f));

	[Tooltip("上下坡脚部IK调整")]
	[SerializeField]
	public float highAngleUpMaxStep;

	public float highAngleUpFootSpeed;

	public float highAngleDownMaxStep;

	public float highAngleDownFootSpeed;

	public float lowAngleUpMaxStep;

	public float lowAngleUpFootSpeed;

	public float lowAngleDownMaxStep;

	public float lowAngleDownFootSpeed;

	[Tooltip("主动方列表")]
	[SerializeField]
	public List<CollisionDefinitionData> InitiativeList = new List<CollisionDefinitionData>();

	[Tooltip("角色（人物）在不同坐骑状态下播放的动作")]
	[SerializeField]
	public List<MountActionState> mountActionStateList = new List<MountActionState>();
}
