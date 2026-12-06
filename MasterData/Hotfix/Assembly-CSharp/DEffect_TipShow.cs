using System;
using DG.Tweening;
using UnityEngine;

public class DEffect_TipShow : MonoBehaviour
{
	[Header("淡入")]
	public UIWidget uiWdg_appear;

	public CanvasGroup uiCanvas_appear;

	private static readonly float APPEAR_TIME = 0.3f;

	private void OnEnable()
	{
		if (uiWdg_appear != null)
		{
			uiWdg_appear.alpha = 0f;
			DOTween.To(() => uiWdg_appear.alpha, (float a) =>
			{
				uiWdg_appear.alpha = a;
			}, 1f, APPEAR_TIME);
		}
		else if (uiCanvas_appear != null)
		{
			uiCanvas_appear.alpha = 0f;
			DOTween.To(() => uiCanvas_appear.alpha, (float a) =>
			{
				uiCanvas_appear.alpha = a;
			}, 1f, APPEAR_TIME);
		}
	}

	public void FinishDone(Action action)
	{
		if (uiWdg_appear != null)
		{
			((Tween)DOTween.To(() => uiWdg_appear.alpha, (float a) =>
			{
				uiWdg_appear.alpha = a;
			}, 0f, APPEAR_TIME)).OnComplete((TweenCallback)action.Invoke);
		}
		else if (uiCanvas_appear != null)
		{
			((Tween)DOTween.To(() => uiCanvas_appear.alpha, (float a) =>
			{
				uiCanvas_appear.alpha = a;
			}, 0f, APPEAR_TIME)).OnComplete((TweenCallback)action.Invoke);
		}
	}
}
