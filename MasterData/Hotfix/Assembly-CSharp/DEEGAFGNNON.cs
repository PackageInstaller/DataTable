using System.Collections.Generic;

internal sealed class DEEGAFGNNON : HMDCIHOCKPM
{
	private readonly CEJFFOIOEOF BKHNNKBGJEF;

	private readonly HMDCIHOCKPM GHDEBIHDGEA;

	private readonly string NNOFDHGAFAH;

	private bool HEPKENPJNLC;

	private bool OCPCPAPOHFG(DDAGPFOHOGC NGONMIMEICC)
	{
		return KHHOGPKOENF(NGONMIMEICC, LGAKHOFBHKD: false)?.Contains(NNOFDHGAFAH) ?? false;
	}

	private static HashSet<string> KHHOGPKOENF(DDAGPFOHOGC NGONMIMEICC, bool LGAKHOFBHKD)
	{
		if (NGONMIMEICC.EJFKOLNJNDA("run_once_in_life_time_locker", out var IMBDBDFDNLH) && IMBDBDFDNLH is HashSet<string> result)
		{
			return result;
		}
		if (!LGAKHOFBHKD)
		{
			return null;
		}
		HashSet<string> hashSet = new HashSet<string>();
		NGONMIMEICC.FEFCMDCNIAL("run_once_in_life_time_locker", hashSet);
		return hashSet;
	}

	private void GMAAODLDPNI(DDAGPFOHOGC NGONMIMEICC)
	{
		KHHOGPKOENF(NGONMIMEICC, LGAKHOFBHKD: true).Add(NNOFDHGAFAH);
	}

	public void CMDIPCEEPHO()
	{
		if (HEPKENPJNLC)
		{
			HEPKENPJNLC = false;
			if (PCLKIPPKHDH.JEKKLONAJKK)
			{
				PCLKIPPKHDH.CMHFCBLMKEL(BKHNNKBGJEF, NNOFDHGAFAH, "run_once_in_life_time_decorator", "abort child");
			}
			GHDEBIHDGEA.CMDIPCEEPHO();
		}
	}

	public DEEGAFGNNON(CEJFFOIOEOF JIFPFDFIPMD, HMDCIHOCKPM IIFNEBFEMAN, string LCOENBNFJBE = null)
	{
		BKHNNKBGJEF = JIFPFDFIPMD;
		GHDEBIHDGEA = IIFNEBFEMAN;
		NNOFDHGAFAH = LCOENBNFJBE;
	}

	public KJDPLLNIBGE AEPFHCIDOCF(ENDHLKKDEPG JDNMKPCKAOB)
	{
		DDAGPFOHOGC dDAGPFOHOGC = JDNMKPCKAOB?.KMINPCPMAPL;
		if (dDAGPFOHOGC == null)
		{
			if (PCLKIPPKHDH.JEKKLONAJKK)
			{
				PCLKIPPKHDH.CMHFCBLMKEL(BKHNNKBGJEF, NNOFDHGAFAH, "run_once_in_life_time_decorator", "no_default_blackboard result=FAIL");
			}
			return KJDPLLNIBGE.FAIL;
		}
		if (!HEPKENPJNLC && OCPCPAPOHFG(dDAGPFOHOGC))
		{
			if (PCLKIPPKHDH.JEKKLONAJKK)
			{
				PCLKIPPKHDH.CMHFCBLMKEL(BKHNNKBGJEF, NNOFDHGAFAH, "run_once_in_life_time_decorator", "locked result=FAIL");
			}
			return KJDPLLNIBGE.FAIL;
		}
		KJDPLLNIBGE kJDPLLNIBGE = GHDEBIHDGEA.AEPFHCIDOCF(JDNMKPCKAOB);
		if (kJDPLLNIBGE == KJDPLLNIBGE.RUNNING)
		{
			HEPKENPJNLC = true;
			if (PCLKIPPKHDH.JEKKLONAJKK)
			{
				PCLKIPPKHDH.CMHFCBLMKEL(BKHNNKBGJEF, NNOFDHGAFAH, "run_once_in_life_time_decorator", "childResult=RUNNING result=RUNNING");
			}
			return KJDPLLNIBGE.RUNNING;
		}
		HEPKENPJNLC = false;
		GMAAODLDPNI(dDAGPFOHOGC);
		if (PCLKIPPKHDH.JEKKLONAJKK)
		{
			PCLKIPPKHDH.CMHFCBLMKEL(BKHNNKBGJEF, NNOFDHGAFAH, "run_once_in_life_time_decorator", $"childResult={kJDPLLNIBGE} result={kJDPLLNIBGE} locked");
		}
		return kJDPLLNIBGE;
	}
}
