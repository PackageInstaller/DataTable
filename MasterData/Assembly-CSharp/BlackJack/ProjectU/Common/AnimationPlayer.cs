using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class AnimationPlayer
{
	public string MaintainAnimation;

	public List<string> RandomAnimation = new List<string>();

	public float RandomTimer = 10f;

	public bool Enable;

	public Animator PlayAnimator;

	public float PlayOnceTimer;

	public float PlayRandomTimer;

	public float _0024kNb(string _1)
	{
		if (PlayAnimator == null)
		{
			return 0f;
		}
		PlayAnimator.CrossFade(_1, 0.2f);
		PlayAnimator.Update(0f);
		PlayOnceTimer = PlayAnimator.GetNextAnimatorStateInfo(0).length;
		return PlayOnceTimer;
	}

	public void _0024KNb(float _1)
	{
		if (!Enable || PlayAnimator == null)
		{
			return;
		}
		if (PlayOnceTimer > 0f)
		{
			PlayOnceTimer -= _1;
			if (PlayOnceTimer <= 0f)
			{
				PlayAnimator.CrossFade(MaintainAnimation, 0.2f);
				PlayRandomTimer = RandomTimer;
			}
		}
		else if (PlayRandomTimer > 0f && RandomAnimation.Count > 0)
		{
			PlayRandomTimer -= _1;
			if (PlayRandomTimer <= 0f)
			{
				_0024kNb(RandomAnimation.get_Item(Time.frameCount % RandomAnimation.Count));
			}
		}
	}

	public void _0024lNb()
	{
		if (!(PlayAnimator == null))
		{
			Enable = true;
			PlayAnimator.Play(MaintainAnimation);
			PlayOnceTimer = 0f;
			PlayRandomTimer = RandomTimer;
		}
	}
}
