using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public sealed class MaskModeParameter : VolumeParameter<MaskMode>
{
	public MaskModeParameter(MaskMode value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
