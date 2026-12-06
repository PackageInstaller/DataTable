using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class LAAOOEIGHKJ
{
	private static Dictionary<string, Sprite> PKFPBPGLCII = new Dictionary<string, Sprite>();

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

	public static T HNHGCLLFBGC<T>(Transform PPJGFEAOAKE) where T : Component
	{
		while (PPJGFEAOAKE != null)
		{
			T component = PPJGFEAOAKE.GetComponent<T>();
			if (component != null)
			{
				return component;
			}
			PPJGFEAOAKE = PPJGFEAOAKE.parent;
		}
		return null;
	}

	public static void IMKGPOMMNEO()
	{
		foreach (KeyValuePair<string, Sprite> item in PKFPBPGLCII)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item.Value);
		}
		PKFPBPGLCII.Clear();
	}

	public LAAOOEIGHKJ()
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

	public static void EGLKJCPBMCJ(Image HOLIGFLIEDK, Image BBDDHBNPOCI, uint LLHOLOLDGHL)
	{
		if (LLHOLOLDGHL != 0)
		{
			string format = "UIRes/Atlas/ActivityMiniGame/TpsShoot/Img_TpsShoot_{0}_Shadow";
			string format2 = "UIRes/Atlas/ActivityMiniGame/TpsShoot/Img_TpsShoot_{0}";
			string arg = "";
			switch (LLHOLOLDGHL)
			{
			case 1u:
				arg = "B";
				break;
			case 2u:
				arg = "A";
				break;
			case 3u:
				arg = "S";
				break;
			case 4u:
				arg = "SS";
				break;
			}
			if (BBDDHBNPOCI != null)
			{
				BBDDHBNPOCI.sprite = CBCCOEEJCOB(string.Format(format, arg));
			}
			HOLIGFLIEDK.sprite = CBCCOEEJCOB(string.Format(format2, arg));
		}
		else
		{
			if (BBDDHBNPOCI != null)
			{
				BBDDHBNPOCI.sprite = CBCCOEEJCOB($"UIRes/Atlas/ActivityMiniGame/TpsShoot/Img_TpsShoot_None_Shadow");
			}
			HOLIGFLIEDK.sprite = CBCCOEEJCOB($"UIRes/Atlas/ActivityMiniGame/TpsShoot/Img_TpsShoot_None");
		}
	}
}
