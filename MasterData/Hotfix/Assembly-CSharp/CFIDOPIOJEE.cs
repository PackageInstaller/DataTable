using System;
using UnityEngine;

public sealed class CFIDOPIOJEE : AFEKPIAMADN
{
	private readonly OCFIBOPBMCG PMCINMLJINB = new OCFIBOPBMCG();

	private Action CPICDFMBJFJ;

	private float EKEOBJJLFAP;

	private bool GMIMFANJOFF;

	private bool MEJPEJNGGAL;

	private bool PBNHHKPHGCM;

	public bool PLBOBPNMIIK => true;

	public void DANNJKEKLGK()
	{
		PMCINMLJINB.GGMBBFPLMHH();
		CPICDFMBJFJ = null;
		EKEOBJJLFAP = 0f;
		GMIMFANJOFF = false;
		MEJPEJNGGAL = false;
		PBNHHKPHGCM = false;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (PBNHHKPHGCM || CPICDFMBJFJ == null)
		{
			return;
		}
		RectTransform rectTransform = PMCINMLJINB.JLMICOGNMBA(MDIJHOFAPFM);
		bool flag = rectTransform != null && rectTransform.gameObject.activeInHierarchy;
		if (MEJPEJNGGAL)
		{
			if (!flag)
			{
				PBNHHKPHGCM = true;
				CPICDFMBJFJ();
			}
		}
		else if (!flag)
		{
			EKEOBJJLFAP += MDIJHOFAPFM;
			if (!GMIMFANJOFF && EKEOBJJLFAP >= 5f)
			{
				GMIMFANJOFF = true;
				ICGIBJMKKJL.HCACLDKOOCC("[DarKovGuide] ui visible target not shown target=" + PMCINMLJINB.LOBBEKICANH() + $" waited={EKEOBJJLFAP:F1}s(界面一直没打开或路径与实际层级不符,该步只能等超时收场)");
			}
		}
		else
		{
			PBNHHKPHGCM = true;
			CPICDFMBJFJ();
		}
	}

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
		EKEOBJJLFAP = 0f;
		GMIMFANJOFF = false;
		MEJPEJNGGAL = jMNOHAABADC.JOMKKGCJHNL;
		PMCINMLJINB.ALEHMCKKKPN = MEJPEJNGGAL;
		PBNHHKPHGCM = false;
		return true;
	}
}
