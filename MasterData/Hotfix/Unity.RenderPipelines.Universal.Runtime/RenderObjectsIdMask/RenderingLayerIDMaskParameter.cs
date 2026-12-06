using System;
using System.Diagnostics;
using UnityEngine.Rendering;

namespace RenderObjectsIdMask;

[Serializable]
[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class RenderingLayerIDMaskParameter : VolumeParameter<RenderingLayerIDMask>
{
	public RenderingLayerIDMaskParameter(RenderingLayerIDMask value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
