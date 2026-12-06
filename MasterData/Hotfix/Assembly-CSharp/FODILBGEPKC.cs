using System;
using UnityEngine;

public struct FODILBGEPKC
{
	public uint BJHIGAPDGBP;

	public uint OIHOGHDOJED;

	public uint DLNMMODBIIJ;

	public static bool HPDKHEDKEFP(Span<FODILBGEPKC> LFKBGHAIOAA, out FODILBGEPKC JGBDIPMBBDA)
	{
		JGBDIPMBBDA = default;
		if (LFKBGHAIOAA == null || LFKBGHAIOAA.Length == 0)
		{
			return false;
		}
		uint num = 0u;
		Span<FODILBGEPKC> span = LFKBGHAIOAA;
		for (int i = 0; i < span.Length; i++)
		{
			FODILBGEPKC fODILBGEPKC = span.get_Item(i);
			num += fODILBGEPKC.OIHOGHDOJED;
		}
		if (num == 0)
		{
			JGBDIPMBBDA = LFKBGHAIOAA.get_Item(0);
			return true;
		}
		uint num2 = HPDKHEDKEFP(num);
		for (int j = 0; j < LFKBGHAIOAA.Length; j++)
		{
			FODILBGEPKC fODILBGEPKC2 = LFKBGHAIOAA.get_Item(j);
			if (num2 <= fODILBGEPKC2.OIHOGHDOJED)
			{
				JGBDIPMBBDA = fODILBGEPKC2;
				return true;
			}
			num2 -= fODILBGEPKC2.OIHOGHDOJED;
		}
		return false;
	}

	public static uint HPDKHEDKEFP(uint HIDMHKCBMGC)
	{
		return (uint)UnityEngine.Random.Range(0, (int)HIDMHKCBMGC);
	}

	public FODILBGEPKC(uint IHCHOJFOAAJ, uint HKBKMKOIBMD, uint INBEPFFJIJG = 0u)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		OIHOGHDOJED = HKBKMKOIBMD;
		DLNMMODBIIJ = INBEPFFJIJG;
	}
}
