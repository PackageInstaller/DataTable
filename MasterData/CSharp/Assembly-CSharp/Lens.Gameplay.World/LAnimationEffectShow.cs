using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.World;

public class LAnimationEffectShow : MonoBehaviour
{
	public List<StaticEffectAnimation> animEffectList = new List<StaticEffectAnimation>();

	private Action playCloseAction;

	private Action playOpenAction;

	private bool isInOpen;

	private void Awake()
	{
	}

	public void Open(Action callback = null)
	{
		playCloseAction = callback;
		float num = 0f;
		for (int i = 0; i < animEffectList.Count; i++)
		{
			StartCoroutine("PlayOpenAnim", animEffectList.get_Item(i));
			if (num < animEffectList.get_Item(i).openDelayTime)
			{
				num = animEffectList.get_Item(i).openDelayTime;
			}
		}
		if (num == 0f)
		{
			if (callback != null)
			{
				callback();
				playOpenAction = null;
			}
		}
		else if (callback != null)
		{
			isInOpen = true;
			StartCoroutine("PlayOpenCallBack", num);
		}
	}

	public void Close(Action callback = null)
	{
		if (isInOpen)
		{
			playOpenAction();
			playOpenAction = null;
			isInOpen = false;
		}
		float num = 0f;
		for (int i = 0; i < animEffectList.Count; i++)
		{
			if (!string.IsNullOrEmpty(animEffectList.get_Item(i).closeAnim))
			{
				StartCoroutine("PlayCloseAnim", animEffectList.get_Item(i));
			}
			if (num < animEffectList.get_Item(i).openDelayTime)
			{
				num = animEffectList.get_Item(i).openDelayTime;
			}
		}
		if (num == 0f)
		{
			callback?.Invoke();
		}
		else if (callback != null)
		{
			isInOpen = true;
			StartCoroutine("PlayCloseCallBack", num);
		}
	}

	private IEnumerator PlayOpenAnim(StaticEffectAnimation staticEffectAnim)
	{
		if (!string.IsNullOrEmpty(staticEffectAnim.openAnim))
		{
			yield return new WaitForSeconds(staticEffectAnim.openDelayTime);
			staticEffectAnim.anim.playAnimation = staticEffectAnim.openAnim;
		}
	}

	private IEnumerator PlayCloseAnim(StaticEffectAnimation staticEffectAnim)
	{
		staticEffectAnim.anim.Stop();
		yield return new WaitForSeconds(staticEffectAnim.closeDelayTime);
		staticEffectAnim.anim.playAnimation = staticEffectAnim.closeAnim;
	}

	private IEnumerator PlayOpenCallBack(float delayTime)
	{
		yield return new WaitForSeconds(delayTime);
		if (isInOpen)
		{
			isInOpen = false;
			playOpenAction();
			playOpenAction = null;
		}
	}

	private IEnumerator PlayCloseCallBack(float delayTime)
	{
		yield return new WaitForSeconds(delayTime);
		playCloseAction();
		playCloseAction = null;
	}
}
