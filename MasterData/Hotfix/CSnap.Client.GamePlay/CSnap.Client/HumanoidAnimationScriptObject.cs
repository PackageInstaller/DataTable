using Animancer;
using UnityEngine;

namespace CSnap.Client;

[CreateAssetMenu(menuName = "AnimationScriptObject/HumanoidAnimationScriptObject")]
public class HumanoidAnimationScriptObject : ScriptableObject
{
	[Header("角色待机动画")]
	[SerializeField]
	public MotionTransition HumanoidIdle;

	[Header("角色腰射持枪的动画")]
	[SerializeField]
	public MotionTransition HumanoidHipIdle;

	[Header("角色非锁定Locomotion动画")]
	[SerializeField]
	public LinearMixerTransition HumanoidUnLockLocomotion;

	[Header("角色锁定Locomotion动画")]
	[SerializeField]
	public MixerTransition2D HumanoidLockLocomotion;

	[Header("角色锁定八向跑动画")]
	[SerializeField]
	public MixerTransition2D HumanoidLockSprint;

	[Header("角色站立瞄准的动画")]
	[SerializeField]
	public MotionTransition HumanoidIdleAim;

	[Header("角色高掩体中部站立瞄准的动画")]
	[SerializeField]
	public MotionTransition HumanoidHighCoverStandIdleAim;

	[Header("角色高掩体左侧边缘站立瞄准的动画")]
	[SerializeField]
	public MotionTransition HumanoidHighCoverLeftEdgeIdleAim;

	[Header("角色高掩体右侧边缘站立瞄准的动画")]
	[SerializeField]
	public MotionTransition HumanoidHighCoverRightEdgeIdleAim;

	[Header("角色低掩体中部站立瞄准的动画")]
	[SerializeField]
	public MotionTransition HumanoidLowCoverStandIdleAim;

	[Header("角色低掩体左侧边缘站立瞄准的动画")]
	[SerializeField]
	public MotionTransition HumanoidLowCoverLeftEdgeIdleAim;

	[Header("角色低掩体右侧边缘站立瞄准的动画")]
	[SerializeField]
	public MotionTransition HumanoidLowCoverRightEdgeIdleAim;

	[Header("角色开火的动画")]
	[SerializeField]
	public MotionTransition HumanoidFire;

	[Header("角色腰射开火的动画")]
	[SerializeField]
	public MotionTransition HumanoidHipFire;

	[Header("角色换弹的动画")]
	[SerializeField]
	public MotionTransition HumanoidReload;

	[Header("角色下落的动画")]
	[SerializeField]
	public MotionTransition HumanoidFalling;

	[Header("角色左手翻越掩体的动画")]
	[SerializeField]
	public MotionTransition HumanoidMoveOverL;

	[Header("角色右手翻越掩体的动画")]
	[SerializeField]
	public MotionTransition HumanoidMoveOverR;

	[Header("角色高掩体Locomotion动画")]
	[SerializeField]
	public MixerTransition2D HumanoidCoverHighLocomotion;

	[Header("角色低掩体Locomotion动画")]
	[SerializeField]
	public MixerTransition2D HumanoidCoverLowLocomotion;

	[Header("角色掩体站立待机动画")]
	[SerializeField]
	public MotionTransition HumanoidCoverStandIdle;

	[Header("角色空中开始状态的动画")]
	[SerializeField]
	public MotionTransition HumanoidAirStateStart;

	[Header("角色空中上升状态的动画")]
	[SerializeField]
	public MotionTransition HumanoidAirStateUp;

	[Header("角色空中下落状态的动画")]
	[SerializeField]
	public MotionTransition HumanoidAirStateDown;

	[Header("角色空中着陆状态的动画")]
	[SerializeField]
	public MotionTransition HumanoidAirStateLand;

	[Header("角色高掩体边缘射击开始动画")]
	[SerializeField]
	public LinearMixerTransition HumanoidCoverHighEdgeFireStart;

	[Header("角色高掩体边缘射击中动画")]
	[SerializeField]
	public LinearMixerTransition HumanoidCoverHighEdgeFiring;

	[Header("角色低掩体边缘射击开始动画")]
	[SerializeField]
	public LinearMixerTransition HumanoidCoverLowEdgeFireStart;

	[Header("角色低掩体边缘射击中动画")]
	[SerializeField]
	public LinearMixerTransition HumanoidCoverLowEdgeFiring;

	[Header("角色瞄准偏移混合空间")]
	[SerializeField]
	public MixerTransition2D HumanoidAimOffset;

	[Header("角色上半身骨骼遮罩")]
	[SerializeField]
	public AvatarMask UpperBodyMask;

	[Header("插值速度配置")]
	public FInterpSpeed InterpSpeed;

	[Header("IdleFadeTime配置")]
	[SerializeField]
	public FIdleStateFadeTime IdleStateFadeTime;

	[Header("LocomotionFadeTime配置")]
	[SerializeField]
	public FLocomotionStateFadeTime LocomotionStateFadeTime;

	[Header("LocomotionStartFadeTime配置")]
	[SerializeField]
	public FLocomotionStartStateFadeTime LocomotionStartStateFadeTime;

	[Header("LocomotionStopFadeTime配置")]
	[SerializeField]
	public FLocomotionStopStateFadeTime LocomotionStopStateFadeTime;

	[Header("FallingFadeTime配置")]
	[SerializeField]
	public FFallingStateFadeTime FallingStateFadeTime;

	[Header("CoverLocomotionFadeTime配置")]
	[SerializeField]
	public FCoverLocomotionStateFadeTime CoverLocomotionStateFadeTime;

	[Header("CoverStandIdleFadeTime配置")]
	[SerializeField]
	public FCoverStandIdleStateFadeTime CoverStandIdleStateFadeTime;

	[Header("IK Setting")]
	[SerializeField]
	public FIKSetting IkSetting;
}
