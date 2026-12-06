using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public sealed class CompareFunctionParameter : VolumeParameter<CompareFunction>
{
	public CompareFunctionParameter(CompareFunction comp, bool overrideState = false)
		: base(comp, overrideState)
	{
	}
}
