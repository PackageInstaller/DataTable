using System.Collections;
using UnityEngine;

namespace Lens.Framework.UI.CoroutineTween;

public class YTweenRunner<T> where T : struct, IYTweenValue
{
	protected MonoBehaviour m_CoroutineContainer;

	protected IEnumerator m_Tween;

	private static IEnumerator Start(T tweenInfo)
	{
		if (tweenInfo.ValidTarget())
		{
			float elapsedTime = 0f;
			while (elapsedTime < tweenInfo.duration)
			{
				elapsedTime += (tweenInfo.ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime);
				float floatPercentage = Mathf.Clamp01(elapsedTime / tweenInfo.duration);
				tweenInfo.TweenValue(floatPercentage, finish: false);
				yield return null;
			}
			tweenInfo.TweenValue(1f, finish: true);
		}
	}

	public void Init(MonoBehaviour coroutineContainer)
	{
		m_CoroutineContainer = coroutineContainer;
	}

	public void StartTween(T info)
	{
		if (!(m_CoroutineContainer == null))
		{
			StopTween();
			if (!m_CoroutineContainer.gameObject.activeInHierarchy)
			{
				info.TweenValue(1f, finish: true);
				return;
			}
			m_Tween = Start(info);
			m_CoroutineContainer.StartCoroutine(m_Tween);
		}
	}

	public void StopTween()
	{
		if (m_Tween != null)
		{
			m_CoroutineContainer.StopCoroutine(m_Tween);
			m_Tween = null;
		}
	}
}
