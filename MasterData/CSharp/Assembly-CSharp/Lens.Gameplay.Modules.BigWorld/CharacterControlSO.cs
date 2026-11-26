using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
[CreateAssetMenu(fileName = "ast_characterControlSO", menuName = "Assets/Create/CharacterControlSO")]
public class CharacterControlSO : ScriptableObject
{
	[Tooltip("这个角色的质量（以千克为单位）.决定了角色与其他角色或动态刚体之间的互动，如果enablePhysicsInteraction == true.")]
	public float mass;

	[Space(15f)]
	[Tooltip("可步行表面的最大角度（以度为单位）")]
	public float slopeLimit;

	[Tooltip("有效台阶的最大高度（以米为单位） (up to Character's height).")]
	public float stepOffset;

	[Tooltip("如果角色的位置到边缘的水平距离比这个更近，允许角色停在表面的边缘.\n注意，如果角色在下面的可行走表面的stepOffset范围内，就不会掉下来.")]
	public float perchOffset;

	[Tooltip("用来限制与单位产生滑动位移时的最大值")]
	public float slideMaxDisplacementWithUnit;

	[Tooltip("用来限制与非单位产生滑动位移时的最大值")]
	public float slideMaxDisplacementWithWall;

	[Header("通用水域检测参数")]
	[Tooltip("留在水下的比例,按人物碰撞体高度的比例")]
	public float underWaterRatio;

	[Tooltip("可以游泳的水深的比例，按人物碰撞体高度的比例")]
	public float swimmingDepthRatio;

	[Tooltip("离开游泳的水深比例，按人物碰撞体高度的比例")]
	public float leaveSwimmingDepthRatio;

	[Tooltip("浅水区的比例，按人物碰撞体高度的比例")]
	public float shallowWaterDepthRatio;

	[Header("奇波捕捉参数")]
	[Tooltip("奇波捕捉镜头偏移")]
	public float kiboCatchCameraOffsetHeight;

	[Tooltip("奇波捕捉镜头Distance")]
	public float kiboCatchCameraDistance;

	[Tooltip("奇波捕捉手部ik目标偏移（移动时）")]
	public Vector3 kiboCatchHandTargetOffset;

	[Tooltip("奇波捕捉手部ik目标偏移（停止移动时）")]
	public Vector3 kiboCatchIdleHandTargetOffset;

	[Tooltip("奇波捕捉AimIK目标本地偏移")]
	public Vector3 kiboCatchAimTargetOffset = new Vector3(-5f, 1.5f, 10f);

	[Tooltip("奇波捕捉卡牌相对手的偏移")]
	public Vector3 kiboCatchCardOffset;

	[Tooltip("奇波捕捉卡牌相对左手的偏移_坐骑")]
	public Vector3 kiboCatchMountLeftHandCardOffset;

	[Tooltip("奇波捕捉卡牌相对右手的偏移_坐骑")]
	public Vector3 kiboCatchMountRightHandCardOffset;

	[Tooltip("奇波捕捉卡牌子弹相对镜头偏移")]
	public Vector3 kiboCatchCardBulletOffset;

	[Tooltip("奇波捕捉开启胸部抖动")]
	public bool kiboCatchUseBreastShake;

	[Tooltip("奇波捕捉胸部抖动轴向，曲线值为负时使用反方向")]
	public Vector3 kiboCatchBreastShakeAxis = Vector3.up;

	[Tooltip("奇波捕捉胸部抖动曲线，x为时间，y绝对值为力度")]
	public AnimationCurve kiboCatchBreastShakeCurve = new AnimationCurve(new Keyframe(0.1f, 500f), new Keyframe(0.2f, 0f));

	[Tooltip("奇波捕捉胸部抖动整体力度缩放")]
	public float kiboCatchBreastShakeForceScale = 1f;

	[Tooltip("奇波捕捉镜头Screen偏移")]
	public Vector2 kiboCatchScreenOffset = new Vector2(0.38f, 0.67f);

	[Tooltip("奇波捕捉手部IK权重曲线，x为射击时间")]
	public AnimationCurve kiboCatchHandIkWeightCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.15f, 1f), new Keyframe(0.45f, 0f));

	[Tooltip("奇波捕捉AimIK权重曲线，x为射击时间")]
	public AnimationCurve kiboCatchAimIkWeightCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.1f, 0f), new Keyframe(0.45f, 0f));

	[Tooltip("奇波捕捉子弹发射时间")]
	public float kiboCatchBulletShootTime = 0.1f;

	[Header("坐骑水域检测参数")]
	[Tooltip("留在水下的比例,按人物碰撞体高度的比例")]
	public float mountUnderWaterRatio;

	[Tooltip("可以游泳的水深的比例，按人物碰撞体高度的比例")]
	public float mountSwimmingDepthRatio;

	[Tooltip("离开游泳的水深比例，按人物碰撞体高度的比例")]
	public float mountLeaveSwimmingDepthRatio;

	[Tooltip("浅水区的比例，按人物碰撞体高度的比例")]
	public float mountShallowWaterDepthRatio;

	[Header("上下坡脚部IK调整")]
	[SerializeField]
	public AnimationCurve maxStepCurve = new AnimationCurve();

	[SerializeField]
	public AnimationCurve footSpeedCurve = new AnimationCurve();

	[SerializeField]
	public AnimationCurve pelvisWeightCurve = new AnimationCurve();

	[SerializeField]
	public AnimationCurve pelvisSpeedCurve = new AnimationCurve();

	[Header("四足IK调整")]
	public float[] uphillMaxStep = new float[2] { 0.5f, 1f };

	public float[] downhillMaxStep = new float[2] { 1f, 0.5f };

	public float[] uphillPelvisWeight = new float[2] { 0.8f, 0.8f };

	public float[] downhillPelvisWeight = new float[2] { 0.5f, 1f };

	[Header("究极超进化")]
	[SerializeField]
	public AnimationCurve runVelocityCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(2f, 1f));

	[SerializeField]
	public AnimationCurve rotateVelocityCurve = new AnimationCurve(new Keyframe(0f, 5f), new Keyframe(350f, 15f));
}
