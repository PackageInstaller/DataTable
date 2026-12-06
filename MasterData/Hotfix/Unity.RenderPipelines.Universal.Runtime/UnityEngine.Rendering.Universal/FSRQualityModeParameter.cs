using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public sealed class FSRQualityModeParameter : VolumeParameter<FSRQualityMode>
{
	public FSRQualityModeParameter(FSRQualityMode value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
