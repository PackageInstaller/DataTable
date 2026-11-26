using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class GameplayMathUtil
{
	public static float GetAlpha(float curTime, float duration, EEaseInOutType style)
	{
		if (duration <= 0f)
		{
			return 1f;
		}
		float num = Mathf.Clamp(curTime / duration, 0f, 1f);
		switch (style)
		{
		case EEaseInOutType.CutIn:
			num = 1f;
			break;
		case EEaseInOutType.Linear:
			num = num;
			break;
		case EEaseInOutType.EaseIn:
			num = 1f - Mathf.Sin(MathF.PI * (1f - num) / 2f);
			break;
		case EEaseInOutType.EaseOut:
			num = Mathf.Sin(MathF.PI * num / 2f);
			break;
		case EEaseInOutType.EaseInOut:
			num = 0.5f * (Mathf.Sin(MathF.PI * (2f * num - 1f) / 2f) + 1f);
			break;
		}
		return Mathf.Clamp(num, 0f, 1f);
	}
}
