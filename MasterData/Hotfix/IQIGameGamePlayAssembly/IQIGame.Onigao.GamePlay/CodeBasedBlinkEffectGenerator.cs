using System.Collections.Generic;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class CodeBasedBlinkEffectGenerator : Singleton<CodeBasedBlinkEffectGenerator>
{
	private Dictionary<CanvasGroup, Sequence> _effects;

	private CodeBasedBlinkEffectGenerator()
	{
		_effects = new Dictionary<CanvasGroup, Sequence>();
	}

	public void StartBlink(CanvasGroup target, float semiCycleTime, float maxAlpha, float minAlpha)
	{
		if (!_effects.ContainsKey(target))
		{
			Sequence sequence = GenerateBlinkEffect(target, semiCycleTime, maxAlpha, minAlpha);
			sequence.Play();
			_effects.Add(target, sequence);
		}
	}

	public void StopBlink(CanvasGroup target)
	{
		if (_effects.Remove(target, out var value))
		{
			value.Kill();
			target.alpha = 1f;
		}
	}

	private static Sequence GenerateBlinkEffect(CanvasGroup canvasGroup, float semiCycleTime, float max, float min)
	{
		float startTime = Time.realtimeSinceStartup;
		float speed = (max - min) / semiCycleTime;
		return DOTween.Sequence().SetTarget(canvasGroup).SetLink(canvasGroup.gameObject)
			.OnUpdate(() =>
			{
				float num = Time.realtimeSinceStartup - startTime;
				int num2 = (int)(num / semiCycleTime);
				float num3 = num - (float)num2 * semiCycleTime;
				if (num2 % 2 == 0)
				{
					canvasGroup.alpha = Mathf.Clamp(max - num3 * speed, min, max);
				}
				else
				{
					canvasGroup.alpha = Mathf.Clamp(min + num3 * speed, min, max);
				}
			})
			.SetLoops(-1);
	}
}
