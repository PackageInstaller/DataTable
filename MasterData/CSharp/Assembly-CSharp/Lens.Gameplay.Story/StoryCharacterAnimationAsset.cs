using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterAnimationAsset : PlayableBehaviour
{
	public List<AnimationClip> clips = new List<AnimationClip>();

	[NonSerialized]
	public TimelineClip clip;

	public bool IsAutoFadeToIdle = true;

	public bool IsEnableIdleFadeToAnimation = true;

	public bool IsEnableRootMotion;

	public bool IsResetRootMotionTransform;

	public bool IsEnableLoopMotionRightCut;

	[HideInInspector]
	public StoryCharacterAnimationControl Control;

	public float MaxDuration
	{
		get
		{
			if (clips == null || clips.Count <= 0)
			{
				return 2f;
			}
			return clips.Max((AnimationClip a) => (!(a == null)) ? a.length : 0f);
		}
	}

	public float MaxDurationWithTimeScale => MaxDuration / ((clip != null) ? ((float)clip.timeScale) : 1f);
}
