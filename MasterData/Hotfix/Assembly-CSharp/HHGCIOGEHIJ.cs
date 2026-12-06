using GF2.FixedMath;

public static class HHGCIOGEHIJ
{
	private const uint NALMIFAFCFD = 1u;

	private const uint AGNCMINLNEP = 2u;

	private const uint JIEJPAMFBMA = 3u;

	public static bool MJDIDOOOJMG(NOIBENINIII OLIOHPIGCIM, NOIBENINIII IEELGIJIDAL)
	{
		if (OLIOHPIGCIM == null || IEELGIJIDAL?.MFIOGNJJLCB == null)
		{
			return true;
		}
		int num = IEELGIJIDAL.MFIOGNJJLCB.JOKJKBCBJAG(8027);
		if (num <= 0)
		{
			return true;
		}
		int num2;
		switch (OLIOHPIGCIM.LCJGEJKPIFD?.AKFBPHIKGDJ?.JNOAEOBMELK ?? 0)
		{
		case 1u:
			num2 = 1;
			break;
		case 2u:
			num2 = 2;
			break;
		case 3u:
			num2 = 4;
			break;
		default:
			return true;
		}
		return (num & num2) == 0;
	}

	public static fix64 NFKOBNFAAHA(NOIBENINIII OLIOHPIGCIM, NOIBENINIII IEELGIJIDAL, fix64 LNMBPJHDCHD)
	{
		if (!fix64.FNCJFNAMCBH(LNMBPJHDCHD, fix64.Zero) || MJDIDOOOJMG(OLIOHPIGCIM, IEELGIJIDAL))
		{
			return LNMBPJHDCHD;
		}
		return fix64.Zero;
	}

	public static bool IKMENOBKCGC(NOIBENINIII OLIOHPIGCIM, NOIBENINIII IEELGIJIDAL)
	{
		if (OLIOHPIGCIM == null || IEELGIJIDAL == null)
		{
			return false;
		}
		DNGICGIPFCF dNGICGIPFCF = OLIOHPIGCIM.BLLNJPPEOKF?.EMHAJOBFCCA;
		if (dNGICGIPFCF != null && dNGICGIPFCF.EJFKOLNJNDA("tar_list", out var IMBDBDFDNLH) && IMBDBDFDNLH is IICMEALJOAC iICMEALJOAC && iICMEALJOAC.POILCJBCFOC(IEELGIJIDAL.DECAHODEMEC, out var _))
		{
			return true;
		}
		return MJDIDOOOJMG(OLIOHPIGCIM, IEELGIJIDAL);
	}
}
