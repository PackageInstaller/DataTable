using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class FlipScreenAsset : PlayableBehaviour
{
	public FlipScreenMode mode = FlipScreenMode.Horizontal;

	[HideInInspector]
	public double currentTime;

	public float GetWeight(double duration)
	{
		if (duration > 0.0)
		{
			_ = currentTime / duration;
		}
		return 0f;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		currentTime = playable.GetTime();
	}
}
