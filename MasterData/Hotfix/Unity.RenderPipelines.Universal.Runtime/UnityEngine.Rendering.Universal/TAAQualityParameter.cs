using System;
using System.Diagnostics;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class TAAQualityParameter : VolumeParameter<TAAQualityEnum>
{
	public TAAQualityParameter(TAAQualityEnum quality, bool overrideState = false)
		: base(quality, overrideState)
	{
	}
}
