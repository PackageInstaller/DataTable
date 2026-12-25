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

	public float _0024qob(string p1)
	{
		if (PlayAnimator == null)
		{
			return 0f;
		}
		PlayAnimator.CrossFade(p1, 0.2f);
		PlayAnimator.Update(0f);
		PlayOnceTimer = PlayAnimator.GetNextAnimatorStateInfo(0).length;
		return PlayOnceTimer;
	}

	public void _0024Qob(float p1)
	{
		if (!Enable || PlayAnimator == null)
		{
			return;
		}
		if (PlayOnceTimer > 0f)
		{
			PlayOnceTimer -= p1;
			if (PlayOnceTimer <= 0f)
			{
				PlayAnimator.CrossFade(MaintainAnimation, 0.2f);
				PlayRandomTimer = RandomTimer;
			}
		}
		else if (PlayRandomTimer > 0f && RandomAnimation.Count > 0)
		{
			PlayRandomTimer -= p1;
			if (PlayRandomTimer <= 0f)
			{
				_0024qob(RandomAnimation.get_Item(Time.frameCount % RandomAnimation.Count));
			}
		}
	}

	public void _0024rob()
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
