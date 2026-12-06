using System;

public sealed class JBGJDGOLBON : GLADPLIGBDG
{
	private readonly AHOBCJEFNJF GONPDAFIAIB;

	public override CNEANJAGBHH PGLFKGMIOIB
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private void ACHPIPCFJII(CCHFMCOLAPB FEEFMPNHIOM)
	{
		if (FEEFMPNHIOM is MLDPBOHJMLB mLDPBOHJMLB && (GONPDAFIAIB == AHOBCJEFNJF.Any || mLDPBOHJMLB.BDOOJGEFBCC == (FNAHDLGOLEJ)GONPDAFIAIB))
		{
			GCCONEJODBG();
		}
	}

	protected override void NNHHLNDPHAK()
	{
		if (DNCPDCJEAIG != null && DNCPDCJEAIG.EDOGJFBNOGG != null)
		{
			DNCPDCJEAIG.EDOGJFBNOGG.MODICEEOPPK(GDNJENJKMKP.Damage, ACHPIPCFJII);
		}
	}

	protected override void FLDFEHBAFLL()
	{
		if (DNCPDCJEAIG.EDOGJFBNOGG != null)
		{
			DNCPDCJEAIG.EDOGJFBNOGG.BKLNOBHICGJ(GDNJENJKMKP.Damage, ACHPIPCFJII);
		}
	}

	public JBGJDGOLBON(AHOBCJEFNJF DGPICDJFGHJ, Action JJKNCOLEFOO)
		: base(JJKNCOLEFOO)
	{
		GONPDAFIAIB = DGPICDJFGHJ;
	}
}
