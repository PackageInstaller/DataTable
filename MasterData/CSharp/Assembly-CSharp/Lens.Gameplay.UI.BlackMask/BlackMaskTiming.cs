using UnityEngine;

namespace Lens.Gameplay.UI.BlackMask;

public struct BlackMaskTiming
{
	public float FadeInSeconds;

	public float StaySeconds;

	public float FadeOutSeconds;

	public static readonly BlackMaskTiming Zero;

	public float TotalSeconds => FadeInSeconds + StaySeconds + FadeOutSeconds;

	public static BlackMaskTiming FromSegments(float fadeIn, float stay, float fadeOut)
	{
		return new BlackMaskTiming
		{
			FadeInSeconds = Mathf.Max(0f, fadeIn),
			StaySeconds = Mathf.Max(0f, stay),
			FadeOutSeconds = Mathf.Max(0f, fadeOut)
		};
	}
}
