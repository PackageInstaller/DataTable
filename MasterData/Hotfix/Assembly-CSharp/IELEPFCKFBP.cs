using System.Collections.Generic;
using UnityEngine;

public class IELEPFCKFBP
{
	private static List<Vector3> IONNGGALPAA = new List<Vector3>();

	public static Vector3 FAMHIPPCGLH(List<Vector3> JBABCDAGHEA, float GIANBBJADPH)
	{
		if (JBABCDAGHEA == null || JBABCDAGHEA.Count <= 0)
		{
			return Vector3.zero;
		}
		if (JBABCDAGHEA.Count == 1)
		{
			return JBABCDAGHEA.get_Item(0);
		}
		Vector3 zero = Vector3.zero;
		IONNGGALPAA = JBABCDAGHEA;
		while (IONNGGALPAA.Count >= 2)
		{
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < IONNGGALPAA.Count - 1; i++)
			{
				Vector3 a = IONNGGALPAA.get_Item(i);
				Vector3 b = IONNGGALPAA.get_Item(i + 1);
				list.Add(Vector3.Lerp(a, b, GIANBBJADPH));
			}
			IONNGGALPAA = list;
		}
		zero = IONNGGALPAA.get_Item(0);
		zero.x = zero.x * 0.5f * (float)Screen.width / 8.53f - (float)Screen.width * 0.5f;
		zero.y = zero.y * 0.5f * (float)Screen.height / 5.85f - (float)Screen.height * 0.5f;
		return zero;
	}

	public IELEPFCKFBP()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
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
