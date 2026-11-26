using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class AnimatorData : CaptureData<Animator>, IEquatable<AnimatorData>
{
	public UnityEngine.Avatar avatar;

	public RuntimeAnimatorController controller;

	public override void Capture(Animator c)
	{
		avatar = c.avatar;
		controller = c.runtimeAnimatorController;
	}

	public override void ApplyTo(Animator c)
	{
		c.avatar = avatar;
		c.runtimeAnimatorController = controller;
	}

	public bool Equals(AnimatorData o)
	{
		if (o == null)
		{
			return false;
		}
		if (avatar == o.avatar)
		{
			return controller == o.controller;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as AnimatorData);
	}
}
