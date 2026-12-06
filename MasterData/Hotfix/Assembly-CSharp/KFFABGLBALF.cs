using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public static class KFFABGLBALF
{
	public static readonly Dictionary<string, string> IDAPKNBLDND = new Dictionary<string, string>
	{
		{ "0", "UIRes/Atlas/Handbook/Img_Handbook_Num_0" },
		{ "1", "UIRes/Atlas/Handbook/Img_Handbook_Num_1" },
		{ "2", "UIRes/Atlas/Handbook/Img_Handbook_Num_2" },
		{ "3", "UIRes/Atlas/Handbook/Img_Handbook_Num_3" },
		{ "4", "UIRes/Atlas/Handbook/Img_Handbook_Num_4" },
		{ "5", "UIRes/Atlas/Handbook/Img_Handbook_Num_5" },
		{ "6", "UIRes/Atlas/Handbook/Img_Handbook_Num_6" },
		{ "7", "UIRes/Atlas/Handbook/Img_Handbook_Num_7" },
		{ "8", "UIRes/Atlas/Handbook/Img_Handbook_Num_8" },
		{ "9", "UIRes/Atlas/Handbook/Img_Handbook_Num_9" }
	};

	public static uint KDLHEGJGMFH()
	{
		LKPKEOCIFAI.AJHIBKPAOCD.ForcePreLoadAll();
		uint num = 0u;
		foreach (PBOAHFAGLBP item in LKPKEOCIFAI.AJHIBKPAOCD.GetList())
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.OutfitCollectionLevel) && item.IHCHOJFOAAJ > num)
			{
				num = item.IHCHOJFOAAJ;
			}
		}
		return num;
	}

	public static bool LMIAFCKKOEA(uint JACONMNICNN)
	{
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(JACONMNICNN, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.AIEEGPKOEJE.Count; i++)
		{
			uint num = dataById.AIEEGPKOEJE[i];
			BEKIHEFNAOA dataById2 = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(num);
			if (dataById2 == null)
			{
				continue;
			}
			for (int j = 0; j < dataById2.IHGOFJFEELA.Count; j++)
			{
				if (LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(dataById2.IHGOFJFEELA[j]).BGCNNINBNOJ == 0 && Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE(14u, dataById2.IHGOFJFEELA[j]))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static uint LDMBONBEJPP(uint GEOPDJIPAMM, int PMGFOCHIHDI)
	{
		EGDCCLNEGDL dataById = LKPKEOCIFAI.DJFIHGGGOCE.GetDataById(GEOPDJIPAMM);
		for (int num = dataById.BJHIGAPDGBP.Count - 1; num >= 0; num--)
		{
			MOLPFKKMDLB dataById2 = LKPKEOCIFAI.LGFHEPPGJLM.GetDataById(dataById.BJHIGAPDGBP[num]);
			if (PMGFOCHIHDI >= (int)dataById2.INBEPFFJIJG)
			{
				return dataById2.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public static int NJPDKHHBNOI(uint IHCHOJFOAAJ)
	{
		AEGAPKJHEHC dataById = LKPKEOCIFAI.JNFGLGOINLH.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < dataById.GFJBMGCOCDC.Count; i++)
		{
			LGKMAACCKOO lGKMAACCKOO = (LGKMAACCKOO)dataById.GFJBMGCOCDC[i];
			if (lGKMAACCKOO != LGKMAACCKOO.ClothesPart)
			{
				num += Singleton<NHMFHBPOCJF>.Instance.KPNLHGGNNMB(lGKMAACCKOO);
			}
		}
		return num;
	}

	public static uint BDGMDIKFNGD(uint JACONMNICNN)
	{
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(JACONMNICNN);
		if (dataById == null)
		{
			return 0u;
		}
		uint num = 0u;
		for (int i = 0; i < dataById.AIEEGPKOEJE.Count; i++)
		{
			uint num2 = dataById.AIEEGPKOEJE[i];
			BEKIHEFNAOA dataById2 = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(num2);
			if (dataById2 == null)
			{
				continue;
			}
			for (int j = 0; j < dataById2.IHGOFJFEELA.Count; j++)
			{
				HPFJCIFGOAF dataById3 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(dataById2.IHGOFJFEELA[j]);
				if (dataById3.BGCNNINBNOJ == 0 && Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG(14u, dataById2.IHGOFJFEELA[j]))
				{
					OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById3.CICBJAGANKJ);
					num += dataById4.GOLBJICPKEE;
				}
			}
		}
		return num;
	}

	public static Sprite CBFMCMMLIFF(string EFAOABPGIJN)
	{
		if (IDAPKNBLDND.TryGetValue(EFAOABPGIJN, out var value))
		{
			return APCFNMEIDEM.OOIALDOLBOF(value);
		}
		return null;
	}

	public static void DECLHNENBEP(uint JACONMNICNN)
	{
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(JACONMNICNN);
		if (dataById == null)
		{
			return;
		}
		Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM(13u, JACONMNICNN);
		for (int i = 0; i < dataById.AIEEGPKOEJE.Count; i++)
		{
			uint num = dataById.AIEEGPKOEJE[i];
			BEKIHEFNAOA dataById2 = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(num);
			if (dataById2 == null)
			{
				continue;
			}
			for (int j = 0; j < dataById2.IHGOFJFEELA.Count; j++)
			{
				if (LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(dataById2.IHGOFJFEELA[j]).BGCNNINBNOJ == 0 && Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE(14u, dataById2.IHGOFJFEELA[j]))
				{
					Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM(14u, dataById2.IHGOFJFEELA[j]);
				}
			}
		}
	}

	public static List<MPCAEBJJGFD> FGOCLCFPAKO(JHCFGJPMEPJ PJONEJDMKMF)
	{
		List<MPCAEBJJGFD> list = new List<MPCAEBJJGFD>();
		for (int i = 0; i < PJONEJDMKMF.OMLJOLDNBOE.Count; i++)
		{
			MPCAEBJJGFD item = new MPCAEBJJGFD
			{
				IMJMMNPMIEH = (int)PJONEJDMKMF.OMLJOLDNBOE[i],
				INBEPFFJIJG = (int)PJONEJDMKMF.DNKINNAGKKE[i]
			};
			list.Add(item);
		}
		return list;
	}

	public static Sprite KCFNBLCBGAG(uint GEOPDJIPAMM, int PMGFOCHIHDI)
	{
		EGDCCLNEGDL dataById = LKPKEOCIFAI.DJFIHGGGOCE.GetDataById(GEOPDJIPAMM);
		for (int num = dataById.BJHIGAPDGBP.Count - 1; num >= 0; num--)
		{
			MOLPFKKMDLB dataById2 = LKPKEOCIFAI.LGFHEPPGJLM.GetDataById(dataById.BJHIGAPDGBP[num]);
			if (PMGFOCHIHDI >= (int)dataById2.INBEPFFJIJG)
			{
				return APCFNMEIDEM.OOIALDOLBOF(dataById2.OHJFIOCNMOI);
			}
		}
		return null;
	}

	public static uint PKEDMIHHDJI(uint GOLBJICPKEE)
	{
		LKPKEOCIFAI.AJHIBKPAOCD.ForcePreLoadAll();
		PBOAHFAGLBP pBOAHFAGLBP = null;
		foreach (PBOAHFAGLBP item in LKPKEOCIFAI.AJHIBKPAOCD.GetList())
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.OutfitCollectionLevel) && GOLBJICPKEE >= item.GOLBJICPKEE && (pBOAHFAGLBP == null || pBOAHFAGLBP.GOLBJICPKEE < item.GOLBJICPKEE))
			{
				pBOAHFAGLBP = item;
			}
		}
		return pBOAHFAGLBP?.IHCHOJFOAAJ ?? 0;
	}

	public static int HFBJBFKCFMM(uint JACONMNICNN)
	{
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(JACONMNICNN);
		if (dataById == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < dataById.AIEEGPKOEJE.Count; i++)
		{
			uint num2 = dataById.AIEEGPKOEJE[i];
			BEKIHEFNAOA dataById2 = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(num2);
			if (dataById2 == null)
			{
				continue;
			}
			for (int j = 0; j < dataById2.IHGOFJFEELA.Count; j++)
			{
				if (LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(dataById2.IHGOFJFEELA[j]).BGCNNINBNOJ == 0 && Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG(14u, dataById2.IHGOFJFEELA[j]))
				{
					num++;
				}
			}
		}
		return num;
	}

	public static void KCFCBGLABKM(List<PBOAHFAGLBP> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		LKPKEOCIFAI.AJHIBKPAOCD.ForcePreLoadAll();
		foreach (PBOAHFAGLBP item in LKPKEOCIFAI.AJHIBKPAOCD.GetList())
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.OutfitCollectionLevel))
			{
				PLDNADKNAIA.Add(item);
			}
		}
		PLDNADKNAIA.Sort((PBOAHFAGLBP l, PBOAHFAGLBP r) => l.IHCHOJFOAAJ.CompareTo(r.IHCHOJFOAAJ));
	}

	public static uint CLCLJAJELHB(uint JACONMNICNN)
	{
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(JACONMNICNN);
		if (dataById == null)
		{
			return 0u;
		}
		uint num = 0u;
		for (int i = 0; i < dataById.AIEEGPKOEJE.Count; i++)
		{
			uint num2 = dataById.AIEEGPKOEJE[i];
			BEKIHEFNAOA dataById2 = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(num2);
			if (dataById2 == null)
			{
				continue;
			}
			for (int j = 0; j < dataById2.IHGOFJFEELA.Count; j++)
			{
				HPFJCIFGOAF dataById3 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(dataById2.IHGOFJFEELA[j]);
				if (dataById3.BGCNNINBNOJ == 0)
				{
					OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById3.CICBJAGANKJ);
					num += dataById4.GOLBJICPKEE;
				}
			}
		}
		return num;
	}

	public static Sprite AGBJEBGHEOH(uint GEOPDJIPAMM, int PMGFOCHIHDI)
	{
		EGDCCLNEGDL dataById = LKPKEOCIFAI.DJFIHGGGOCE.GetDataById(GEOPDJIPAMM);
		for (int num = dataById.BJHIGAPDGBP.Count - 1; num >= 0; num--)
		{
			MOLPFKKMDLB dataById2 = LKPKEOCIFAI.LGFHEPPGJLM.GetDataById(dataById.BJHIGAPDGBP[num]);
			if (PMGFOCHIHDI >= (int)dataById2.INBEPFFJIJG)
			{
				return APCFNMEIDEM.OOIALDOLBOF(dataById2.HJANMMINPGN);
			}
		}
		return null;
	}

	public static int FJDFJCGBDKM(uint JACONMNICNN)
	{
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(JACONMNICNN);
		if (dataById == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < dataById.AIEEGPKOEJE.Count; i++)
		{
			uint num2 = dataById.AIEEGPKOEJE[i];
			BEKIHEFNAOA dataById2 = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(num2);
			if (dataById2 == null)
			{
				continue;
			}
			for (int j = 0; j < dataById2.IHGOFJFEELA.Count; j++)
			{
				if (LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(dataById2.IHGOFJFEELA[j]).BGCNNINBNOJ == 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	public static void HJPELMOEMJM(List<JPABPGHLFBM> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		LKPKEOCIFAI.MHBLLECOAOF.ForcePreLoadAll();
		foreach (JPABPGHLFBM item in LKPKEOCIFAI.MHBLLECOAOF.GetList())
		{
			JAICMKELOJG dataById = LKPKEOCIFAI.FHLCGHHPDCF.GetDataById(item.IHCHOJFOAAJ);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.BJHIGAPDGBP)
			{
				if (HOMJKCMHFCE.LCKCNCHCODK(item2, HOMJKCMHFCE.AMIMOHLAOML.OutfitCollectionLevel))
				{
					PLDNADKNAIA.Add(item);
					break;
				}
			}
		}
		PLDNADKNAIA.Sort((JPABPGHLFBM l, JPABPGHLFBM r) => l.IHCHOJFOAAJ.CompareTo(r.IHCHOJFOAAJ));
	}
}
