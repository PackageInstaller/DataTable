using System;
using System.Diagnostics;

namespace UnityEngine.Rendering;

[Serializable]
[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class NoInterpMinFloatParameter : VolumeParameter<float>
{
	public float min;

	public override float value
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((object)/*Error near IL_0005: Stack underflow*/ == null)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		set
		{
			m_Value = Mathf.Max(value, min);
		}
	}

	public NoInterpMinFloatParameter(float value, float min, bool overrideState = false)
		: base(value, overrideState)
	{
		this.min = min;
	}
}
