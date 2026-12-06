using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class AttachedEffectRoot : MonoBehaviour
{
	public static bool FPALKCAPAFH(Transform IEELGIJIDAL, List<AttachedEffectRoot> JBNPLDCCILC)
	{
		if (IEELGIJIDAL == null || JBNPLDCCILC == null)
		{
			return false;
		}
		for (int i = 0; i < JBNPLDCCILC.Count; i++)
		{
			AttachedEffectRoot attachedEffectRoot = JBNPLDCCILC.get_Item(i);
			if (attachedEffectRoot != null && IEELGIJIDAL.IsChildOf(attachedEffectRoot.transform))
			{
				return true;
			}
		}
		return false;
	}

	public AttachedEffectRoot()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
