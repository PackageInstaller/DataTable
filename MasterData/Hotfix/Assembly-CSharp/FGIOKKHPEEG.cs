using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class FGIOKKHPEEG
{
	private readonly NECLILPFLMN[] FDIEKLICBPK;

	[CompilerGenerated]
	private readonly uint KBJKMABMGCE__BackingField;

	[CompilerGenerated]
	private readonly int CFHMIKABAEG__BackingField;

	[CompilerGenerated]
	private readonly long AHMOOECKHLD__BackingField;

	public uint OMPKIALFHKL
	{
		[CompilerGenerated]
		get
		{
			return KBJKMABMGCE__BackingField;
		}
	}

	public int CMAPDLIOADJ
	{
		[CompilerGenerated]
		get
		{
			return CFHMIKABAEG__BackingField;
		}
	}

	public long PPPBHNNFAHA
	{
		[CompilerGenerated]
		get
		{
			return AHMOOECKHLD__BackingField;
		}
	}

	public IReadOnlyList<NECLILPFLMN> CGEIPFNNNGC => FDIEKLICBPK;

	public bool NGHAKBKGOLE(LCBANOFJPJE KMGKMBGJOCK, out NECLILPFLMN MJCKAFAFJCH)
	{
		if (KMGKMBGJOCK >= LCBANOFJPJE.Slot0 && (int)KMGKMBGJOCK < FDIEKLICBPK.Length && FDIEKLICBPK[(int)KMGKMBGJOCK].MHKODMDMAPH == KMGKMBGJOCK)
		{
			MJCKAFAFJCH = FDIEKLICBPK[(int)KMGKMBGJOCK];
			return true;
		}
		MJCKAFAFJCH = default;
		return false;
	}

	public FGIOKKHPEEG(uint GLMHFKJLMDP, int BGDOLMNJGOA, long DKNCLPFNBIN, NECLILPFLMN[] NFKHNKCGMMP)
	{
		KBJKMABMGCE__BackingField = GLMHFKJLMDP;
		CFHMIKABAEG__BackingField = BGDOLMNJGOA;
		AHMOOECKHLD__BackingField = DKNCLPFNBIN;
		FDIEKLICBPK = ((NFKHNKCGMMP != null) ? ((NECLILPFLMN[])NFKHNKCGMMP.Clone()) : Array.Empty<NECLILPFLMN>());
	}
}
