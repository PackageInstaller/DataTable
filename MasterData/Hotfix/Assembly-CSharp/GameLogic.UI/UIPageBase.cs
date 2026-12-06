using System;
using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public abstract class UIPageBase : MonoBehaviour
{
	private const string ANIM_PARAM_UIPAGE_CUT = "Cut";

	private const string ANIM_PARAM_UIPAGE_QUIT = "Quit";

	private static readonly string ANIM_UIPAGE_CUTIN = "CutIn";

	private static readonly string ANIM_UIPAGE_CUTOUT = "CutOut";

	private static readonly string ANIM_UIPAGE_QUIT = "Quit";

	private static readonly int ANIMLAYER_BASE = 0;

	protected static readonly string UI_COMMON_TITLE1 = "_titleCh";

	protected static readonly string UI_COMMON_TITLE2 = "_titleEn";

	protected static readonly string UI_COMMON_TITLE3 = "_detail";

	public bool IsTitleSecondView;

	public TweenAlpha TweenAlpha;

	[HideInInspector]
	public UIBase main;

	private Animator _pageAnim;

	public abstract string PageLabel { get; }

	public abstract byte UniqueID { get; }

	public virtual void Init()
	{
	}

	public virtual void CutIn()
	{
		if (!SetAnimState("Cut", val: false))
		{
			GLMisc.SetActive(gameObject, in_enable: true);
		}
	}

	public virtual void PageAnimCutInStart()
	{
		GLMisc.SetActive(gameObject, in_enable: true);
	}

	public virtual void PageAnimCutInComplete()
	{
	}

	public virtual void CutBack()
	{
	}

	public virtual void CutOut()
	{
		if (!SetAnimState("Cut", val: true))
		{
			GLMisc.SetActive(gameObject, in_enable: false);
		}
	}

	public virtual void Quit()
	{
		SetAnimState("Quit", val: true);
	}

	public virtual void PageAnimCutOutStart()
	{
	}

	public virtual void PageAnimCutOutComplete()
	{
		GLMisc.SetActive(gameObject, in_enable: false);
	}

	public void PlayUICloseAnim()
	{
		SetAnimState("Quit", val: true);
	}

	private void Awake()
	{
		_pageAnim = gameObject.GetComponent<Animator>();
	}

	protected void PlayAnim(string anim, string layerName, int loop = 1, Action finish = null)
	{
		if (!(_pageAnim == null))
		{
			float animationDuration = GetAnimationDuration(anim);
			PlayAnimSequence(anim, layerName, animationDuration, loop, finish);
		}
	}

	protected void PlayAnim(List<string> anims, int index = 0, Action finish = null)
	{
		if (!(_pageAnim == null))
		{
			PlayAnimSequence(anims, index, finish);
		}
	}

	protected bool SetAnimState(string param, bool val)
	{
		if (_pageAnim == null)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < _pageAnim.parameters.Length; i++)
		{
			if (_pageAnim.parameters[i].name == param)
			{
				flag = true;
				break;
			}
		}
		int num = 0;
		if (!(param == "Quit"))
		{
			if (param == "Cut")
			{
				if (val)
				{
					num = Animator.StringToHash(ANIM_UIPAGE_CUTOUT);
					flag = flag && _pageAnim.HasState(ANIMLAYER_BASE, num);
				}
				else
				{
					num = Animator.StringToHash(ANIM_UIPAGE_CUTIN);
					flag = flag && _pageAnim.HasState(ANIMLAYER_BASE, num);
				}
			}
		}
		else
		{
			num = Animator.StringToHash(ANIM_UIPAGE_QUIT);
			flag = flag && _pageAnim.HasState(ANIMLAYER_BASE, num);
		}
		if (flag)
		{
			_pageAnim.SetBool(param, val);
			return true;
		}
		return false;
	}

	private void PlayAnimSequence(string name, string layerName, float duration, int loop, Action finish)
	{
		if (_pageAnim == null || loop <= 0)
		{
			finish?.Invoke();
			return;
		}
		int layer = 0;
		if (!string.IsNullOrEmpty(layerName))
		{
			layer = _pageAnim.GetLayerIndex(layerName);
		}
		_pageAnim.Play(name, layer);
		loop--;
		GameTimer.Create(duration, null, () =>
		{
			PlayAnimSequence(name, layerName, duration, loop, finish);
		});
	}

	private void PlayAnimSequence(List<string> names, int index, Action finish)
	{
		if (_pageAnim == null)
		{
			return;
		}
		if (names == null || names.Count == 0 || index >= names.Count)
		{
			finish?.Invoke();
			return;
		}
		_pageAnim.Play(names.get_Item(index));
		GameTimer.Create(GetAnimationDuration(names.get_Item(index)), null, () =>
		{
			PlayAnimSequence(names, ++index, finish);
		});
	}

	private float GetAnimationDuration(string animName)
	{
		float result = 0f;
		RuntimeAnimatorController runtimeAnimatorController = _pageAnim.runtimeAnimatorController;
		if (runtimeAnimatorController == null)
		{
			return result;
		}
		AnimationClip[] animationClips = runtimeAnimatorController.animationClips;
		if (animationClips != null && animationClips.Length != 0)
		{
			for (int i = 0; i < animationClips.Length; i++)
			{
				if ((animationClips[i] != null) & (animationClips[i].name == animName))
				{
					result = animationClips[i].length;
					break;
				}
			}
		}
		return result;
	}
}
