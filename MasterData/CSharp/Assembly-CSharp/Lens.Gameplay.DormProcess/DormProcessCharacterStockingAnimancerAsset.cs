using System;
using Gameplay.Modules.HomeDorm.Runtime;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessCharacterStockingAnimancerAsset : PlayableBehaviour
{
	public AnimationClip clip;

	public HomeDormRoleStockingsController.E_HomeDormRoleStockingsType type;

	public DormProcessCharacterAnimationControl.EAniLayer layer;

	public AvatarMask avatarMask;

	public bool IsLooping = true;

	[NonSerialized]
	public TimelineClip timelineClip;

	public bool IsEnableIdleFadeToAnimation = true;

	[NonSerialized]
	public DormProcessCharacterStockingAnimancerControl control;

	public AnimationClip CurrentClip => clip;

	public float Duration
	{
		get
		{
			if (CurrentClip == null)
			{
				return 2f;
			}
			return CurrentClip.length;
		}
	}

	public float DurationWithTimeScale
	{
		get
		{
			if (timelineClip == null)
			{
				return Duration;
			}
			return Duration / (float)timelineClip.timeScale;
		}
	}
}
