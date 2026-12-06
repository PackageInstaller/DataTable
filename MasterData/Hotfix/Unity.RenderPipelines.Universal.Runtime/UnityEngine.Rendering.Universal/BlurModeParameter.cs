using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public sealed class BlurModeParameter : VolumeParameter<BlurMode>
{
	public BlurModeParameter(BlurMode value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
