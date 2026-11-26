using UnityEngine;

namespace Lens.Framework.Core;

public static class StaticExternal
{
	public static int GetClipLength(this Animator animator, string name)
	{
		if (animator == null || string.IsNullOrEmpty(name) || animator.runtimeAnimatorController == null)
		{
			return 0;
		}
		RuntimeAnimatorController runtimeAnimatorController = animator.runtimeAnimatorController;
		AnimationClip[] animationClips = runtimeAnimatorController.animationClips;
		if (animationClips == null || animationClips.Length == 0)
		{
			return 0;
		}
		AnimationClip animationClip = null;
		int i = 0;
		for (int num = animationClips.Length; i < num; i++)
		{
			animationClip = runtimeAnimatorController.animationClips[i];
			if (animationClip != null && animationClip.name == name)
			{
				return (int)(animationClip.length * 1000f);
			}
		}
		return 0;
	}
}
