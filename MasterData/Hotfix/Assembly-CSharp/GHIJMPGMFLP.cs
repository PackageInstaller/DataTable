using UnityEngine;

internal sealed class GHIJMPGMFLP
{
	private bool JHGNKBINEJP;

	public bool IGIHEBFIBJL => JHGNKBINEJP;

	private static BCJCHKGBMGH GGBBABILPHI()
	{
		return DMAIBPDOCDD.AHNKOAKJDGL?.CCGGEBOOMEB;
	}

	public void DKFGGMGIDHM(Vector3 PLBJLNMMDCI)
	{
		BCJCHKGBMGH bCJCHKGBMGH = GGBBABILPHI();
		if (bCJCHKGBMGH == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[Cutscene] stream focus push ignored, streaming loader is null");
			return;
		}
		bCJCHKGBMGH.FKDOOALMKCI(PLBJLNMMDCI);
		JHGNKBINEJP = true;
	}

	public void OEAKDHDOBMI()
	{
		if (JHGNKBINEJP)
		{
			JHGNKBINEJP = false;
			GGBBABILPHI()?.FKDOOALMKCI(null);
		}
	}

	public GHIJMPGMFLP()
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
