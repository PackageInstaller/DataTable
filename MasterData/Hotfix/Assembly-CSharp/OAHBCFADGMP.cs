using System;

public sealed class OAHBCFADGMP : AFEKPIAMADN
{
	private readonly global::LCLLGHKCLLJ<BPJFGBOFHLK> APGIIPLMOCN;

	private HBFKLIACNPM IINKDKPHEDB;

	private Action CPICDFMBJFJ;

	private string ICHGIPJLLOM;

	private string EBDMBPIKPKJ;

	private bool PBNHHKPHGCM;

	public bool PLBOBPNMIIK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private void NFKLDDKLCMG(BPJFGBOFHLK DMLAAAJAFLL)
	{
		CFJOGLCOHPD(DMLAAAJAFLL, (IINKDKPHEDB != null) ? IINKDKPHEDB.PLIDGNKPJCI : 0);
	}

	public void DANNJKEKLGK()
	{
		if (IINKDKPHEDB != null)
		{
			try
			{
				IINKDKPHEDB.FKAMHNGNMOF.MODICEEOPPK(APGIIPLMOCN);
			}
			catch (Exception arg)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} guide kick unsubscribe failed: {1}", "[DarKovGuide]", arg));
			}
			IINKDKPHEDB = null;
		}
		CPICDFMBJFJ = null;
		ICHGIPJLLOM = null;
		EBDMBPIKPKJ = null;
		PBNHHKPHGCM = false;
	}

	private void JCHMAMEEOID()
	{
		HBFKLIACNPM iINKDKPHEDB = IINKDKPHEDB;
		if (iINKDKPHEDB == null)
		{
			return;
		}
		int num = iINKDKPHEDB.KLIKOIAKNPJ;
		for (int i = 0; i < num; i++)
		{
			if (PBNHHKPHGCM)
			{
				break;
			}
			if (IINKDKPHEDB == null)
			{
				break;
			}
			if (iINKDKPHEDB.HKHHCBJIAJF(i, out var DMLAAAJAFLL, out var DPANHHPJKJM))
			{
				CFJOGLCOHPD(DMLAAAJAFLL, DPANHHPJKJM);
			}
		}
	}

	public bool BKKIOOPFPOI(PMIHJNFOGCN LBAGFFMFJLC, BKDLOBDLDMM FJOHFBDLKDH, Action KEGENMJFJPG)
	{
		if (!(FJOHFBDLKDH is LMCMKCECEBO lMCMKCECEBO) || KEGENMJFJPG == null || string.IsNullOrEmpty(lMCMKCECEBO.OMLJOLDNBOE))
		{
			return false;
		}
		HBFKLIACNPM hBFKLIACNPM = HBFKLIACNPM.CPBCCELOMJJ;
		if (hBFKLIACNPM == null)
		{
			return false;
		}
		CPICDFMBJFJ = KEGENMJFJPG;
		ICHGIPJLLOM = lMCMKCECEBO.OMLJOLDNBOE;
		EBDMBPIKPKJ = ((!string.IsNullOrEmpty(lMCMKCECEBO.NEKAELFGKIA)) ? lMCMKCECEBO.NEKAELFGKIA : LBAGFFMFJLC?.NEKAELFGKIA);
		PBNHHKPHGCM = false;
		IINKDKPHEDB = hBFKLIACNPM;
		IINKDKPHEDB.FKAMHNGNMOF.BKLNOBHICGJ(APGIIPLMOCN);
		JCHMAMEEOID();
		return true;
	}

	private void CFJOGLCOHPD(BPJFGBOFHLK DMLAAAJAFLL, int DPANHHPJKJM)
	{
		if (!PBNHHKPHGCM && CPICDFMBJFJ != null && DMLAAAJAFLL.CGIENHDBKFE == LJGMKDNDGDC.GuideKick && string.Equals(DMLAAAJAFLL.OMLJOLDNBOE, ICHGIPJLLOM, StringComparison.Ordinal) && (string.IsNullOrEmpty(EBDMBPIKPKJ) || string.Equals(GPIJIHNFMFL.GOAJFDLNFBE, EBDMBPIKPKJ, StringComparison.Ordinal)))
		{
			PBNHHKPHGCM = true;
			if (IINKDKPHEDB != null)
			{
				IINKDKPHEDB.EMPGMMBGJON(DPANHHPJKJM);
			}
			CPICDFMBJFJ();
		}
	}

	public OAHBCFADGMP()
	{
		APGIIPLMOCN = NFKLDDKLCMG;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
	}
}
