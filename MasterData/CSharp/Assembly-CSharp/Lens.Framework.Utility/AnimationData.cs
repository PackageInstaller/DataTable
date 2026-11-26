using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class AnimationData : CaptureData<Animation>, IEquatable<AnimationData>
{
	public AnimationClipsWrap animations;

	public AnimationClip animation;

	public override void Capture(Animation c)
	{
		animations = AnimationComponentWrapUtility.GetAnimations(c);
		animation = AnimationComponentWrapUtility.GetAnimation(c);
	}

	public override void ApplyTo(Animation c)
	{
		AnimationComponentWrapUtility.SetAnimations(c, animations);
		AnimationComponentWrapUtility.SetAnimation(c, animation);
	}

	public bool Equals(AnimationData o)
	{
		if (o == null)
		{
			return false;
		}
		if (animations == o.animations)
		{
			return animation == o.animation;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as AnimationData);
	}
}
