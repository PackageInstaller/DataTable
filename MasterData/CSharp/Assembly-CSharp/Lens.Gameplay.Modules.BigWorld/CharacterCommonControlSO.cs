using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
[CreateAssetMenu(fileName = "ast_characterCommonControlSO", menuName = "Assets/Create/CharacterCommonControlSO")]
public class CharacterCommonControlSO : ScriptableObject
{
	[Tooltip("每秒旋转变化量（度/秒）")]
	public float rotationRate;

	[Tooltip("低速旋转变化量（度/秒）")]
	public float lowSpeedRotationRate;

	[Tooltip("每秒旋转回正变化量（度/秒）")]
	public float rotationResetRate;

	[Tooltip("疾跑转身旋转的变化量(度/秒)")]
	public float fastRunTurnBackRotationRate;

	[Tooltip("疾跑转身锁住旋转的时间(秒)")]
	public float fastRunTurnBackLockRotateTime;

	[Tooltip("后闪接跑锁住旋转的时间(秒)")]
	public float evadeBackTurnFastRunRotateTime;

	[Tooltip("每秒动画旋转角度变化量（度/秒）")]
	public float animRotationAngleRate;

	[Tooltip("疾跑自动切换跑步的时间（秒）")]
	public float fastRunSwitchTime;

	[Tooltip("长按闪避阻止切换跑步时间（秒）")]
	public float evadeKeyPressTime;

	[Tooltip("动画旋转角比例Limit(度)")]
	public float animRotationLimitAngle;

	[Tooltip("上下坡动画角度的变化量（度/秒）")]
	public float slopRotationAngle;

	[Tooltip("疾跑速度变化量")]
	public float runningSpeedDelta;

	[Tooltip("当模拟摇杆倾斜最小时，我们应该加速到的行走地面速度.")]
	public float minAnalogWalkSpeed;

	[Tooltip("最大加速度（速度变化率）.")]
	public float maxAcceleration;

	[Tooltip("当行走时没有加速的时候减速.\n这是一个直接降低速度的恒定反作用力.")]
	public float brakingDecelerationWalking;

	[Space(15f)]
	[Tooltip("角色下落时能达到的最大垂直速度. Eg: Terminal velocity.")]
	public float maxFallSpeed;

	[Range(0f, 1f)]
	[Tooltip("下落时，角色可用的横向移动控制量.\n0 = no control, 1 = 最大加速度下的完全控制.")]
	public float airControl;

	[Tooltip("下落且没有加速度时的横向减速.")]
	public float brakingDecelerationFalling;

	[Tooltip("下落时适用于横向运动的摩擦力. \n如果useSeparateBrakingFriction是false的，也会影响到刹车时更快地停止的能力（只要加速度为零）.")]
	public float fallingLateralFriction;

	[Tooltip("转身角度（度）")]
	public float turnAngle;

	[Tooltip("当飞行时没有加速的时候减速.\n这是一个直接降低速度的恒定反作用力.")]
	public float brakingDecelerationFlying;

	[Tooltip("每秒旋转变化量（度/秒）")]
	public float flyRotationRate;

	[Tooltip("俯仰混合权重每秒收敛比例。Mathf.Lerp 会把该值乘 deltaTime 后钳到 0 到 1。不是角速度。")]
	public float flyVerticalBlendSpeed;

	[Tooltip("游泳时加速度（速度变化率）.")]
	public float swimmingMaxAcceleration;

	[Tooltip("水的浮力比率。1=中性浮力，0=无浮力.")]
	public float buoyancy;

	[Tooltip("游泳时减速且不应用加速.")]
	public float brakingDecelerationSwimming;

	[Tooltip("游泳转身角度（度）")]
	public float swimTurnAngle;

	[Tooltip("重力")]
	public Vector3 gravity;

	[Tooltip("跟随平台移动")]
	public bool impartPlatformMovement;

	[Tooltip("跟随平台旋转")]
	public bool impartPlatformRotation;

	[Tooltip("继承平台速度")]
	public bool impartPlatformVelocity;

	[Tooltip("飞行奇波break时受击曲线")]
	[SerializeField]
	public AnimationCurve kiboBreakHitCurve = new AnimationCurve();

	[Tooltip("break受击曲线影响的单位")]
	[SerializeField]
	public List<int> breakHitCurveAffectUnits = new List<int>();

	[Header("碰撞规则")]
	[Tooltip("主动方列表")]
	[SerializeField]
	public List<CollisionDefinitionData> initiativeList = new List<CollisionDefinitionData>();

	[Tooltip("角色（人物）在不同坐骑状态下播放的动作")]
	[SerializeField]
	public List<MountActionState> mountActionStateList = new List<MountActionState>();

	[Tooltip("奇波基础动作状态对应表情列表")]
	[SerializeField]
	public List<AvatarEmoteConfig> avatarEmoteConfigList = new List<AvatarEmoteConfig>();

	[Tooltip("输入方向与英雄朝向最大允许夹角（度）")]
	public float obstacleCrossMaxInputAngle;

	[Tooltip("允许的最小障碍物高度（米）")]
	public float minObstacleHeight;

	[Tooltip("允许的最大障碍物高度（米）")]
	public float maxObstacleHeight;

	[Tooltip("表面高度差允许范围（米）")]
	public float maxSurfaceHeightDifference;

	[Tooltip("基础跨越高度（米）")]
	public float baseObstacleHeight;

	[Tooltip("跨越高度最小缩放比例")]
	public float obstacleCrossingMinScale;

	[Tooltip("跨越高度最大缩放比例")]
	public float obstacleCrossingMaxScale;

	[Tooltip("往前探测的深度（米）")]
	public float obstacleCheckForwardDistance;

	[Tooltip("跳跃开始检测跨越的延迟时间（秒）")]
	public float obstacleCheckInJumpDelayTime;

	[Tooltip("二段跳开始检测跨越的延迟时间（秒）")]
	public float obstacleCheckInDoubleJumpDelayTime;

	[Tooltip("跨越过程允许二段跳时间（秒）")]
	public float obstacleCanDoubleJumpDelayTime;
}
