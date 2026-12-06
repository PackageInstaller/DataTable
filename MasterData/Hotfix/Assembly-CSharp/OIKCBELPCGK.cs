using LogEngine;

public struct OIKCBELPCGK
{
	public PHIKKEPADGA LLHCLCEKFBD;

	public int AOJBNODNNOG;

	public bool NNDKKKIIBOH;

	public uint PNNMKIICJPD;

	public uint FGBALLEPPIP;

	public int HCDPGOADMOB;

	public int BNDLMJIDELM;

	public static bool JDNEFFHOEDB(int FABHKIENPEK, int LMBGELDDLDF, PHIKKEPADGA FOOAAEOEKLM, ulong PGALJGIMNJI, out OIKCBELPCGK OHOBGIGFMNL)
	{
		if (!KKNAIMMLPOB(PGALJGIMNJI, FOOAAEOEKLM))
		{
			OHOBGIGFMNL = default;
			return false;
		}
		int num = DKJAJHIHMBN.CLCGECCBMCC(FABHKIENPEK, LMBGELDDLDF);
		if (!MFBCPFKBECB(FOOAAEOEKLM, FABHKIENPEK, LMBGELDDLDF, num))
		{
			LoggerHelper.Error($"gridX = {FABHKIENPEK} gridY = {LMBGELDDLDF}  gridEdgeCoverSide = {FOOAAEOEKLM} HeighLevel = {num} 生成失败 原因通路不可达");
			OHOBGIGFMNL = default;
			return false;
		}
		OHOBGIGFMNL = new OIKCBELPCGK
		{
			HCDPGOADMOB = FABHKIENPEK,
			BNDLMJIDELM = LMBGELDDLDF,
			LLHCLCEKFBD = FOOAAEOEKLM,
			AOJBNODNNOG = num
		};
		return true;
	}

	public static bool OPPHOBMLLPI(int FABHKIENPEK, int LMBGELDDLDF, PHIKKEPADGA FOOAAEOEKLM, ulong PGALJGIMNJI, uint FGBALLEPPIP, uint PNNMKIICJPD, out OIKCBELPCGK OHOBGIGFMNL)
	{
		if (!JDNEFFHOEDB(FABHKIENPEK, LMBGELDDLDF, FOOAAEOEKLM, PGALJGIMNJI, out OHOBGIGFMNL))
		{
			return false;
		}
		OHOBGIGFMNL.PNNMKIICJPD = PNNMKIICJPD;
		OHOBGIGFMNL.FGBALLEPPIP = FGBALLEPPIP;
		OHOBGIGFMNL.NNDKKKIIBOH = true;
		return true;
	}

	private static bool MFBCPFKBECB(PHIKKEPADGA FOOAAEOEKLM, int FABHKIENPEK, int LMBGELDDLDF, int LLALKJEIODD)
	{
		int num = 5;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		switch (FOOAAEOEKLM)
		{
		case PHIKKEPADGA.eUp:
			num3 = num2;
			num4 = num;
			num5 = num2 + 4;
			num6 = num2 + 4;
			break;
		case PHIKKEPADGA.eRight:
			num3 = num2 + 4;
			num4 = num2 + 4;
			num5 = num2;
			num6 = num;
			break;
		case PHIKKEPADGA.eDown:
			num3 = num2;
			num4 = num;
			num5 = num2 + 1;
			num6 = num2 + 1;
			break;
		case PHIKKEPADGA.eLeft:
			num3 = num2 + 1;
			num4 = num2 + 1;
			num5 = num2;
			num6 = num;
			break;
		}
		for (int i = num3; i <= num4; i++)
		{
			for (int j = num5; j <= num6; j++)
			{
				int mDLJCPCEJCM = FABHKIENPEK * IPDOOONLBFL.CHKHMIDPCPO + i;
				int jNMGEKPDOCF = LMBGELDDLDF * IPDOOONLBFL.CHKHMIDPCPO + j;
				if (DMAIBPDOCDD.JOFCDBFLMNO.AFECDLHAGJI.FIKJLMFHNGB((uint)mDLJCPCEJCM, (uint)jNMGEKPDOCF, LLALKJEIODD))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool KKNAIMMLPOB(ulong DMLAAAJAFLL, PHIKKEPADGA FOOAAEOEKLM)
	{
		BCHEKAFGDPE bCHEKAFGDPE = BCHEKAFGDPE.Coverable;
		switch (FOOAAEOEKLM)
		{
		case PHIKKEPADGA.eUp:
			bCHEKAFGDPE = BCHEKAFGDPE.CoverableTop;
			break;
		case PHIKKEPADGA.eRight:
			bCHEKAFGDPE = BCHEKAFGDPE.CoverableRight;
			break;
		case PHIKKEPADGA.eDown:
			bCHEKAFGDPE = BCHEKAFGDPE.CoverableBottom;
			break;
		case PHIKKEPADGA.eLeft:
			bCHEKAFGDPE = BCHEKAFGDPE.CoverableLeft;
			break;
		default:
			return false;
		}
		return ((MBKGIGNLPJN)null).LHMLJGCBMMK(DMLAAAJAFLL, bCHEKAFGDPE) != 0;
	}
}
