using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IgnoreFontReplace : MonoBehaviour
{
	private static Dictionary<int, Font> AJOOPLJECMD = new Dictionary<int, Font>();

	private void OnDestroy()
	{
		Text component = GetComponent<Text>();
		if (component != null)
		{
			AJOOPLJECMD.Remove(component.GetInstanceID());
		}
	}

	public IgnoreFontReplace()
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

	public static void PENGCMOONDB(Text EFAOABPGIJN)
	{
		if (!(EFAOABPGIJN == null))
		{
			int instanceID = EFAOABPGIJN.GetInstanceID();
			if (AJOOPLJECMD.TryGetValue(instanceID, out var value) && value != null)
			{
				EFAOABPGIJN.font = value;
				AJOOPLJECMD.Remove(instanceID);
			}
		}
	}

	public static void GLDMKEPPGAJ(Text EFAOABPGIJN)
	{
		if (!(EFAOABPGIJN == null) && !(EFAOABPGIJN.font == null))
		{
			int instanceID = EFAOABPGIJN.GetInstanceID();
			if (!AJOOPLJECMD.ContainsKey(instanceID))
			{
				AJOOPLJECMD.set_Item(instanceID, EFAOABPGIJN.font);
			}
		}
	}
}
