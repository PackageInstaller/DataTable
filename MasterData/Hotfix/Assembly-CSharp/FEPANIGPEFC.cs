using System;
using System.Runtime.CompilerServices;
using GF.DarKov.AVG;

internal sealed class FEPANIGPEFC : ANIPIMKLNGF
{
	[CompilerGenerated]
	private sealed class MBIDHPPODDI
	{
		public Action<DarKovAVGDebugOverlay> ready;

		internal void OPJFKFPCCKD(DNDGCEPJDKL panel)
		{
			ready(panel.JDJDMGCJHON);
		}

		public MBIDHPPODDI()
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
	}

	private DNDGCEPJDKL.LIGPCNNPECB NEEBPPIPBBP;

	private NFGAGDKJJMC KHLHPLBANHB;

	public bool KPBAMJJPMJB => LBKIEKEGODH.JIJMPHDCPLJ() == DFBCCPBCCKC.Prologue;

	public DHGFHPBEKHN.CBDILAGHPPG APCHGALNNDA
	{
		get
		{
			if (DMAIBPDOCDD.FGBACJJCFIB == null)
			{
				return DHGFHPBEKHN.CBDILAGHPPG.PC;
			}
			return DMAIBPDOCDD.FGBACJJCFIB.GLEPBHJEDJM;
		}
	}

	public bool DNGJFJKKMAF
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public void PGGIPMNNIKI(Action<DarKovAVGDebugOverlay> JGOKJJCEKEH, Action<string> LEDAMGMLLHI)
	{
		MBIDHPPODDI CS_0024_003C_003E8__locals2 = new MBIDHPPODDI();
		CS_0024_003C_003E8__locals2.ready = JGOKJJCEKEH;
		DHGFHPBEKHN dHGFHPBEKHN = DMAIBPDOCDD.FGBACJJCFIB;
		if (dHGFHPBEKHN == null)
		{
			LEDAMGMLLHI("DarKovUIManager 未初始化");
			return;
		}
		NEEBPPIPBBP = new DNDGCEPJDKL.LIGPCNNPECB();
		KHLHPLBANHB = dHGFHPBEKHN.CPCNJPAPJLN(NEEBPPIPBBP, (DNDGCEPJDKL panel) =>
		{
			CS_0024_003C_003E8__locals2.ready(panel.JDJDMGCJHON);
		}, LEDAMGMLLHI);
	}

	public FEPANIGPEFC()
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

	public void ENGADFKMDHK()
	{
		NFGAGDKJJMC kHLHPLBANHB = KHLHPLBANHB;
		DNDGCEPJDKL.LIGPCNNPECB nEEBPPIPBBP = NEEBPPIPBBP;
		KHLHPLBANHB = null;
		NEEBPPIPBBP = null;
		if (kHLHPLBANHB != null && !kHLHPLBANHB.ANCLLGMIGPE && !kHLHPLBANHB.KBDLKCCAOKG)
		{
			kHLHPLBANHB.FLKHFKCODLD();
		}
		else if (nEEBPPIPBBP != null)
		{
			DMAIBPDOCDD.FGBACJJCFIB?.JIEKJGNMANP(nEEBPPIPBBP);
		}
	}

	public bool HDCMPNJIAFN(DarKovAVGScenario NMLOGDNDIPP, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		return true;
	}

	public LIDFFAJJMIN EDIGFOHFJPF()
	{
		return new NJNODALOCCK();
	}
}
