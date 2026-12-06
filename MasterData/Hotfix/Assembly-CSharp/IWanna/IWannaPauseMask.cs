using System.Collections.Generic;
using UnityEngine;

namespace IWanna;

public class IWannaPauseMask : MonoBehaviour
{
	public static HashSet<IWannaPauseMask> masks = new HashSet<IWannaPauseMask>();

	public unsafe static bool GHPELHCOMMC
	{
		get
		{
			if (*(long*)(nint)/*Error near IL_0001: Stack underflow*/ != 0L)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Unknown opcode: 0x78*/;
		}
	}

	private void OnDisable()
	{
		masks.Remove(this);
	}

	private void OnEnable()
	{
		masks.Add(this);
	}

	public IWannaPauseMask()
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
