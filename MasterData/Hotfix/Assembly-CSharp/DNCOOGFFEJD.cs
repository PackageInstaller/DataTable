using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DNCOOGFFEJD : global::PHFIDOOFFHI<HIDInputBindPage>
{
	private static List<HIDInputBindPage> CBICHOEICEJ = new List<HIDInputBindPage>();

	public override HIDInputBindPage JICBBPKPFFC(HIDInputBindPage IEELGIJIDAL, Vector3 ACCPPFCJFKG, EBBDKPOGBDM LOILLEENKPO = null)
	{
		ACCPPFCJFKG = ACCPPFCJFKG.normalized;
		Vector3 vector = Quaternion.Inverse(IEELGIJIDAL.transform.rotation) * ACCPPFCJFKG;
		Vector3 vector2 = IEELGIJIDAL.transform.TransformPoint(global::PHFIDOOFFHI<HIDInputBindPage>.HPHANFBAIKM(IEELGIJIDAL.transform as RectTransform, vector));
		float num = float.NegativeInfinity;
		HIDInputBindPage result = null;
		HIDInputBindMainPage rootPage = IEELGIJIDAL.RootPage;
		if (rootPage == null)
		{
			return null;
		}
		foreach (HIDInputBindPage item in rootPage.BDMNJIFIPMJ())
		{
			if (item == IEELGIJIDAL || !item.BAJNGKONOKI() || item.ActiveMode != CHPMMABNCFI.NavigableGrid || (LOILLEENKPO != null && !LOILLEENKPO(item)))
			{
				continue;
			}
			RectTransform rectTransform = item.transform as RectTransform;
			Vector3 position = ((rectTransform != null) ? ((Vector3)rectTransform.rect.center) : Vector3.zero);
			Vector3 rhs = item.transform.TransformPoint(position) - vector2;
			float num2 = Vector3.Dot(ACCPPFCJFKG, rhs);
			if (!(num2 <= 0f))
			{
				float num3 = num2 / rhs.sqrMagnitude;
				if (num3 > num)
				{
					num = num3;
					result = item;
				}
			}
		}
		return result;
	}

	public override void MADLFDAGOMO(HIDInputBindPage IEELGIJIDAL)
	{
		PAHCEPANCHG.OGFNOGCAKBF(IEELGIJIDAL.selectable);
	}

	public override NavigableGridBase OJIFOKNDGKL(HIDInputBindPage IEELGIJIDAL)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBF*/;
	}

	public override bool BAJNGKONOKI(HIDInputBindPage IEELGIJIDAL)
	{
		if (JMPMDLNJKKJ(IEELGIJIDAL))
		{
			return IEELGIJIDAL.ActiveMode == CHPMMABNCFI.NavigableGrid;
		}
		return false;
	}

	public override bool JMPMDLNJKKJ(HIDInputBindPage IEELGIJIDAL)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ != ((byte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override void IGHBHNGFACP(HIDInputBindPage IEELGIJIDAL)
	{
		IEELGIJIDAL.GMOOCAIAIBL();
	}

	public override Graphic GPKBLIIDJNC(HIDInputBindPage IEELGIJIDAL)
	{
		/*Error: Read out of bounds.*/;
	}

	public override void MLOGMAKDOEA(HIDInputBindPage IEELGIJIDAL)
	{
		IEELGIJIDAL.OnSelect();
	}

	public override bool IFGBNHPDIAO(HIDInputBindPage IEELGIJIDAL)
	{
		return true;
	}
}
