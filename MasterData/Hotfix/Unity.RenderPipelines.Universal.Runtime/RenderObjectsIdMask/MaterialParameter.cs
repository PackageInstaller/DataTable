using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderObjectsIdMask;

[Serializable]
[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class MaterialParameter : VolumeParameter<Material>
{
	public MaterialParameter(Material value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
