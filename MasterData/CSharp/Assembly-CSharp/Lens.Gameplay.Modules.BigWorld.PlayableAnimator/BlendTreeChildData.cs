using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class BlendTreeChildData
{
	public bool isLoop;

	public float threshold;

	public Vector2 position;

	public float timeScale;

	public float cycleOffset;

	public string directBlendParameter;

	public bool mirror;

	public BlendTreeChildData DeepCopy()
	{
		return new BlendTreeChildData
		{
			isLoop = isLoop,
			threshold = threshold,
			position = position,
			timeScale = timeScale,
			cycleOffset = cycleOffset,
			directBlendParameter = directBlendParameter,
			mirror = mirror
		};
	}
}
