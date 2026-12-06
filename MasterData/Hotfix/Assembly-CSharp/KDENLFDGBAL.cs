using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class KDENLFDGBAL
{
	[CompilerGenerated]
	private sealed class HJGDCMJJHNE
	{
		public Text text;

		public HJGDCMJJHNE()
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

		internal void EPIPJBFBNBJ(float value)
		{
			text.text = Mathf.FloorToInt(value).ToString();
		}
	}

	public static bool DCNIOJIMHCP()
	{
		return new System.Random((int)DateTime.Now.Ticks).Next(0, 2) == 0;
	}

	public static IADHMLHGDHL GADEFNBEGOF(List<IADHMLHGDHL> CJEKECLDEIP, int MKEMAJFGGCH)
	{
		int num = 0;
		foreach (IADHMLHGDHL item in CJEKECLDEIP)
		{
			num += (int)item.HKBKMKOIBMD;
		}
		int num2 = new System.Random((int)DateTime.Now.Ticks + MKEMAJFGGCH).Next(1, num);
		int num3 = 0;
		IADHMLHGDHL result = CJEKECLDEIP.get_Item(0);
		foreach (IADHMLHGDHL item2 in CJEKECLDEIP)
		{
			num3 += (int)item2.HKBKMKOIBMD;
			if (num2 < num3)
			{
				result = item2;
				break;
			}
		}
		return result;
	}

	public KDENLFDGBAL()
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

	public static float MOHBFIJMDCO(List<float> GPJPINHPBKL, int MKEMAJFGGCH)
	{
		int index = new System.Random((int)DateTime.Now.Ticks + MKEMAJFGGCH).Next(0, GPJPINHPBKL.Count);
		return GPJPINHPBKL.get_Item(index);
	}

	public static int MNHLJGBKJFI(int AHODKMPDNEP, int HIDMHKCBMGC)
	{
		return new System.Random((int)DateTime.Now.Ticks).Next(AHODKMPDNEP, HIDMHKCBMGC);
	}

	public static void KEBCHGBMFBC(Text EFAOABPGIJN, int NCEOBKHILFF, float MKLGCENPBKL)
	{
		HJGDCMJJHNE hJGDCMJJHNE = new HJGDCMJJHNE();
		hJGDCMJJHNE.text = EFAOABPGIJN;
		int result = 0;
		int.TryParse(hJGDCMJJHNE.text.text, out result);
		DOTween.To((float value) =>
		{
			hJGDCMJJHNE.text.text = Mathf.FloorToInt(value).ToString();
		}, result, NCEOBKHILFF, MKLGCENPBKL);
	}
}
