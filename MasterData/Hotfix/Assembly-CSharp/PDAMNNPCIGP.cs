using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class PDAMNNPCIGP
{
	private static Dictionary<string, Sprite> PKFPBPGLCII = new Dictionary<string, Sprite>();

	public static Sprite CBCCOEEJCOB(string OICLNGFHCKK)
	{
		if (PKFPBPGLCII.TryGetValue(OICLNGFHCKK, out var value))
		{
			return value;
		}
		value = APCFNMEIDEM.CBCCOEEJCOB(OICLNGFHCKK);
		PKFPBPGLCII.Add(OICLNGFHCKK, value);
		return value;
	}

	public PDAMNNPCIGP()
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

	public static void IOMHBAIFDFB(Sprite IFECOKPIPNB)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, Sprite> item in PKFPBPGLCII)
		{
			if (item.Value == IFECOKPIPNB)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item.Value);
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			PKFPBPGLCII.Remove(item2);
		}
	}

	public static void IMKGPOMMNEO()
	{
		foreach (KeyValuePair<string, Sprite> item in PKFPBPGLCII)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item.Value);
		}
		PKFPBPGLCII.Clear();
	}
}
