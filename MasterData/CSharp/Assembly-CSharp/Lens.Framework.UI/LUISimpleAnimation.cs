using DG.Tweening;
using UnityEngine;

namespace Lens.Framework.UI;

public class LUISimpleAnimation : MonoBehaviour
{
	[Header("自动旋转")]
	public bool enableRotate;

	[Range(-1f, 1f)]
	public int rotateDirection = 1;

	public float rotateTime = 1f;

	public Ease easeRotate = Ease.Linear;

	private Tween rotateTween;

	[Header("自动缩放")]
	public bool enableScale;

	public Vector2 minScaleTarget = Vector2.zero;

	public Vector2 maxScaleTarget = Vector2.one;

	public float scaleTime = 1f;

	public Ease easeScale = Ease.InOutQuad;

	private Tween scaleTween;

	[Header("自动透明度")]
	public bool enableAlpha;

	public float minAlphaTarget;

	public float maxAlphaTarget = 1f;

	public float alphaTime = 1f;

	private Tween alphaTween;

	private void OnEnable()
	{
		KillTweens();
		if (enableRotate)
		{
			rotateTween = transform.DOLocalRotate(new Vector3(0f, 0f, transform.localEulerAngles.z + 360f * (float)rotateDirection), rotateTime, RotateMode.FastBeyond360).SetAutoKill(autoKillOnCompletion: false).SetUpdate(isIndependentUpdate: true)
				.SetEase(easeRotate)
				.SetLoops(-1);
		}
		if (enableScale)
		{
			transform.localScale = new Vector3(minScaleTarget.x, minScaleTarget.y, 1f);
			scaleTween = transform.DOScale(new Vector3(maxScaleTarget.x, maxScaleTarget.y, 1f), scaleTime).SetAutoKill(autoKillOnCompletion: false).SetUpdate(isIndependentUpdate: true)
				.SetEase(easeScale)
				.SetLoops(-1, LoopType.Yoyo);
		}
		if (enableAlpha)
		{
			CanvasGroup component = null;
			if (!TryGetComponent<CanvasGroup>(out component))
			{
				component = gameObject.AddComponent<CanvasGroup>();
			}
			component.alpha = minAlphaTarget;
			alphaTween = component.DOFade(maxAlphaTarget, alphaTime).SetAutoKill(autoKillOnCompletion: false).SetUpdate(isIndependentUpdate: true)
				.SetLoops(-1, LoopType.Yoyo)
				.SetLink(component.gameObject, LinkBehaviour.KillOnDestroy);
		}
	}

	private void OnDisable()
	{
		KillTweens();
	}

	private void OnDestroy()
	{
		KillTweens();
	}

	private void KillTweens()
	{
		KillTween(ref rotateTween);
		KillTween(ref scaleTween);
		KillTween(ref alphaTween);
	}

	private static void KillTween(ref Tween tween)
	{
		if (tween != null && tween.IsActive())
		{
			tween.Kill();
		}
		tween = null;
	}
}
