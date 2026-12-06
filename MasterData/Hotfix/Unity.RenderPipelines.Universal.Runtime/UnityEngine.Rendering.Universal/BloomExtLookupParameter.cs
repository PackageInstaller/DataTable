using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public sealed class BloomExtLookupParameter : VolumeParameter<BloomExtLookup>
{
	public BloomExtLookupParameter(BloomExtLookup value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
