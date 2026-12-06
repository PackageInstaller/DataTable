using System.Collections.Generic;
using UnityEngine;

public class PLJEKNIFFMA : IMMINNODMLP
{
	private readonly MCAGIBFCIKN JHCCJMHHCJM;

	public PLJEKNIFFMA(MCAGIBFCIKN FNPNCINPPCL)
	{
		JHCCJMHHCJM = FNPNCINPPCL;
	}

	protected override bool BKFFPGOKIMB(MPICGLMMMLC EEPGILDJNCD, BOHFIBKEJLH BCLHOEEIHEF, uint OHIEAEDCIGB)
	{
		if (JHCCJMHHCJM == null)
		{
			return false;
		}
		if (!DPBKKMEKLLA(JHCCJMHHCJM.LHHJHCLCGNC, DMAIBPDOCDD.NLLDHFAACJG.AIIEFCPAAPD))
		{
			return false;
		}
		if (EEPGILDJNCD.LPFHOLFIGME >= JHCCJMHHCJM.HIDMHKCBMGC)
		{
			return false;
		}
		if (!BCLHOEEIHEF.FKHOAPGHPNJ(JHCCJMHHCJM.ALIEKLKFKJL))
		{
			return false;
		}
		if (JHCCJMHHCJM.DJBFJOBJEHN == 0)
		{
			return false;
		}
		int num = Mathf.Clamp((int)JHCCJMHHCJM.DJBFJOBJEHN, 0, 100);
		return Random.Range(0, 100) < num;
	}

	protected bool DPBKKMEKLLA(IList<uint> AOCABHDKGOF, int HJONDPDCBNL)
	{
		if (AOCABHDKGOF == null || AOCABHDKGOF.Count != 2)
		{
			return false;
		}
		int num = Mathf.Clamp((int)AOCABHDKGOF.get_Item(0), 0, 23);
		int num2 = Mathf.Clamp((int)AOCABHDKGOF.get_Item(1), 0, 23);
		if (num <= num2)
		{
			if (HJONDPDCBNL >= num)
			{
				return HJONDPDCBNL <= num2;
			}
			return false;
		}
		if (HJONDPDCBNL < num)
		{
			return HJONDPDCBNL <= num2;
		}
		return true;
	}
}
