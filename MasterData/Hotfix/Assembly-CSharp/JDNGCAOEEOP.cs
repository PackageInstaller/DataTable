using System;
using CommonFrameWork;
using GF2.BattleRecorder;

public class JDNGCAOEEOP
{
	private NBCOP IKPLODEMJJN;

	private Action<OCILIOLDNBI> CKBEEFHILDB;

	private FPKJNKJODNN IGJAPBIONMJ;

	private bool EHNEAKAGCMC;

	private bool IJNKEBNBPPC;

	public void LNKGGAMBIDN(FPKJNKJODNN OIIPECNNDBF, NBCOP OBAIPGKGPAH, Action<OCILIOLDNBI> ANIGLGFFDDA, Action<Exception> JCGGIBJGJIC)
	{
		IGJAPBIONMJ = OIIPECNNDBF;
		IKPLODEMJJN = OBAIPGKGPAH;
		CKBEEFHILDB = ANIGLGFFDDA;
		EHNEAKAGCMC = false;
		IJNKEBNBPPC = false;
		IGJAPBIONMJ.OIDGFPIENGH(MMPLDGPFEHG);
		IGJAPBIONMJ.NMMPIBKFIDE(IKPLODEMJJN);
		IGJAPBIONMJ.KJIKBJOPADB(PDJMINHHBFG);
		IGJAPBIONMJ.KJIKBJOPADB(JCGGIBJGJIC);
		HPJFIFOANAH hPJFIFOANAH = new HPJFIFOANAH();
		hPJFIFOANAH.LPGHBBNLIFA(LAILKMMCOMJ);
		IGJAPBIONMJ.EOFFLOAGNEJ(hPJFIFOANAH);
	}

	private void LAILKMMCOMJ(OCILIOLDNBI PBHJJPCGMNL)
	{
		if (!EHNEAKAGCMC)
		{
			Singleton<LCKEFILLOCC>.Instance.LDLOOKIHCMO(new MJGDLDEMMEN(CCIFFMMHHEB, PBHJJPCGMNL));
		}
	}

	public JDNGCAOEEOP()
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

	private void CCIFFMMHHEB(OCILIOLDNBI PBHJJPCGMNL)
	{
		if (!EHNEAKAGCMC)
		{
			CKBEEFHILDB?.Invoke(PBHJJPCGMNL);
		}
		CKBEEFHILDB = null;
		IKPLODEMJJN = null;
	}

	public void DEOLKPJOOIJ()
	{
		EHNEAKAGCMC = true;
		CKBEEFHILDB = null;
		IKPLODEMJJN = null;
	}

	private void MMPLDGPFEHG(IABCJINPGJE HBDENOOILBE)
	{
		HBDENOOILBE.NCHAOPMPIGE().MMPLDGPFEHG(HBDENOOILBE);
	}

	private void PDJMINHHBFG(Exception ACBCOICCOFJ)
	{
		IJNKEBNBPPC = true;
	}
}
