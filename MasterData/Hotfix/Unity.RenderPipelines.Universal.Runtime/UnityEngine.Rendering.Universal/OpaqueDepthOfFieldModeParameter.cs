using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public sealed class OpaqueDepthOfFieldModeParameter : VolumeParameter<OpaqueDepthOfFieldMode>
{
	public OpaqueDepthOfFieldModeParameter(OpaqueDepthOfFieldMode value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
