using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;

public static class AJGBDHKNDPM
{
	private enum FOMEHBAPDEK
	{
		Empty,
		SkillRange,
		AffectRange,
		Occupy
	}

	private static PJMCJFAEDFP NFONACBDMKK;

	private const int PJBAEICIFCA = 21;

	private const int HIJIDGELBDH = 10;

	public static int BGLLNPAGHMF(GridLayout[] NHONNGEIFCK, uint DAEOFHFNLCE, HOOKCBGHHLC GEFFOMMJBOP, bool EFDIEAOEGJM = false, GEDOJPFMCMG KHHFBGICKCI = null, uint MHNEDBJJAJC = 0u)
	{
		if (NFONACBDMKK == null)
		{
			OEAKONFIJEA oEAKONFIJEA = new OEAKONFIJEA();
			oEAKONFIJEA.PIAPJOMCPMB(0, 0, 21, 21);
			NFONACBDMKK = new EJDKIBBPBNF(oEAKONFIJEA);
		}
		HOOKCBGHHLC hOOKCBGHHLC = GEFFOMMJBOP;
		int num = FKMFKJHEBJL.CIKNAPGFBME(MHNEDBJJAJC, hOOKCBGHHLC.IHCHOJFOAAJ);
		if (num != 0)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num);
			if (dataById != null)
			{
				hOOKCBGHHLC = dataById;
			}
		}
		MADPBOMAJEK cEFCFCIHNHD;
		if (KHHFBGICKCI == null)
		{
			cEFCFCIHNHD = hOOKCBGHHLC.HALKACEDFEP;
		}
		else
		{
			HKGPJAKNMDP hKGPJAKNMDP = Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.KOOOJJNOIMJ(hOOKCBGHHLC.BJHIGAPDGBP);
			if (hKGPJAKNMDP != null)
			{
				cEFCFCIHNHD = hKGPJAKNMDP.HIMNGKNIIBB();
			}
			else
			{
				cEFCFCIHNHD = hOOKCBGHHLC.HALKACEDFEP;
				if (Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI is JLHMKBPLDGB jLHMKBPLDGB)
				{
					foreach (GIINKEMJOJA item in jLHMKBPLDGB.BONNJGHCNBD)
					{
						if (item is OAPGPFCGHPA oAPGPFCGHPA)
						{
							CLNLAJGKDDA cLNLAJGKDDA = oAPGPFCGHPA.MFNFFOEPFAN(hOOKCBGHHLC.BJHIGAPDGBP);
							if (cLNLAJGKDDA != null)
							{
								cEFCFCIHNHD = cLNLAJGKDDA.HIMNGKNIIBB();
							}
						}
					}
				}
			}
		}
		List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>();
		int num2 = 0;
		num2 = ((!EFDIEAOEGJM || hOOKCBGHHLC.GEGFPOOFMCO == null) ? IJLJBDCCPGN(cEFCFCIHNHD, NFONACBDMKK, 10, 10, list) : IJLJBDCCPGN(hOOKCBGHHLC.IPFFOPENHFI, NFONACBDMKK, 10, 10, list));
		List<NCNLJOAEJGK> list2 = new List<NCNLJOAEJGK>();
		int num3 = 0;
		if (EFDIEAOEGJM)
		{
			num3 = ((hOOKCBGHHLC.GEGFPOOFMCO.CGAOMKMPNCE != 0) ? IJLJBDCCPGN(hOOKCBGHHLC.CNFFIKLENGI, NFONACBDMKK, 10, 10, list2) : IJLJBDCCPGN(hOOKCBGHHLC.EFCKECFGBJO, NFONACBDMKK, 10, 10, list2));
		}
		else
		{
			num3 = IJLJBDCCPGN(hOOKCBGHHLC.EFCKECFGBJO, NFONACBDMKK, 10, 10, list2);
		}
		if (hOOKCBGHHLC.LNLMNCEIODF != null && hOOKCBGHHLC.GEGFPOOFMCO.CGAOMKMPNCE == 0)
		{
			foreach (KeyValuePair<uint, HOOKCBGHHLC.NEJIHNOMHJB> item2 in hOOKCBGHHLC.LNLMNCEIODF)
			{
				HOOKCBGHHLC hOOKCBGHHLC2 = LKPKEOCIFAI.FHDAGNCLMFK(item2.Value.GPAOPDMHHFH);
				if (hOOKCBGHHLC2 != null && hOOKCBGHHLC2.CGAOMKMPNCE)
				{
					if (hOOKCBGHHLC2.GEGFPOOFMCO.CGAOMKMPNCE == 0)
					{
						IJLJBDCCPGN(hOOKCBGHHLC2.EFCKECFGBJO, NFONACBDMKK, 10, 10, list2);
					}
					else
					{
						IJLJBDCCPGN(hOOKCBGHHLC2.CNFFIKLENGI, NFONACBDMKK, 10, 10, list2);
					}
				}
			}
		}
		int num4 = num2 + num3;
		int num5;
		Vector2Int vector2Int;
		int num6;
		if (num4 <= 400)
		{
			num5 = 0;
			vector2Int = new Vector2Int(4, 4);
			num6 = 9;
		}
		else if (num4 <= 800)
		{
			num5 = 1;
			vector2Int = new Vector2Int(8, 8);
			num6 = 17;
		}
		else
		{
			num5 = 2;
			vector2Int = new Vector2Int(10, 10);
			num6 = 21;
		}
		for (int i = 0; i < 3; i++)
		{
			NHONNGEIFCK[i].gameObject.SetActive(num5 == i);
		}
		FOMEHBAPDEK[][] array = new FOMEHBAPDEK[num6][];
		for (int j = 0; j < num6; j++)
		{
			array[j] = new FOMEHBAPDEK[num6];
		}
		for (int k = 0; k < num6; k++)
		{
			for (int l = 0; l < num6; l++)
			{
				array[k][l] = FOMEHBAPDEK.Empty;
			}
		}
		int num7 = 0;
		foreach (NCNLJOAEJGK item3 in list)
		{
			int num8 = item3.HMAFMFPMMAA - 10;
			int num9 = item3.PDJKLHDPGMC - 10;
			int num10 = num8 + vector2Int.x;
			int num11 = num9 + vector2Int.y;
			if (num10 >= 0 && num10 < num6 && num11 >= 0 && num11 < num6)
			{
				if (num8 == 0 && num9 > num7)
				{
					num7 = num9;
				}
				array[num10][num11] = FOMEHBAPDEK.SkillRange;
			}
		}
		int num12 = Math.Abs((num6 - 1) / 2 - CGEMHMDNGBH.BBENFCPEDII((float)num3 * 0.01f));
		int num13 = ((num12 != 0) ? Math.Min(num12, num7) : num7);
		foreach (NCNLJOAEJGK item4 in list2)
		{
			int num14 = item4.HMAFMFPMMAA - 10 + vector2Int.x;
			int num15 = item4.PDJKLHDPGMC - 10 + vector2Int.y + num13;
			if (num14 >= 0 && num14 < num6 && num15 >= 0 && num15 < num6)
			{
				array[num14][num15] = FOMEHBAPDEK.AffectRange;
			}
		}
		list.Clear();
		NCNLJOAEJGK ePDAFDOFMNA = NFONACBDMKK.KOABAJHAPNJ(10, 10);
		OEOECJDKKGM.LFFMNBABBOP(NFONACBDMKK, ePDAFDOFMNA, DAEOFHFNLCE, list);
		foreach (NCNLJOAEJGK item5 in list)
		{
			int num16 = item5.HMAFMFPMMAA - 10 + vector2Int.x;
			int num17 = item5.PDJKLHDPGMC - 10 + vector2Int.y;
			if (num16 >= 0 && num16 < num6 && num17 >= 0 && num17 < num6)
			{
				array[num16][num17] = FOMEHBAPDEK.Occupy;
			}
		}
		List<Vector3Int> list3 = new List<Vector3Int>(num6 * num6);
		for (int m = 0; m < num6; m++)
		{
			for (int n = 0; n < num6; n++)
			{
				list3.Add(new Vector3Int(m, n, (int)array[m][n]));
			}
		}
		NHONNGEIFCK[num5].datas = list3;
		NHONNGEIFCK[num5].OOBMAFNFHCM();
		return (int)((float)num2 * 0.01f);
	}

	public static int GGHAMHMPCJB(Transform NHONNGEIFCK, uint DAEOFHFNLCE, HOOKCBGHHLC GEFFOMMJBOP, bool EFDIEAOEGJM = false, HCMEGELGGDA KHHFBGICKCI = null, uint MHNEDBJJAJC = 0u)
	{
		if (NHONNGEIFCK.GetComponentInChildren<CombatSkillRangeRenderer>() == null)
		{
			return 0;
		}
		CombatSkillRangeRenderer componentInChildren = NHONNGEIFCK.GetComponentInChildren<CombatSkillRangeRenderer>();
		if (NFONACBDMKK == null)
		{
			OEAKONFIJEA oEAKONFIJEA = new OEAKONFIJEA();
			oEAKONFIJEA.PIAPJOMCPMB(0, 0, 21, 21);
			NFONACBDMKK = new EJDKIBBPBNF(oEAKONFIJEA);
		}
		HOOKCBGHHLC hOOKCBGHHLC = GEFFOMMJBOP;
		int num = FKMFKJHEBJL.CIKNAPGFBME(MHNEDBJJAJC, hOOKCBGHHLC.IHCHOJFOAAJ);
		if (num != 0)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num);
			if (dataById != null)
			{
				hOOKCBGHHLC = dataById;
			}
		}
		MADPBOMAJEK cEFCFCIHNHD;
		if (KHHFBGICKCI == null)
		{
			cEFCFCIHNHD = hOOKCBGHHLC.HALKACEDFEP;
		}
		else
		{
			HKGPJAKNMDP hKGPJAKNMDP = Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.KOOOJJNOIMJ(hOOKCBGHHLC.BJHIGAPDGBP);
			cEFCFCIHNHD = ((hKGPJAKNMDP == null) ? hOOKCBGHHLC.HALKACEDFEP : hKGPJAKNMDP.HIMNGKNIIBB());
		}
		List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>();
		int num2 = 0;
		num2 = ((!EFDIEAOEGJM || hOOKCBGHHLC.GEGFPOOFMCO == null) ? IJLJBDCCPGN(cEFCFCIHNHD, NFONACBDMKK, 10, 10, list) : IJLJBDCCPGN(hOOKCBGHHLC.IPFFOPENHFI, NFONACBDMKK, 10, 10, list));
		List<NCNLJOAEJGK> list2 = new List<NCNLJOAEJGK>();
		int num3 = 0;
		if (EFDIEAOEGJM)
		{
			num3 = ((hOOKCBGHHLC.GEGFPOOFMCO.CGAOMKMPNCE != 0) ? IJLJBDCCPGN(hOOKCBGHHLC.CNFFIKLENGI, NFONACBDMKK, 10, 10, list2) : IJLJBDCCPGN(hOOKCBGHHLC.EFCKECFGBJO, NFONACBDMKK, 10, 10, list2));
		}
		else
		{
			num3 = IJLJBDCCPGN(hOOKCBGHHLC.EFCKECFGBJO, NFONACBDMKK, 10, 10, list2);
		}
		if (hOOKCBGHHLC.LNLMNCEIODF != null && hOOKCBGHHLC.GEGFPOOFMCO.CGAOMKMPNCE == 0)
		{
			foreach (KeyValuePair<uint, HOOKCBGHHLC.NEJIHNOMHJB> item in hOOKCBGHHLC.LNLMNCEIODF)
			{
				HOOKCBGHHLC hOOKCBGHHLC2 = LKPKEOCIFAI.FHDAGNCLMFK(item.Value.GPAOPDMHHFH);
				if (hOOKCBGHHLC2 != null && hOOKCBGHHLC2.CGAOMKMPNCE)
				{
					if (hOOKCBGHHLC2.GEGFPOOFMCO.CGAOMKMPNCE == 0)
					{
						IJLJBDCCPGN(hOOKCBGHHLC2.EFCKECFGBJO, NFONACBDMKK, 10, 10, list2);
					}
					else
					{
						IJLJBDCCPGN(hOOKCBGHHLC2.CNFFIKLENGI, NFONACBDMKK, 10, 10, list2);
					}
				}
			}
		}
		int num4 = num2 + num3;
		Vector2Int vector2Int;
		int num5;
		if (num4 <= 400)
		{
			vector2Int = new Vector2Int(4, 4);
			num5 = 9;
		}
		else if (num4 <= 800)
		{
			vector2Int = new Vector2Int(8, 8);
			num5 = 17;
		}
		else
		{
			vector2Int = new Vector2Int(10, 10);
			num5 = 21;
		}
		FOMEHBAPDEK[][] array = new FOMEHBAPDEK[num5][];
		for (int i = 0; i < num5; i++)
		{
			array[i] = new FOMEHBAPDEK[num5];
		}
		for (int j = 0; j < num5; j++)
		{
			for (int k = 0; k < num5; k++)
			{
				array[j][k] = FOMEHBAPDEK.Empty;
			}
		}
		int num6 = 0;
		foreach (NCNLJOAEJGK item2 in list)
		{
			int num7 = item2.HMAFMFPMMAA - 10;
			int num8 = item2.PDJKLHDPGMC - 10;
			int num9 = num7 + vector2Int.x;
			int num10 = num8 + vector2Int.y;
			if (num9 >= 0 && num9 < num5 && num10 >= 0 && num10 < num5)
			{
				if (num7 == 0 && num8 > num6)
				{
					num6 = num8;
				}
				array[num9][num10] = FOMEHBAPDEK.SkillRange;
			}
		}
		int num11 = Math.Abs((num5 - 1) / 2 - CGEMHMDNGBH.BBENFCPEDII((float)num3 * 0.01f));
		int num12 = ((num11 != 0) ? Math.Min(num11, num6) : num6);
		foreach (NCNLJOAEJGK item3 in list2)
		{
			int num13 = item3.HMAFMFPMMAA - 10 + vector2Int.x;
			int num14 = item3.PDJKLHDPGMC - 10 + vector2Int.y + num12;
			if (num13 >= 0 && num13 < num5 && num14 >= 0 && num14 < num5)
			{
				array[num13][num14] = FOMEHBAPDEK.AffectRange;
			}
		}
		list.Clear();
		NCNLJOAEJGK ePDAFDOFMNA = NFONACBDMKK.KOABAJHAPNJ(10, 10);
		OEOECJDKKGM.LFFMNBABBOP(NFONACBDMKK, ePDAFDOFMNA, DAEOFHFNLCE, list);
		foreach (NCNLJOAEJGK item4 in list)
		{
			int num15 = item4.HMAFMFPMMAA - 10 + vector2Int.x;
			int num16 = item4.PDJKLHDPGMC - 10 + vector2Int.y;
			if (num15 >= 0 && num15 < num5 && num16 >= 0 && num16 < num5)
			{
				array[num15][num16] = FOMEHBAPDEK.Occupy;
			}
		}
		Color[] array2 = new Color[num5 * num5];
		int num17 = 0;
		for (int l = 0; l < num5; l++)
		{
			for (int m = 0; m < num5; m++)
			{
				if (array[m][l] == FOMEHBAPDEK.Empty)
				{
					array2[num17] = new Color(1f, 1f, 1f, 0.03f);
				}
				else if (array[m][l] == FOMEHBAPDEK.Occupy)
				{
					array2[num17] = new Color(1f, 1f, 1f, 1f);
				}
				else if (array[m][l] == FOMEHBAPDEK.AffectRange)
				{
					array2[num17] = new Color(1f, 130f / 255f, 38f / 255f, 1f).linear;
				}
				else if (array[m][l] == FOMEHBAPDEK.SkillRange)
				{
					array2[num17] = new Color(104f / 255f, 120f / 255f, 217f / 255f, 1f).linear;
				}
				num17++;
			}
		}
		componentInChildren.NCOAPLKPHMA((CombatSkillRangeRenderer.ECPBEFAFBFD)num5, array2);
		return (int)((float)num2 * 0.01f);
	}

	public static int IJLJBDCCPGN(MADPBOMAJEK CEFCFCIHNHD, PJMCJFAEDFP MCFCFONAKIL, int LLJHPMJBHMP, int MDBKKEBHHDJ, List<NCNLJOAEJGK> PLDNADKNAIA)
	{
		(int, int, int, int) bLBAOLKJKLI = CEFCFCIHNHD.BLBAOLKJKLI;
		NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)LLJHPMJBHMP, (ushort)MDBKKEBHHDJ);
		int num = 0;
		switch ((DNKCFFFFHPM)CEFCFCIHNHD.HOGLEHGEDLB)
		{
		case DNKCFFFFHPM.eTarget:
			num = 0;
			PLDNADKNAIA.Add(nCNLJOAEJGK);
			break;
		case DNKCFFFFHPM.eSquare:
			num = bLBAOLKJKLI.Item1 / 2;
			OEOECJDKKGM.NINKFIMEOKB(MCFCFONAKIL, nCNLJOAEJGK, PLDNADKNAIA, bLBAOLKJKLI.Item1, bLBAOLKJKLI.Item2);
			break;
		case DNKCFFFFHPM.eCircle:
			if (bLBAOLKJKLI.Item1 > 1000)
			{
				bLBAOLKJKLI.Item1 = 1000;
			}
			(num, _, _, _) = bLBAOLKJKLI;
			OEOECJDKKGM.HAFGBIKODGH(MCFCFONAKIL, nCNLJOAEJGK, PLDNADKNAIA, bLBAOLKJKLI.Item1, bLBAOLKJKLI.Item2);
			break;
		case DNKCFFFFHPM.eSector:
			(num, _, _, _) = bLBAOLKJKLI;
			OEOECJDKKGM.MIKCMHLJIHH(MCFCFONAKIL, PLDNADKNAIA, nCNLJOAEJGK, fix64.MEKONCAOKFG(0), bLBAOLKJKLI.Item3, bLBAOLKJKLI.Item1, bLBAOLKJKLI.Item2);
			break;
		case DNKCFFFFHPM.eLine:
			(num, _, _, _) = bLBAOLKJKLI;
			OEOECJDKKGM.CGFDKEIEMGD(MCFCFONAKIL, PLDNADKNAIA, nCNLJOAEJGK, fix64.MEKONCAOKFG(0), bLBAOLKJKLI.Item1, bLBAOLKJKLI.Item2, bLBAOLKJKLI.Item3);
			break;
		case DNKCFFFFHPM.eRect:
			(num, _, _, _) = bLBAOLKJKLI;
			OEOECJDKKGM.BHMPMIDHBBG(MCFCFONAKIL, PLDNADKNAIA, nCNLJOAEJGK, fix64.MEKONCAOKFG(0), bLBAOLKJKLI.Item1, bLBAOLKJKLI.Item2, bLBAOLKJKLI.Item3);
			break;
		case DNKCFFFFHPM.eCustom:
		{
			OEOECJDKKGM.CHKMPGKHOHN(MCFCFONAKIL, PLDNADKNAIA, nCNLJOAEJGK, GLOHNDDICHG.KPNECDBEKNP(0f), bLBAOLKJKLI.Item1);
			if (PLDNADKNAIA.Count <= 0)
			{
				break;
			}
			for (int i = 1; i < PLDNADKNAIA.Count; i++)
			{
				int num2 = Mathf.Abs(PLDNADKNAIA.get_Item(i).HMAFMFPMMAA - 10);
				int num3 = Mathf.Abs(PLDNADKNAIA.get_Item(i).PDJKLHDPGMC - 10);
				if (num < num2)
				{
					num = num2;
				}
				if (num < num3)
				{
					num = num3;
				}
			}
			num *= 100;
			break;
		}
		case DNKCFFFFHPM.eFullMap:
			num = 1000;
			OEOECJDKKGM.NINKFIMEOKB(MCFCFONAKIL, nCNLJOAEJGK, PLDNADKNAIA, 2100);
			break;
		}
		return num;
	}
}
