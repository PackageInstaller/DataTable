using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public sealed class Matrix4x4Parameter : VolumeParameter<Matrix4x4>
{
	public Matrix4x4Parameter(Matrix4x4 value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
