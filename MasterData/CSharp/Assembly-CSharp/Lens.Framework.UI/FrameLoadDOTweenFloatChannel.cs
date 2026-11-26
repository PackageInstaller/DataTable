using System;
using UnityEngine;

namespace Lens.Framework.UI;

[Serializable]
public class FrameLoadDOTweenFloatChannel
{
	public bool enabled;

	public float from;

	public float duration = 0.15f;

	public AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
}
