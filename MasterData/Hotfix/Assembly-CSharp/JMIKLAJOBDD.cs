using System;

public sealed class JMIKLAJOBDD : AFEKPIAMADN
{
	private EFIHPCHBFAM MENOEEDJDDH;

	private NOIBENINIII FLADFKCDHCF;

	private float EKEOBJJLFAP;

	private bool GMIMFANJOFF;

	private Action CPICDFMBJFJ;

	private string PGODKFCEJJB;

	private float DEIODBMGKGF;

	private bool PBNHHKPHGCM;

	public bool PLBOBPNMIIK => true;

	public JMIKLAJOBDD()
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
		MENOEEDJDDH = null;
		FLADFKCDHCF = null;
		CPICDFMBJFJ = null;
		PGODKFCEJJB = null;
		PBNHHKPHGCM = false;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (PBNHHKPHGCM || CPICDFMBJFJ == null)
		{
			return;
		}
		if (MENOEEDJDDH == null || !MENOEEDJDDH.LJOPGANNILO(PGODKFCEJJB, out var OPADFCOKLIM))
		{
			EKEOBJJLFAP += MDIJHOFAPFM;
			if (!GMIMFANJOFF && EKEOBJJLFAP >= 5f)
			{
				GMIMFANJOFF = true;
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} region anchor unresolved anchor={1} waited={2:F1}s(该步只能等超时收场)", "[DarKovGuide]", PGODKFCEJJB, EKEOBJJLFAP));
			}
			return;
		}
		EKEOBJJLFAP = 0f;
		NOIBENINIII nOIBENINIII = FLADFKCDHCF ?? PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII != null && !((nOIBENINIII.FGFGFDDKLPC - OPADFCOKLIM).sqrMagnitude > DEIODBMGKGF))
		{
			PBNHHKPHGCM = true;
			CPICDFMBJFJ();
		}
	}

	public bool BKKIOOPFPOI(PMIHJNFOGCN LBAGFFMFJLC, BKDLOBDLDMM FJOHFBDLKDH, Action KEGENMJFJPG)
	{
		CAOLPDOEHKF cAOLPDOEHKF = FJOHFBDLKDH as CAOLPDOEHKF;
		if (LBAGFFMFJLC == null || cAOLPDOEHKF == null || KEGENMJFJPG == null)
		{
			return false;
		}
		CPICDFMBJFJ = KEGENMJFJPG;
		PBNHHKPHGCM = false;
		MENOEEDJDDH = LBAGFFMFJLC.KGDEELJPNKK;
		PGODKFCEJJB = cAOLPDOEHKF.MDLNJHNCODL;
		float num = ((cAOLPDOEHKF.EAEOCKOMKAO > 0f) ? cAOLPDOEHKF.EAEOCKOMKAO : 5f);
		DEIODBMGKGF = num * num;
		FLADFKCDHCF = LBAGFFMFJLC.AGJAOKPOMFG;
		EKEOBJJLFAP = 0f;
		GMIMFANJOFF = false;
		return true;
	}
}
