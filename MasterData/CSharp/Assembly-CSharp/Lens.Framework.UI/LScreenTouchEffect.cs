using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

public class LScreenTouchEffect : LScreenTouch
{
	private class TouchEffect
	{
		public GameObject go;

		public RectTransform rectTransform;

		public Coroutine coroutine;
	}

	public GameObject effectObject;

	[Range(0f, 5f)]
	public float duration = 1f;

	public int maxExistCount = 5;

	private readonly Queue<TouchEffect> m_usedEffectPool = new Queue<TouchEffect>();

	private readonly Queue<TouchEffect> m_unusedEffectPool = new Queue<TouchEffect>();

	protected override void OnTouch()
	{
		base.OnTouch();
		PlayEffect();
	}

	private void PlayEffect()
	{
		if ((bool)effectObject && maxExistCount > 0)
		{
			TouchEffect touchEffect = CreateEffect();
			touchEffect.coroutine = StartCoroutine(PLayEffectRoutine(touchEffect));
		}
	}

	private IEnumerator PLayEffectRoutine(TouchEffect effect)
	{
		effect.rectTransform.anchoredPosition = m_touchPoint;
		effect.go.SetActive(value: true);
		yield return new WaitForSeconds(duration);
		RecycleEffect(effect);
	}

	private TouchEffect CreateEffect()
	{
		TouchEffect touchEffect;
		if (m_unusedEffectPool.Count > 0)
		{
			touchEffect = m_unusedEffectPool.Dequeue();
			m_usedEffectPool.Enqueue(touchEffect);
			return touchEffect;
		}
		if (m_usedEffectPool.Count < maxExistCount)
		{
			GameObject result = AzurAssets.Instantiate(effectObject, isAsync: false, transform).Result;
			touchEffect = new TouchEffect
			{
				go = result,
				rectTransform = result.GetComponent<RectTransform>()
			};
			m_usedEffectPool.Enqueue(touchEffect);
			return touchEffect;
		}
		touchEffect = m_usedEffectPool.Dequeue();
		if (touchEffect.coroutine != null)
		{
			StopCoroutine(touchEffect.coroutine);
		}
		touchEffect.go.SetActive(value: false);
		m_usedEffectPool.Enqueue(touchEffect);
		return touchEffect;
	}

	private void RecycleEffect(TouchEffect effect)
	{
		m_usedEffectPool.Dequeue();
		m_unusedEffectPool.Enqueue(effect);
		effect.go.SetActive(value: false);
	}
}
