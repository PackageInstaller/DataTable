using System;
using System.Collections;
using UnityEngine;

namespace CSnap.UIFramework;

public class LegacyAnimationScreenTransition : ATransitionComponent
{
	[SerializeField]
	private AnimationClip clip;

	[SerializeField]
	private bool playReverse;

	private Action previousCallbackWhenFinished;

	public override void Animate(Transform target, Action callWhenFinished)
	{
		FinishPrevious();
		Animation component = target.GetComponent<Animation>();
		if (component == null)
		{
			Debug.LogError("[LegacyAnimationScreenTransition] No Animation component in " + target);
			callWhenFinished?.Invoke();
		}
		else
		{
			component.clip = clip;
			StartCoroutine(PlayAnimationRoutine(component, callWhenFinished));
		}
	}

	private IEnumerator PlayAnimationRoutine(Animation targetAnimation, Action callWhenFinished)
	{
		previousCallbackWhenFinished = callWhenFinished;
		foreach (AnimationState item in targetAnimation)
		{
			item.time = (playReverse ? item.clip.length : 0f);
			item.speed = (playReverse ? (-1f) : 1f);
		}
		targetAnimation.Play(PlayMode.StopAll);
		yield return new WaitForSeconds(targetAnimation.clip.length);
		FinishPrevious();
	}

	private void FinishPrevious()
	{
		if (previousCallbackWhenFinished != null)
		{
			previousCallbackWhenFinished();
			previousCallbackWhenFinished = null;
		}
		StopAllCoroutines();
	}
}
