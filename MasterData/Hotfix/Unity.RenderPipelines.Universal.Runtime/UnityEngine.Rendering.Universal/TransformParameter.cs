using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public class TransformParameter : VolumeParameter<Transform>
{
	public TransformParameter(Transform transform, bool overrideState = false)
		: base(transform, overrideState)
	{
	}
}
