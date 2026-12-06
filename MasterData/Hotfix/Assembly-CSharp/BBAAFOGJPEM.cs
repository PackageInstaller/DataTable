using UnityEngine;
using UnityEngine.UI;

public class BBAAFOGJPEM : global::PHFIDOOFFHI<NavigableGridBase>
{
	public override void MADLFDAGOMO(NavigableGridBase IEELGIJIDAL)
	{
	}

	public override Graphic GPKBLIIDJNC(NavigableGridBase IEELGIJIDAL)
	{
		/*Error: Read out of bounds.*/;
	}

	public override void MLOGMAKDOEA(NavigableGridBase IEELGIJIDAL)
	{
		IEELGIJIDAL.OnSelect();
	}

	public override bool BAJNGKONOKI(NavigableGridBase IEELGIJIDAL)
	{
		return JMPMDLNJKKJ(IEELGIJIDAL);
	}

	public override NavigableGridBase OJIFOKNDGKL(NavigableGridBase IEELGIJIDAL)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBF*/;
	}

	public override void IGHBHNGFACP(NavigableGridBase IEELGIJIDAL)
	{
		IEELGIJIDAL.GMOOCAIAIBL();
	}

	public override NavigableGridBase JICBBPKPFFC(NavigableGridBase IEELGIJIDAL, Vector3 ACCPPFCJFKG, EBBDKPOGBDM LOILLEENKPO = null)
	{
		ACCPPFCJFKG = ACCPPFCJFKG.normalized;
		Vector3 vector = Quaternion.Inverse(IEELGIJIDAL.transform.rotation) * ACCPPFCJFKG;
		Vector3 vector2 = IEELGIJIDAL.transform.TransformPoint(global::PHFIDOOFFHI<NavigableGridBase>.HPHANFBAIKM(IEELGIJIDAL.transform as RectTransform, vector));
		float num = float.NegativeInfinity;
		NavigableGridBase result = null;
		HIDInputBindMainPage hIDInputBindMainPage = IEELGIJIDAL.IGNIHPPEKHK();
		if (hIDInputBindMainPage == null)
		{
			return null;
		}
		foreach (NavigableGridBase item in hIDInputBindMainPage.CELKBGMJPAE())
		{
			if (item == IEELGIJIDAL || !item.BAJNGKONOKI() || (LOILLEENKPO != null && !LOILLEENKPO(item)))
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

	public override bool JMPMDLNJKKJ(NavigableGridBase IEELGIJIDAL)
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

	public override bool IFGBNHPDIAO(NavigableGridBase IEELGIJIDAL)
	{
		return true;
	}
}
