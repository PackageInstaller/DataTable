using System;
using UnityEngine.Rendering;

namespace IQIGame.Rendering;

[Serializable]
public sealed class StringParameter : VolumeParameter<string>
{
	public StringParameter(string value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
