using UnityEngine;

public static class JNOIJGJBJJA
{
	public static Sprite HACOMOFDDMB(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (LHNLBNABPBD.EOOGFICNNAN == CCPAMCMKACC.InteractObj)
		{
			string text = LHNLBNABPBD.EECLMFDFDOC.NMDDKOLKCLD.OGLCAFBABKI;
			if (!string.IsNullOrWhiteSpace(text))
			{
				return APCFNMEIDEM.ICELCMNAENC(text);
			}
			return null;
		}
		if (LHNLBNABPBD.EOOGFICNNAN == CCPAMCMKACC.Monster)
		{
			KIGIFPPMDJM lCJGEJKPIFD = LHNLBNABPBD.BEFNDFPBKPC.LCJGEJKPIFD;
			return APCFNMEIDEM.HNDNEMKGFFC(lCJGEJKPIFD.GECJANICDID, lCJGEJKPIFD.OMBMBNHHFID());
		}
		return null;
	}

	public static int BIGMKLLGLOE()
	{
		return 85;
	}

	public static bool IOBAOMOCGGJ()
	{
		return LKPKEOCIFAI.FNDKCHDODEH.MHPKGGGNMEM == 1;
	}
}
