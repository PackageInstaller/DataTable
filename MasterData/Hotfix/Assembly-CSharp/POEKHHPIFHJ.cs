using System.Runtime.CompilerServices;
using UnityEngine;
using XLua.LuaUiBind;

public readonly struct POEKHHPIFHJ
{
	private readonly BOIMMELAFPE KEHOPLPIOGG;

	private readonly Transform LMBHAMODCMB;

	public static POEKHHPIFHJ GBAGCEGMLIF => default;

	public bool AFFJPPPMDLD
	{
		get
		{
			if (KEHOPLPIOGG == null)
			{
				return LMBHAMODCMB != null;
			}
			return true;
		}
	}

	private POEKHHPIFHJ(BOIMMELAFPE IIAFALNHEHI, Transform BEMCLNHDOID)
	{
		KEHOPLPIOGG = IIAFALNHEHI;
		LMBHAMODCMB = BEMCLNHDOID;
	}

	[SpecialName]
	public static POEKHHPIFHJ MEKONCAOKFG(BOIMMELAFPE IIAFALNHEHI)
	{
		return CKJLBPBMKCJ(IIAFALNHEHI);
	}

	public static POEKHHPIFHJ CKJLBPBMKCJ(BOIMMELAFPE IIAFALNHEHI)
	{
		if (IIAFALNHEHI == null)
		{
			return GBAGCEGMLIF;
		}
		return new POEKHHPIFHJ(IIAFALNHEHI, null);
	}

	public static POEKHHPIFHJ FHGLANIDNAJ(LuaBindingNew DFGIIKKMIEJ)
	{
		if (!(DFGIIKKMIEJ != null))
		{
			return GBAGCEGMLIF;
		}
		return AFJFBDFDAPO(DFGIIKKMIEJ.transform);
	}

	public static POEKHHPIFHJ AFJFBDFDAPO(Transform BEMCLNHDOID)
	{
		if (!(BEMCLNHDOID != null))
		{
			return GBAGCEGMLIF;
		}
		return new POEKHHPIFHJ(null, BEMCLNHDOID);
	}

	internal bool MFOOJCIBHGK(POEKHHPIFHJ FAGMGGJEEDO)
	{
		if (KEHOPLPIOGG == FAGMGGJEEDO.KEHOPLPIOGG)
		{
			return LMBHAMODCMB == FAGMGGJEEDO.LMBHAMODCMB;
		}
		return false;
	}

	[SpecialName]
	public static POEKHHPIFHJ MEKONCAOKFG(RectTransform BEMCLNHDOID)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAB*/;
	}

	[SpecialName]
	public static POEKHHPIFHJ MEKONCAOKFG(LuaBindingNew DFGIIKKMIEJ)
	{
		return FHGLANIDNAJ(DFGIIKKMIEJ);
	}

	public void KHHAIAPMDAF(bool IDJOLHPECMD, bool JIKPIJPINNL, bool OKOFJJMGFKA = false, bool PBKIFHNHAEO = false)
	{
		if (KEHOPLPIOGG != null)
		{
			KEHOPLPIOGG.HNEPJGLHLLH(IDJOLHPECMD, JIKPIJPINNL, PBKIFHNHAEO);
		}
		else if (LMBHAMODCMB != null)
		{
			OOJHJOOEOGN.DEJGIFDFBOM(LMBHAMODCMB, IDJOLHPECMD, JIKPIJPINNL, OKOFJJMGFKA, PBKIFHNHAEO);
		}
	}

	[SpecialName]
	public static POEKHHPIFHJ MEKONCAOKFG(Transform BEMCLNHDOID)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAB*/;
	}
}
