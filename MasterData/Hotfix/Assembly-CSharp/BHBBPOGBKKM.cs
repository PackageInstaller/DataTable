using System;
using UnityEngine;

public sealed class BHBBPOGBKKM : GLADPLIGBDG
{
	private readonly int OINOOHDFGJN;

	private float IMECAIFDMPH;

	public override CNEANJAGBHH PGLFKGMIOIB
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override bool IOGKIIDMBLJ => true;

	public BHBBPOGBKKM(int COJODHHOBAE, Action JJKNCOLEFOO)
		: base(JJKNCOLEFOO)
	{
		OINOOHDFGJN = Mathf.Max(1, COJODHHOBAE);
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		IMECAIFDMPH += PHLIBECGKMO * 1000f;
		while (IMECAIFDMPH >= (float)OINOOHDFGJN)
		{
			IMECAIFDMPH -= OINOOHDFGJN;
			GCCONEJODBG();
		}
	}
}
