using System;
using DG.Tweening;
using UnityEngine;

public class CUGamingTween : MonoBehaviour
{
	[Header("动效——大小")]
	public RectTransform uiNode_scale;

	[Header("动效——淡入")]
	public CanvasGroup uiNode_alpha;

	[Header("动效——抖动")]
	public RectTransform uiRect_shake;

	private int _range = 4;

	public void CB_DoTween()
	{
		DoCuteInTween(cutIn: true, () =>
		{
			_range = 8;
			DoShakeIcon();
			Invoke("Delay_CutIn", 0.8f);
		});
	}

	private void Delay_CutIn()
	{
		DoCuteInTween(cutIn: false);
	}

	private void DoCuteInTween(bool cutIn, Action action = null)
	{
		uiNode_scale.localScale = (cutIn ? (8f * Vector3.one) : Vector3.one);
		Vector3 endValue = (cutIn ? Vector3.one : (8f * Vector3.one));
		DOTween.To(() => uiNode_scale.localScale, (Vector3 a) =>
		{
			uiNode_scale.localScale = a;
		}, endValue, 0.6f);
		uiNode_alpha.alpha = ((!cutIn) ? 1 : 0);
		float endValue2 = (cutIn ? 1 : 0);
		DOTween.To(() => uiNode_alpha.alpha, (float a) =>
		{
			uiNode_alpha.alpha = a;
		}, endValue2, 0.6f).OnComplete(() =>
		{
			action?.Invoke();
		});
	}

	private void DoShakeIcon()
	{
		if (_range != 0)
		{
			_range = -_range;
			_range = ((_range + _range > 0) ? (-2) : 2);
			DOTween.To(endValue: new Vector3(0f, 0f, _range), getter: () => uiRect_shake.localRotation, setter: (Quaternion a) =>
			{
				uiRect_shake.localRotation = a;
			}, duration: 0.4f).OnComplete(DoShakeIcon);
		}
	}
}
