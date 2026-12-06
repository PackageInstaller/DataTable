using System;

public sealed class LJCIFJKJFDH : AFEKPIAMADN
{
	private NOIBENINIII FLADFKCDHCF;

	private Action CPICDFMBJFJ;

	private MECPMNFJJNA GDLEOKDBOJD;

	private float EKEOBJJLFAP;

	private bool GMIMFANJOFF;

	private bool PBNHHKPHGCM;

	public bool PLBOBPNMIIK => true;

	public bool BKKIOOPFPOI(PMIHJNFOGCN LBAGFFMFJLC, BKDLOBDLDMM FJOHFBDLKDH, Action KEGENMJFJPG)
	{
		DNLBNPLNKME dNLBNPLNKME = FJOHFBDLKDH as DNLBNPLNKME;
		if (LBAGFFMFJLC == null || dNLBNPLNKME == null || KEGENMJFJPG == null)
		{
			return false;
		}
		CPICDFMBJFJ = KEGENMJFJPG;
		GDLEOKDBOJD = dNLBNPLNKME.BFNMHCFDELN;
		PBNHHKPHGCM = false;
		NOIBENINIII nOIBENINIII = LBAGFFMFJLC.AGJAOKPOMFG;
		NOIBENINIII nOIBENINIII2 = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		FLADFKCDHCF = ((nOIBENINIII != null && nOIBENINIII != nOIBENINIII2) ? nOIBENINIII : null);
		EKEOBJJLFAP = 0f;
		GMIMFANJOFF = false;
		NNANHFAGKBI(0f);
		return true;
	}

	public LJCIFJKJFDH()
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

	public void DANNJKEKLGK()
	{
		FLADFKCDHCF = null;
		CPICDFMBJFJ = null;
		EKEOBJJLFAP = 0f;
		GMIMFANJOFF = false;
		PBNHHKPHGCM = false;
	}

	private void NNANHFAGKBI(float MDIJHOFAPFM)
	{
		if (PBNHHKPHGCM || CPICDFMBJFJ == null)
		{
			return;
		}
		NOIBENINIII nOIBENINIII = FLADFKCDHCF;
		if (nOIBENINIII == null)
		{
			nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		}
		AGHPFPLIHLN aGHPFPLIHLN = ((nOIBENINIII != null && !nOIBENINIII.PCEENLDJAOB) ? nOIBENINIII.EFNIKCHMADF : null);
		if (aGHPFPLIHLN == null)
		{
			EKEOBJJLFAP += MDIJHOFAPFM;
			if (!GMIMFANJOFF && EKEOBJJLFAP >= 5f)
			{
				GMIMFANJOFF = true;
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} entity state target unresolved waited={1:F1}s", "[DarKovGuide]", EKEOBJJLFAP) + "(观测实体一直取不到,该条件不会满足)");
			}
		}
		else
		{
			EKEOBJJLFAP = 0f;
			if (aGHPFPLIHLN.DAOHDLJJHAB == GDLEOKDBOJD)
			{
				PBNHHKPHGCM = true;
				CPICDFMBJFJ();
			}
		}
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		NNANHFAGKBI(MDIJHOFAPFM);
	}
}
