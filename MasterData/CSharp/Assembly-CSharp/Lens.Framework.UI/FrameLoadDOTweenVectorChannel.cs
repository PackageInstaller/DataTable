using System;
using UnityEngine;

namespace Lens.Framework.UI;

[Serializable]
public class FrameLoadDOTweenVectorChannel
{
	public bool enabled;

	public Vector3 from;

	public float duration = 0.33f;

	public AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
}
