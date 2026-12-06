using System;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UITransitionMgr : MonoBehaviour
{
	public UITexture uiTexture_mask;

	public BoxCollider uiCol_mask;

	public UILabel label_Tip;

	private TweenAlpha _tween;

	public bool InFading
	{
		get
		{
			if (!(uiTexture_mask.alpha > 0f))
			{
				return _tween != null;
			}
			return true;
		}
	}

	private void Awake()
	{
		uiCol_mask.enabled = false;
	}

	private void OnDestroy()
	{
		CleanUp();
		uiCol_mask.enabled = false;
	}

	public void ShowFadeOut(float time, Action finishAction)
	{
		time = Mathf.Max(time, 0f);
		EnableTransition(enable: true, time, finishAction);
	}

	public void ShowFadeIn(float time, Action finishAction)
	{
		time = Mathf.Max(time, 0f);
		EnableTransition(enable: false, time, finishAction);
		ClearFadeOutTip();
	}

	public void ShowFadeOutTip(string fadeOutTip = "")
	{
		GLMisc.SetText(label_Tip, fadeOutTip);
	}

	public void ClearFadeOutTip()
	{
		GLMisc.SetText(label_Tip, "");
	}

	private void EnableTransition(bool enable, float duration, Action finishAction)
	{
		CleanUp();
		if (uiCol_mask != null)
		{
			uiCol_mask.enabled = true;
		}
		if (uiTexture_mask != null)
		{
			float num = (enable ? 0f : 1f);
			float alpha = (enable ? 1f : 0f);
			_tween = TweenAlpha.Begin(uiTexture_mask.gameObject, duration, alpha);
			_tween.from = num;
			_tween.method = UITweener.Method.Linear;
			_tween.ignoreTimeScale = false;
			_tween.SetOnFinished(() =>
			{
				if (uiCol_mask != null)
				{
					uiCol_mask.enabled = false;
				}
				finishAction?.Invoke();
				finishAction = null;
				_tween = null;
			});
		}
		if (label_Tip != null)
		{
			GLMisc.SetActive(label_Tip, in_enable: false);
			GameTimer.CreateOnce("EnableTransition_Tip", 0.5f, null, () =>
			{
				GLMisc.SetActive(label_Tip, in_enable: true);
			});
		}
	}

	private void CleanUp()
	{
		if (_tween != null)
		{
			_tween.Finish();
			_tween = null;
		}
	}
}
