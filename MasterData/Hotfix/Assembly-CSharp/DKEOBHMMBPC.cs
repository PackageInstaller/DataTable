using System;

public sealed class DKEOBHMMBPC : GLADPLIGBDG
{
	private readonly float GGLDJLMFHMN;

	private float IMECAIFDMPH;

	public override CNEANJAGBHH PGLFKGMIOIB => CNEANJAGBHH.DelayOnce;

	public override bool IOGKIIDMBLJ => true;

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		IMECAIFDMPH += PHLIBECGKMO * 1000f;
		if (IMECAIFDMPH >= GGLDJLMFHMN)
		{
			GCCONEJODBG();
			MKNOGFAJHIE.MODICEEOPPK(CINCEPAENNM);
		}
	}

	public DKEOBHMMBPC(float JMFBHFILGKD, Action JJKNCOLEFOO)
		: base(JJKNCOLEFOO)
	{
		GGLDJLMFHMN = JMFBHFILGKD;
	}
}
