using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public sealed class EdgeDetectModeParameter : VolumeParameter<EdgeDetectMode>
{
	public EdgeDetectModeParameter(EdgeDetectMode value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
