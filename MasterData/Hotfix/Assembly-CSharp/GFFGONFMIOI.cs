using System.Collections.Generic;

public class GFFGONFMIOI : IHAJHKNEJLN.GCEEOBPEALE
{
	private readonly NJEKICIHNIN EJJLMFJCAEL;

	protected override bool MLGPBBBLFPD()
	{
		AKCLPOGBPOE aKCLPOGBPOE = DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE?.CPKBPLNJJAK;
		if (aKCLPOGBPOE != null && aKCLPOGBPOE.NNLNCDFHMCM != null)
		{
			return aKCLPOGBPOE.NNLNCDFHMCM.Count > 0;
		}
		return false;
	}

	public GFFGONFMIOI(NJEKICIHNIN FPAAAHJENMG)
	{
		EJJLMFJCAEL = FPAAAHJENMG;
	}

	protected override bool ICAOIJDCJDO()
	{
		if (EJJLMFJCAEL == null)
		{
			return true;
		}
		return EJJLMFJCAEL.LOFFICAKCHE();
	}

	protected override bool HPEMFOAJBLD()
	{
		AKCLPOGBPOE aKCLPOGBPOE = DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE?.CPKBPLNJJAK;
		if (EJJLMFJCAEL == null || aKCLPOGBPOE == null)
		{
			return false;
		}
		List<string> list = new List<string>(aKCLPOGBPOE.NNLNCDFHMCM.Count);
		foreach (GLHJJIHKCFG item in aKCLPOGBPOE.NNLNCDFHMCM)
		{
			if (item == null)
			{
				continue;
			}
			uint num = AOGPPEHKHIF.GLBGLPMLFDM(item.LMDNLBCMGBO, item.BJHIGAPDGBP);
			if (num == 0)
			{
				continue;
			}
			BJDKAJNLCPA bJDKAJNLCPA = new BJDKAJNLCPA(num);
			if (bJDKAJNLCPA.JCKANLNOLGO != null)
			{
				string text = bJDKAJNLCPA.CLGLCIFGEKK(0u);
				if (!string.IsNullOrEmpty(text) && !list.Contains(text))
				{
					list.Add(text);
				}
			}
		}
		EJJLMFJCAEL.BBMNBIOMJCE(list);
		return true;
	}
}
