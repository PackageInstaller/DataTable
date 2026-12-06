using System;
using System.Collections.Generic;

public static class ICLLBBIKDNF
{
	public static AMHIENBGEMD NKHJDIIHDIE(BDMBBEEBBJP LHNLBNABPBD)
	{
		AMHIENBGEMD result = null;
		switch (LHNLBNABPBD.EOOGFICNNAN)
		{
		case CCPAMCMKACC.Car:
			result = new NKNNNBFNBJA();
			break;
		case CCPAMCMKACC.Character:
			result = new FHFCOCFIAOG();
			break;
		case CCPAMCMKACC.Monster:
			result = new GNENBAEPOJH();
			break;
		}
		return result;
	}

	public static Dictionary<int, Type> JIFKEPJCKEG(BDMBBEEBBJP LHNLBNABPBD)
	{
		return LHNLBNABPBD.EOOGFICNNAN switch
		{
			CCPAMCMKACC.Character => new Dictionary<int, Type>
			{
				{
					0,
					typeof(PFCFBJAKENO)
				},
				{
					16,
					typeof(DKDAEMIEIHG)
				},
				{
					32,
					typeof(JIFMKNDFHKH)
				},
				{
					1,
					typeof(HJJJAGCGIBE)
				},
				{
					2,
					typeof(MHLKCJALKKJ)
				},
				{
					4,
					typeof(APNMKLDPCBO)
				},
				{
					8,
					typeof(AKNPFDOPDGC)
				},
				{
					128,
					typeof(IALOGILIPNE)
				},
				{
					256,
					typeof(PIGIBKMFNGH)
				}
			}, 
			CCPAMCMKACC.Car => new Dictionary<int, Type>
			{
				{
					2,
					typeof(PGLNHEJNFLM)
				},
				{
					4,
					typeof(EKGGNNDHPDB)
				},
				{
					1073741823,
					typeof(HCHOAKECMOA)
				},
				{
					536870911,
					typeof(LMNDJNOANGK)
				},
				{
					268435455,
					typeof(CMHLKBAOGDK)
				}
			}, 
			CCPAMCMKACC.Monster => new Dictionary<int, Type>
			{
				{
					4,
					typeof(LENEINKECID)
				},
				{
					5,
					typeof(KPKFLPHAIIE)
				},
				{
					0,
					typeof(LOHELCEEKGO)
				},
				{
					1,
					typeof(CBCMDAMLEGA)
				},
				{
					2,
					typeof(IJIMAJMMDPK)
				},
				{
					3,
					typeof(LFOMNJHHCPM)
				}
			}, 
			_ => null, 
		};
	}
}
