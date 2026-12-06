using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GF2.FixedMath;
using UnityEngine;

[StructLayout(LayoutKind.Explicit)]
public struct KBCCFPEPHBO
{
	[FieldOffset(0)]
	private PIKMGMLANPM PAPJDGEPNMB;

	[FieldOffset(4)]
	private float PNCCNNBDCBN;

	[FieldOffset(4)]
	private bool GJNGNNLLMJP;

	[FieldOffset(4)]
	private uint LKNAOBMCAOB;

	[FieldOffset(4)]
	private int KPPHBFKJPKM;

	[FieldOffset(4)]
	private fix64 NLNHDOBDMEB;

	[SpecialName]
	public static KBCCFPEPHBO MEKONCAOKFG(float IMBDBDFDNLH)
	{
		return new KBCCFPEPHBO
		{
			PAPJDGEPNMB = PIKMGMLANPM.Float,
			PNCCNNBDCBN = IMBDBDFDNLH
		};
	}

	[SpecialName]
	public static bool MEKONCAOKFG(KBCCFPEPHBO IMBDBDFDNLH)
	{
		PIKMGMLANPM pAPJDGEPNMB = IMBDBDFDNLH.PAPJDGEPNMB;
		if (pAPJDGEPNMB == PIKMGMLANPM.Bool)
		{
			return IMBDBDFDNLH.GJNGNNLLMJP;
		}
		Debug.LogError($"{IMBDBDFDNLH.PAPJDGEPNMB} not implicit bool");
		return false;
	}

	[SpecialName]
	public static uint MEKONCAOKFG(KBCCFPEPHBO IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH.PAPJDGEPNMB)
		{
		case PIKMGMLANPM.Float:
			return (uint)IMBDBDFDNLH.PNCCNNBDCBN;
		case PIKMGMLANPM.Uint:
			return IMBDBDFDNLH.LKNAOBMCAOB;
		case PIKMGMLANPM.Int:
			return (uint)IMBDBDFDNLH.KPPHBFKJPKM;
		case PIKMGMLANPM.Fix64:
			return (uint)IMBDBDFDNLH.NLNHDOBDMEB.MOKLNBFLMFP();
		default:
			Debug.LogError($"{IMBDBDFDNLH.PAPJDGEPNMB} not implicit uint");
			return 0u;
		}
	}

	[SpecialName]
	public static float MEKONCAOKFG(KBCCFPEPHBO IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH.PAPJDGEPNMB)
		{
		case PIKMGMLANPM.Float:
			return IMBDBDFDNLH.PNCCNNBDCBN;
		case PIKMGMLANPM.Uint:
			return IMBDBDFDNLH.LKNAOBMCAOB;
		case PIKMGMLANPM.Int:
			return IMBDBDFDNLH.KPPHBFKJPKM;
		case PIKMGMLANPM.Fix64:
			return IMBDBDFDNLH.NLNHDOBDMEB.AEGDKGKFIEC();
		default:
			Debug.LogError($"{IMBDBDFDNLH.PAPJDGEPNMB} not implicit float");
			return 0f;
		}
	}

	[SpecialName]
	public static KBCCFPEPHBO MEKONCAOKFG(uint IMBDBDFDNLH)
	{
		return new KBCCFPEPHBO
		{
			PAPJDGEPNMB = PIKMGMLANPM.Uint,
			LKNAOBMCAOB = IMBDBDFDNLH
		};
	}

	[SpecialName]
	public static int MEKONCAOKFG(KBCCFPEPHBO IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH.PAPJDGEPNMB)
		{
		case PIKMGMLANPM.Float:
			return (int)IMBDBDFDNLH.PNCCNNBDCBN;
		case PIKMGMLANPM.Uint:
			return (int)IMBDBDFDNLH.LKNAOBMCAOB;
		case PIKMGMLANPM.Int:
			return IMBDBDFDNLH.KPPHBFKJPKM;
		case PIKMGMLANPM.Fix64:
			return IMBDBDFDNLH.NLNHDOBDMEB.MOKLNBFLMFP();
		default:
			Debug.LogError($"{IMBDBDFDNLH.PAPJDGEPNMB} not implicit int");
			return 0;
		}
	}

	[SpecialName]
	public static KBCCFPEPHBO MEKONCAOKFG(int IMBDBDFDNLH)
	{
		return new KBCCFPEPHBO
		{
			PAPJDGEPNMB = PIKMGMLANPM.Int,
			KPPHBFKJPKM = IMBDBDFDNLH
		};
	}

	public override string ToString()
	{
		return PAPJDGEPNMB switch
		{
			PIKMGMLANPM.Float => PNCCNNBDCBN.ToString(), 
			PIKMGMLANPM.Uint => LKNAOBMCAOB.ToString(), 
			PIKMGMLANPM.Int => KPPHBFKJPKM.ToString(), 
			PIKMGMLANPM.Fix64 => NLNHDOBDMEB.ToString(), 
			PIKMGMLANPM.Bool => GJNGNNLLMJP.ToString(), 
			_ => "NULL", 
		};
	}

	[SpecialName]
	public static KBCCFPEPHBO MEKONCAOKFG(fix64 IMBDBDFDNLH)
	{
		return new KBCCFPEPHBO
		{
			PAPJDGEPNMB = PIKMGMLANPM.Fix64,
			NLNHDOBDMEB = IMBDBDFDNLH
		};
	}

	[SpecialName]
	public static fix64 MEKONCAOKFG(KBCCFPEPHBO IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH.PAPJDGEPNMB)
		{
		case PIKMGMLANPM.Float:
			return fix64.MEKONCAOKFG(IMBDBDFDNLH.PNCCNNBDCBN);
		case PIKMGMLANPM.Uint:
			return fix64.MEKONCAOKFG(IMBDBDFDNLH.LKNAOBMCAOB);
		case PIKMGMLANPM.Int:
			return fix64.MEKONCAOKFG(IMBDBDFDNLH.KPPHBFKJPKM);
		case PIKMGMLANPM.Fix64:
			return IMBDBDFDNLH.NLNHDOBDMEB;
		default:
			Debug.LogError($"{IMBDBDFDNLH.PAPJDGEPNMB} not implicit fix64");
			return fix64.MEKONCAOKFG(0);
		}
	}

	[SpecialName]
	public static KBCCFPEPHBO MEKONCAOKFG(bool IMBDBDFDNLH)
	{
		return new KBCCFPEPHBO
		{
			PAPJDGEPNMB = PIKMGMLANPM.Bool,
			GJNGNNLLMJP = IMBDBDFDNLH
		};
	}
}
