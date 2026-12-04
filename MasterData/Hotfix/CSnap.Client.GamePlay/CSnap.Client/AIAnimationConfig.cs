using System.Collections.Generic;
using Animancer;
using UnityEngine;
using UnityEngine.Serialization;

namespace CSnap.Client;

[CreateAssetMenu(menuName = "AI/动画/创建动画配置")]
public class AIAnimationConfig : ScriptableObject
{
	public AvatarMask UpperBodyMask;

	public AnimationClip Idle;

	public AnimationClip AlertIdle;

	public AnimationClip CombatIdle;

	public MotionTransition Idle2CombatIdle;

	public MotionTransition CombatIdle2Idle;

	public AnimationClip IdleTurnLeft90;

	public AnimationClip IdleTurnRight90;

	[FormerlySerializedAs("IdleLeftTurn180")]
	public AnimationClip IdleTurnLeft180;

	public AnimationClip IdleTurnRight180;

	public MotionTransition PatrolTurnLeft;

	public MotionTransition PatrolTurnRight;

	public AnimationClip CoverFaceLeftCrouch;

	public AnimationClip CoverFaceRightCrouch;

	public AnimationClip Aim;

	public MotionTransition UpperIdle2AimTransition;

	public MotionTransition Aim2UpperIdleTransition;

	public MixerTransition2D AimOffset2D;

	public LinearMixerTransition OrientMove1D;

	public LinearMixerTransition PatrolOrientMove1D;

	public MotionTransition OrientMove1DSprintStart;

	public MotionTransition OrientMove1DSprintEnd;

	public MotionTransition PatrolMoveStart;

	public MotionTransition PatrolMoveEnd;

	public MixerTransition2D Walk2D;

	public MixerTransition2D Run2D;

	public MotionTransition JumpStart;

	public MotionTransition JumpLoop;

	public MotionTransition JumpEnd;

	public MotionTransition FlyLoop;

	public List<FAIDirectionAnimation> LightHitAnimations = new List<FAIDirectionAnimation>
	{
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Forward
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Backward
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Left
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Right
		}
	};

	public List<FAIDirectionAnimation> HeavyHitAnimations = new List<FAIDirectionAnimation>
	{
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Forward
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Backward
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Left
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Right
		}
	};

	public List<FAIDirectionAnimation> DeathAnimations = new List<FAIDirectionAnimation>
	{
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Forward
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Backward
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Left
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Right
		}
	};

	public List<FAIDirectionAnimation> WeakDeathAnimations = new List<FAIDirectionAnimation>
	{
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Forward
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Backward
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Left
		},
		new FAIDirectionAnimation
		{
			Direction = EHitDirection.Right
		}
	};

	public AnimationClip Repel;

	public AnimationClip StunStartClip;

	public AnimationClip StunLoopClip;

	public AnimationClip StunEndClip;

	public MotionTransition AcrossStart;

	public MotionTransition AcrossLoop;

	public MotionTransition AcrossEnd;

	public MotionTransition LeftArmTransition;

	public MotionTransition RightArmTransition;

	public MotionTransition NoneArmTransition;

	public MotionTransition LegTransition;

	public MotionTransition ExtraTransition;

	public MotionTransition NoneHeadTransition;

	public List<BodyPartHitAnim> BodyPartAnimationClips = new List<BodyPartHitAnim>();
}
