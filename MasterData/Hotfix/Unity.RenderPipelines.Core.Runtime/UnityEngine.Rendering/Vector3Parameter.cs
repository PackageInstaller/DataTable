using System;
using System.Diagnostics;

namespace UnityEngine.Rendering;

[Serializable]
[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class Vector3Parameter : VolumeParameter<Vector3>
{
	public Vector3Parameter(Vector3 value, bool overrideState = false)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ == 2)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Invalid branch target*/;
	}

	public override void Interp(Vector3 from, Vector3 to, float t)
	{
		m_Value.x = from.x + (to.x - from.x) * t;
		m_Value.y = from.y + (to.y - from.y) * t;
		m_Value.z = from.z + (to.z - from.z) * t;
	}
}
