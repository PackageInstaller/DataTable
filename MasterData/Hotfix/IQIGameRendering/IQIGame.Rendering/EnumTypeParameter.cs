using System;
using UnityEngine.Rendering;

namespace IQIGame.Rendering;

[Serializable]
public sealed class EnumTypeParameter<T> : VolumeParameter<T> where T : Enum
{
	public EnumTypeParameter(T value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
