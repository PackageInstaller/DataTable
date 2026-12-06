using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public sealed class ScanLineExModeParameter : VolumeParameter<ScanLineExMode>
{
	public ScanLineExModeParameter(ScanLineExMode value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
