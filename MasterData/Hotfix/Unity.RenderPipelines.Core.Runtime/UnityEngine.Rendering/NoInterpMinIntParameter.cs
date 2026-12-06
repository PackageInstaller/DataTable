using System;
using System.Diagnostics;

namespace UnityEngine.Rendering;

[Serializable]
[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class NoInterpMinIntParameter : VolumeParameter<int>
{
	public int min;

	public override int value
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloc 49 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
		set
		{
			m_Value = Mathf.Max(value, min);
		}
	}

	public NoInterpMinIntParameter(int value, int min, bool overrideState = false)
		: base(value, overrideState)
	{
		this.min = min;
	}
}
