using System;
using UnityEngine;

public sealed class LODLGLENHPL : AFEKPIAMADN
{
	private readonly OCFIBOPBMCG PMCINMLJINB = new OCFIBOPBMCG();

	private Action CPICDFMBJFJ;

	private bool KIKEIBJLAGF;

	private bool PBNHHKPHGCM;

	public bool PLBOBPNMIIK => true;

	public bool BKKIOOPFPOI(PMIHJNFOGCN LBAGFFMFJLC, BKDLOBDLDMM FJOHFBDLKDH, Action KEGENMJFJPG)
	{
		if (!(FJOHFBDLKDH is JMNOHAABADC jMNOHAABADC) || KEGENMJFJPG == null)
		{
			return false;
		}
		if (jMNOHAABADC.HPJHGCMDJAB == DHOGPBPMDNP.HudElement)
		{
			PMCINMLJINB.KIOJCEMKLMO(jMNOHAABADC.ICHMKKEHLEI);
		}
		else
		{
			PMCINMLJINB.IOHODPBFPGF(jMNOHAABADC.GMAFDLPAJJE);
		}
		if (!PMCINMLJINB.FHIOGJLKMNK)
		{
			PMCINMLJINB.GGMBBFPLMHH();
			return false;
		}
		CPICDFMBJFJ = KEGENMJFJPG;
		KIKEIBJLAGF = false;
		PBNHHKPHGCM = false;
		return true;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (PBNHHKPHGCM || CPICDFMBJFJ == null)
		{
			return;
		}
		RectTransform rectTransform = PMCINMLJINB.JLMICOGNMBA(MDIJHOFAPFM);
		bool flag = rectTransform != null && rectTransform.gameObject.activeInHierarchy;
		if (!KIKEIBJLAGF)
		{
			KIKEIBJLAGF = flag;
			if (flag)
			{
				PMCINMLJINB.ALEHMCKKKPN = true;
			}
		}
		else if (!flag)
		{
			PBNHHKPHGCM = true;
			CPICDFMBJFJ();
		}
	}

	public string LOBBEKICANH()
	{
		return PMCINMLJINB.LOBBEKICANH();
	}

	public void DANNJKEKLGK()
	{
		PMCINMLJINB.GGMBBFPLMHH();
		CPICDFMBJFJ = null;
		KIKEIBJLAGF = false;
		PBNHHKPHGCM = false;
	}
}
