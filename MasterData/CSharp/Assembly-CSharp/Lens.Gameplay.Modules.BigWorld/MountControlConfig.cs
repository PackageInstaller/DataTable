using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
[CreateAssetMenu(fileName = "NewScriptableObjectName.asset", menuName = "MyCustomMenu/New Scriptable Object")]
public class MountControlConfig : ScriptableObject
{
	[Serializable]
	public class MountMoveParam
	{
		[Label("相机偏移")]
		public Vector3 trackedObjectOffset;

		[SerializeField]
		public AnimationCurve runVelocityCurve = new AnimationCurve(new Keyframe(0f, 10f), new Keyframe(5f, 10f));

		[SerializeField]
		public AnimationCurve rotateVelocityCurve = new AnimationCurve(new Keyframe(0f, 10f), new Keyframe(360f, 10f));

		[SerializeField]
		public AnimationCurve sprintVelocityCurve = new AnimationCurve(new Keyframe(0f, 10f), new Keyframe(5f, 10f));

		[SerializeField]
		public AnimationCurve jumpUpCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

		[SerializeField]
		public AnimationCurve jumpForwardCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

		[SerializeField]
		public AnimationCurve doubleJumpUpCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

		[SerializeField]
		public AnimationCurve doubleJumpForwardCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));
	}

	[Tooltip("是否使用技能高度曲线")]
	[SerializeField]
	public bool useSkillHeightCurve;

	[Tooltip("技能高度曲线")]
	[SerializeField]
	public AnimationCurve skillHeightCurve = new AnimationCurve(new Keyframe(0f, 10f), new Keyframe(5f, 10f));

	[Tooltip("是否使用技能IK曲线修改位置")]
	[SerializeField]
	public bool useSKillIKCurve;

	[Tooltip("技能IK曲线曲线")]
	[SerializeField]
	public AnimationCurve skillIKCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	public List<MountCustomCurve> mountCustomCurves = new List<MountCustomCurve>();

	[Tooltip("溶解参数")]
	public float dissolveTime = 3f;

	public float displayTime = 1f;

	public float delayDisplayTime;

	[Tooltip("溶解效果点")]
	public string dissolveEffectPoint = "";

	[Tooltip("溶解效果缩放")]
	public float dissolveEffectScale = 1f;

	[Tooltip("水面上水面坐骑延迟挂载")]
	public float delayAttachTime_W;

	public float delayDissolveTime;

	[FormerlySerializedAs("mountPoint")]
	public string rideOnPoint = "Hips";

	public string saddleMountPoint = "Hips";

	public string saddlePoint = "";

	public float attachSpeed = 1f;

	public float sprintTransientTime = 0.2f;

	[Tooltip("跳跃偏移时间(百分比)")]
	public float jumpNormalizedOffsetTime;

	[Tooltip("跳跃融合时间(百分比)")]
	public float jumpNormalizedTransitionTime = 0.05f;

	[Tooltip("二段跳偏移时间(百分比)")]
	public float doubleJumpNormalizedOffsetTime;

	[Tooltip("二段跳融合时间(百分比)")]
	public float doubleJumpNormalizedTransitionTime = 0.25f;

	[Tooltip("滑翔重力加速度")]
	public float glidePseudoGravity = 10f;

	[Tooltip("滑翔抬升加速度")]
	public float glideUpAcceleration = 10f;

	[Tooltip("滑翔下落最大速度")]
	public float glidePseudoMaxVelocity = 2f;

	[Tooltip("滑翔抬升最大速度")]
	public float glideUpMaxVelocity = 3f;

	[Tooltip("相机参数")]
	public List<MountStateCamera> mountStateCameraList;

	[Tooltip("飞行动画override参数")]
	public int flyRiderOverrideIndex;

	[Tooltip("地面动画override参数")]
	public int landRiderOverrideIndex;

	[Tooltip("水面动画override参数")]
	public int WaterRiderOverrideIndex;

	[Tooltip("滑翔动画override参数")]
	public int GlideRiderOverrideIndex;

	[Tooltip("悬挂飞行动画override参数")]
	public int hookFlyRiderOverrideIndex;

	[Tooltip("地面移动旋转速度曲线")]
	public MountMoveParam groundMoveParam = new MountMoveParam();

	[Tooltip("飞行移动旋转速度曲线")]
	public MountMoveParam airMoveParam = new MountMoveParam();

	[Tooltip("水中移动旋转速度曲线")]
	public MountMoveParam waterSurfaceMoveParam = new MountMoveParam();

	[Tooltip("悬挂飞行旋转速度曲线")]
	public MountMoveParam hookAirMoveParam = new MountMoveParam();

	[Tooltip("角色（人物）在不同坐骑状态下播放的动作")]
	[SerializeField]
	public List<MountActionState> mountActionStateList = new List<MountActionState>();
}
