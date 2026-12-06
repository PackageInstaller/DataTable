using System;

public sealed class LMGIIPJKAGD : AFEKPIAMADN
{
	private readonly CFJNEFGKILH EGCCICKHHND;

	private AFEKPIAMADN FLFCOJEKDIF;

	private AFEKPIAMADN GONCEHIIAML;

	private Action CPICDFMBJFJ;

	private bool PBNHHKPHGCM;

	public bool PLBOBPNMIIK
	{
		get
		{
			if (FLFCOJEKDIF == null || !FLFCOJEKDIF.PLBOBPNMIIK)
			{
				if (GONCEHIIAML != null)
				{
					return GONCEHIIAML.PLBOBPNMIIK;
				}
				return false;
			}
			return true;
		}
	}

	private bool AFKBIACFONF(PMIHJNFOGCN LBAGFFMFJLC, DEJDBPAIABM CKDEHPPKOEB, ref AFEKPIAMADN LIIAEDJDEMG)
	{
		LIIAEDJDEMG = null;
		if (CKDEHPPKOEB == null || string.IsNullOrEmpty(CKDEHPPKOEB.NLCEOGLCJCH))
		{
			return false;
		}
		if (!EGCCICKHHND.LIJJKGNDBNC(CKDEHPPKOEB.NLCEOGLCJCH, out var FJPEDDJOIPP) || FJPEDDJOIPP == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGuide] anyOf child condition not registered type=" + CKDEHPPKOEB.NLCEOGLCJCH);
			return false;
		}
		bool flag;
		try
		{
			flag = FJPEDDJOIPP.BKKIOOPFPOI(LBAGFFMFJLC, CKDEHPPKOEB.JJJJFNFNCAI, IACJMDNAOHF);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} anyOf child arm failed type={1} err={2}", "[DarKovGuide]", CKDEHPPKOEB.NLCEOGLCJCH, arg));
			flag = false;
		}
		if (!flag || PBNHHKPHGCM)
		{
			LCONAHNKIJN(FJPEDDJOIPP);
			return flag;
		}
		LIIAEDJDEMG = FJPEDDJOIPP;
		return true;
	}

	public LMGIIPJKAGD(CFJNEFGKILH OCNLNDDDMFI)
	{
		EGCCICKHHND = OCNLNDDDMFI;
	}

	public bool BKKIOOPFPOI(PMIHJNFOGCN LBAGFFMFJLC, BKDLOBDLDMM FJOHFBDLKDH, Action KEGENMJFJPG)
	{
		if (!(FJOHFBDLKDH is FGKEMELMIHF fGKEMELMIHF) || KEGENMJFJPG == null || EGCCICKHHND == null)
		{
			return false;
		}
		CPICDFMBJFJ = KEGENMJFJPG;
		PBNHHKPHGCM = false;
		bool flag = AFKBIACFONF(LBAGFFMFJLC, fGKEMELMIHF.AMIMBJODCHH, ref FLFCOJEKDIF);
		if (PBNHHKPHGCM)
		{
			return true;
		}
		bool flag2 = AFKBIACFONF(LBAGFFMFJLC, fGKEMELMIHF.FKHICHLCKIP, ref GONCEHIIAML);
		if (PBNHHKPHGCM)
		{
			return true;
		}
		if (!flag && !flag2)
		{
			DANNJKEKLGK();
			return false;
		}
		return true;
	}

	private static void LCONAHNKIJN(AFEKPIAMADN FJPEDDJOIPP)
	{
		if (FJPEDDJOIPP == null)
		{
			return;
		}
		try
		{
			FJPEDDJOIPP.DANNJKEKLGK();
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} anyOf child disarm failed err={1}", "[DarKovGuide]", arg));
		}
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (!PBNHHKPHGCM)
		{
			if (FLFCOJEKDIF != null && FLFCOJEKDIF.PLBOBPNMIIK)
			{
				FLFCOJEKDIF.OKLKJLAPMGP(MDIJHOFAPFM);
			}
			if (!PBNHHKPHGCM && GONCEHIIAML != null && GONCEHIIAML.PLBOBPNMIIK)
			{
				GONCEHIIAML.OKLKJLAPMGP(MDIJHOFAPFM);
			}
		}
	}

	private void IACJMDNAOHF()
	{
		if (!PBNHHKPHGCM)
		{
			PBNHHKPHGCM = true;
			Action cPICDFMBJFJ = CPICDFMBJFJ;
			LCONAHNKIJN(FLFCOJEKDIF);
			LCONAHNKIJN(GONCEHIIAML);
			FLFCOJEKDIF = null;
			GONCEHIIAML = null;
			cPICDFMBJFJ?.Invoke();
		}
	}

	public void DANNJKEKLGK()
	{
		LCONAHNKIJN(FLFCOJEKDIF);
		LCONAHNKIJN(GONCEHIIAML);
		FLFCOJEKDIF = null;
		GONCEHIIAML = null;
		CPICDFMBJFJ = null;
		PBNHHKPHGCM = false;
	}
}
