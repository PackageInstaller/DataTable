using System;
using DG.Tweening;
using UnityEngine;

namespace CSnap.UIFramework;

public class SlideScreenTransition : ATransitionComponent
{
	public enum Position
	{
		None,
		Left,
		Right,
		Top,
		Bottom
	}

	[SerializeField]
	protected Position origin = Position.Left;

	[SerializeField]
	protected bool isOutAnimation;

	[SerializeField]
	protected float duration = 0.5f;

	[SerializeField]
	protected bool doFade;

	[SerializeField]
	protected float fadeDurationPercent = 0.5f;

	[SerializeField]
	protected Ease ease = Ease.Linear;

	public Position Origin
	{
		get
		{
			return origin;
		}
		set
		{
			origin = value;
		}
	}

	public override void Animate(Transform target, Action callWhenFinished)
	{
		RectTransform rTransform = target as RectTransform;
		Vector2 origAnchoredPos = rTransform.anchoredPosition;
		Vector3 vector = Vector3.zero;
		switch (origin)
		{
		case Position.Left:
			vector = new Vector3(0f - rTransform.rect.width, 0f, 0f);
			break;
		case Position.Right:
			vector = new Vector3(rTransform.rect.width, 0f, 0f);
			break;
		case Position.Top:
			vector = new Vector3(0f, rTransform.rect.height, 0f);
			break;
		case Position.Bottom:
			vector = new Vector3(0f, 0f - rTransform.rect.height, 0f);
			break;
		}
		rTransform.anchoredPosition = (isOutAnimation ? Vector3.zero : vector);
		rTransform.DOKill();
		CanvasGroup canvasGroup = null;
		if (doFade)
		{
			canvasGroup = rTransform.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = rTransform.gameObject.AddComponent<CanvasGroup>();
			}
			canvasGroup.DOFade(isOutAnimation ? 0f : 1f, duration * fadeDurationPercent);
		}
		rTransform.DOAnchorPos(isOutAnimation ? vector : Vector3.zero, duration, snapping: true).SetEase(ease).OnComplete(() =>
		{
			callWhenFinished();
			rTransform.anchoredPosition = origAnchoredPos;
			if (canvasGroup != null)
			{
				canvasGroup.alpha = 1f;
			}
		})
			.SetUpdate(isIndependentUpdate: true);
	}
}
