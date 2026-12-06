using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public sealed class StringListParameter : VolumeParameter<string[]>
{
	public StringListParameter(string[] value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
