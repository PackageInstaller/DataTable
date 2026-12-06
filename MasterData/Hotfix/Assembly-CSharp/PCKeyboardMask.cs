using System.Collections.Generic;
using UnityEngine;

public class PCKeyboardMask : MonoBehaviour
{
	public static HashSet<PCKeyboardMask> masks = new HashSet<PCKeyboardMask>();

	public bool DisableEsc;

	private void OnEnable()
	{
		masks.Add(this);
	}

	private void OnDisable()
	{
		masks.Remove(this);
	}

	public PCKeyboardMask()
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
