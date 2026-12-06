using System.Collections.Generic;
using UnityEngine;

public class GFInputMask : MonoBehaviour
{
	private static HashSet<GFInputMask> FOOAEEBOOBK = new HashSet<GFInputMask>();

	public static bool GHPELHCOMMC
	{
		get
		{
			int num = 0;
			foreach (GFInputMask item in FOOAEEBOOBK)
			{
				if (item != null && item.enabled)
				{
					num++;
				}
			}
			return num > 0;
		}
	}

	public GFInputMask()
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

	private void OnDisable()
	{
		FOOAEEBOOBK.Remove(this);
	}

	private void OnEnable()
	{
		FOOAEEBOOBK.Add(this);
	}
}
