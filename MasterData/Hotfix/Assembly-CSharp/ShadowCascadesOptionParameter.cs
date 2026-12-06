using System;
using System.Diagnostics;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[Serializable]
[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class ShadowCascadesOptionParameter : VolumeParameter<ShadowCascadesOption>
{
}
