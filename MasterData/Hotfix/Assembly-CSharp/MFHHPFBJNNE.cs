using UnityEngine;

public class MFHHPFBJNNE
{
	public Transform MEEDMDMIPFM;

	public Transform LKELOCFPIEO;

	private SpineEffectController LJHIIPODHOC;

	private bool IKDCKHKFJJH;

	private bool DMABLLONEJI;

	public MFHHPFBJNNE(Transform IIHMKDNGOAA, Transform DPIOJAOHCCM)
	{
		MEEDMDMIPFM = IIHMKDNGOAA;
		LKELOCFPIEO = DPIOJAOHCCM;
		MeshRenderer componentInChildren = MEEDMDMIPFM.GetComponentInChildren<MeshRenderer>();
		LJHIIPODHOC = componentInChildren.gameObject.GGIKAPJFCNL<SpineEffectController>();
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		if (IKDCKHKFJJH != AEGBDPPNNHC)
		{
			if (LJHIIPODHOC != null)
			{
				LJHIIPODHOC.BCKNIOOMPJF(AEGBDPPNNHC, BJELBPNBMGF.JPDCCPKBBJJ("FFC000"));
			}
			IKDCKHKFJJH = AEGBDPPNNHC;
		}
	}

	public Transform JPOIOHNNLKN()
	{
		return LKELOCFPIEO;
	}

	public void GCOIBHGFMOC()
	{
		MEEDMDMIPFM = null;
		if (LJHIIPODHOC != null)
		{
			LJHIIPODHOC.BCKNIOOMPJF(NMBFAHLNFFF: false, BJELBPNBMGF.JPDCCPKBBJJ("FFC000"));
		}
		LJHIIPODHOC = null;
		IKDCKHKFJJH = false;
		DMABLLONEJI = false;
	}

	public void GGMBBFPLMHH()
	{
		if (LJHIIPODHOC != null)
		{
			LJHIIPODHOC.BCKNIOOMPJF(NMBFAHLNFFF: false, Color.white);
		}
	}

	public void BODIFNDGEAL(bool JMIBAFKJDJF)
	{
		MEEDMDMIPFM.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void JDNEABLJOJE(bool JEJHGNMCAML)
	{
		if (DMABLLONEJI != JEJHGNMCAML)
		{
			if (LJHIIPODHOC != null)
			{
				LJHIIPODHOC.BCKNIOOMPJF(JEJHGNMCAML, BJELBPNBMGF.JPDCCPKBBJJ("f6ecdc"));
			}
			DMABLLONEJI = JEJHGNMCAML;
			if (!DMABLLONEJI && IKDCKHKFJJH && LJHIIPODHOC != null)
			{
				LJHIIPODHOC.BCKNIOOMPJF(IKDCKHKFJJH, BJELBPNBMGF.JPDCCPKBBJJ("FFC000"));
			}
		}
	}
}
