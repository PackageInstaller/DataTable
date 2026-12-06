using System.Collections.Generic;

public sealed class EIAADAAPFPI : PBADAMAGKGH
{
	private HashSet<NOIBENINIII> IHHLFEFLNHK = new HashSet<NOIBENINIII>();

	private uint HJENNAACFCD;

	private bool EJNBDLEONIB;

	private long ELIIOEACMBF;

	private long MIDOHMNNOPE = -1L;

	public override uint NLCEOGLCJCH
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	protected override void AHNDLOACHEB(FNJFJGIKAEC CKALBFGLGDL, uint JGCALJFDFKO)
	{
		if (CKALBFGLGDL is NJIPOCPCCOH { OHONBAIHFMB: var num } && LKPKEOCIFAI.NDGDFFJEIHB.GetDataById(num) != null)
		{
			ELIIOEACMBF++;
			if ((!EJNBDLEONIB || !ACICDLHOIDK.MGKENBOMABJ(JGCALJFDFKO, HJENNAACFCD)) && (!EJNBDLEONIB || JGCALJFDFKO != HJENNAACFCD || ELIIOEACMBF > MIDOHMNNOPE) && DMAIBPDOCDD.NLLDHFAACJG.MLFOCLIOHPO(num))
			{
				HJENNAACFCD = JGCALJFDFKO;
				EJNBDLEONIB = true;
				MIDOHMNNOPE = ELIIOEACMBF;
			}
		}
	}
}
