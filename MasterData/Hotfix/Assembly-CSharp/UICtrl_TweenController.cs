using System;
using System.Collections.Generic;
using UnityEngine;

public class UICtrl_TweenController : MonoBehaviour
{
	private static readonly Type[] _TYPES = new Type[6]
	{
		typeof(UICtrl_Tween2DSpriteFill),
		typeof(UICtrl_TweenAlpha),
		typeof(TweenAlpha),
		typeof(TweenPosition),
		typeof(TweenScale),
		typeof(TweenRotation)
	};

	private List<UITweener> _listTween = new List<UITweener>();

	public float duration
	{
		set
		{
			for (int i = 0; i < _listTween.Count; i++)
			{
				_listTween.get_Item(i).duration = value;
			}
		}
	}

	public float delay
	{
		set
		{
			for (int i = 0; i < _listTween.Count; i++)
			{
				_listTween.get_Item(i).delay = value;
			}
		}
	}

	private void Awake()
	{
		for (int i = 0; i < _TYPES.Length; i++)
		{
			Type type = _TYPES[i];
			UITweener uITweener = (UITweener)GetComponent(type);
			if (uITweener != null)
			{
				_listTween.Add(uITweener);
			}
		}
	}

	public void PlayForward()
	{
		for (int i = 0; i < _listTween.Count; i++)
		{
			_listTween.get_Item(i).PlayForward();
		}
	}

	public void PlayReverse()
	{
		for (int i = 0; i < _listTween.Count; i++)
		{
			_listTween.get_Item(i).PlayReverse();
		}
	}

	public void ResetToBeginning()
	{
		for (int i = 0; i < _listTween.Count; i++)
		{
			_listTween.get_Item(i).ResetToBeginning();
		}
	}

	public void SetEnabled(bool enabled)
	{
		foreach (UITweener item in _listTween)
		{
			item.enabled = enabled;
		}
	}
}
