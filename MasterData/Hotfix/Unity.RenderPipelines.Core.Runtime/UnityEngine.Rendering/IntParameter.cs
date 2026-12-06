using System;
using System.Diagnostics;

namespace UnityEngine.Rendering;

[Serializable]
[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class IntParameter : VolumeParameter<int>
{
	public IntParameter(int value, bool overrideState = false)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: ldloc 59 (out-of-bounds)*/;
		/*Error near IL_0006: Invalid branch target*/;
	}

	public sealed override void Interp(int from, int to, float t)
	{
		m_Value = (int)((float)from + (float)(to - from) * t);
	}
}
