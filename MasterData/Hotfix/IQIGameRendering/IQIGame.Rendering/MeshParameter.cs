using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Rendering;

[Serializable]
public sealed class MeshParameter : VolumeParameter<Mesh>
{
	public MeshParameter(Mesh value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
