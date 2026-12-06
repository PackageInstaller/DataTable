using System;
using System.Runtime.CompilerServices;

internal sealed class AHKOBDHKJLC
{
	private const uint OGAHHPILDFA = 300002100u;

	private static readonly JLAHABOIFDG[] MPIOKFLCACJ = new JLAHABOIFDG[1]
	{
		new JLAHABOIFDG(300002100u, DLLFLODBMKH.FreezeCombatTarget | DLLFLODBMKH.SuppressVisionTargetUpdate | DLLFLODBMKH.SuppressDamageRetarget | DLLFLODBMKH.SuppressDamagePosition)
	};

	private APKDFHKGHHC PLJOOIHIJJM;

	private Action<DLLFLODBMKH> FMLFGBAEEAN;

	[CompilerGenerated]
	private DLLFLODBMKH AKLNBPNJBHC__BackingField;

	public DLLFLODBMKH OPPHCEPEMAN
	{
		[CompilerGenerated]
		get
		{
			return AKLNBPNJBHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AKLNBPNJBHC__BackingField = value;
		}
	}

	public void BJDOOBMGAJD()
	{
		if (PLJOOIHIJJM != null)
		{
			PLJOOIHIJJM.JIKNNAGFGJO.MODICEEOPPK(JIKNNAGFGJO);
		}
		PLJOOIHIJJM = null;
		FMLFGBAEEAN = null;
		OPPHCEPEMAN = DLLFLODBMKH.None;
	}

	public void OOBMAFNFHCM()
	{
		DLLFLODBMKH dLLFLODBMKH = DLLFLODBMKH.None;
		if (PLJOOIHIJJM != null)
		{
			JLAHABOIFDG[] mPIOKFLCACJ = MPIOKFLCACJ;
			for (int i = 0; i < mPIOKFLCACJ.Length; i++)
			{
				JLAHABOIFDG jLAHABOIFDG = mPIOKFLCACJ[i];
				if (PLJOOIHIJJM.DLOCKPDAGCO(jLAHABOIFDG.EFGJAIHBMAI))
				{
					dLLFLODBMKH |= jLAHABOIFDG.NOIONHMEMJM;
				}
			}
		}
		if (dLLFLODBMKH != OPPHCEPEMAN || FMLFGBAEEAN != null)
		{
			OPPHCEPEMAN = dLLFLODBMKH;
			FMLFGBAEEAN?.Invoke(OPPHCEPEMAN);
		}
	}

	private void JIKNNAGFGJO(uint DONIJOKCEHD)
	{
		JLAHABOIFDG[] mPIOKFLCACJ = MPIOKFLCACJ;
		foreach (JLAHABOIFDG jLAHABOIFDG in mPIOKFLCACJ)
		{
			if (jLAHABOIFDG.EFGJAIHBMAI == DONIJOKCEHD)
			{
				OOBMAFNFHCM();
				break;
			}
		}
	}

	public AHKOBDHKJLC()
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

	public void DNGOOEBKGBL(APKDFHKGHHC AOOCEFJGDFA, Action<DLLFLODBMKH> JBFIEGDMDHP)
	{
		BJDOOBMGAJD();
		PLJOOIHIJJM = AOOCEFJGDFA;
		FMLFGBAEEAN = JBFIEGDMDHP;
		if (PLJOOIHIJJM != null)
		{
			PLJOOIHIJJM.JIKNNAGFGJO.BKLNOBHICGJ(JIKNNAGFGJO);
		}
		OOBMAFNFHCM();
	}
}
