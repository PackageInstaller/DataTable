using System;
using System.Collections.Generic;
using UnityEngine;

public static class CONOFKDLHII
{
	[Flags]
	public enum ALJKDHKEDGI
	{
		Error = 0,
		Up = 1,
		Right = 2,
		Down = 4,
		Left = 8,
		End = 0x10
	}

	private static double IBIJAPDKBIM;

	private const char DKNJPHKLPHO = ',';

	private static void BGOHICJEKIB(FHOACECHAHK KHOENFHDIMN, int EEOEGAGJIHD)
	{
		double num = KHOENFHDIMN.BNHEPMKMBNK[EEOEGAGJIHD];
		if (num == 0.0 || IBIJAPDKBIM < num)
		{
			KHOENFHDIMN.BNHEPMKMBNK[EEOEGAGJIHD] = IBIJAPDKBIM;
		}
	}

	public static void NBLAHAGMJFA(ABJEDIEEDJO NOMIBDPEHBM, ref Dictionary<uint, HashSet<uint>> GCGLPPKMCCH, ref Dictionary<uint, ALJKDHKEDGI> NBCOLMNCAHJ)
	{
		if (NOMIBDPEHBM == null || NOMIBDPEHBM.GAJFBCCFMKM == null)
		{
			return;
		}
		int count = NOMIBDPEHBM.GAJFBCCFMKM.Count;
		for (int i = 0; i < count; i++)
		{
			ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG fPDCHBKPFFG = NOMIBDPEHBM.GAJFBCCFMKM[i];
			if (fPDCHBKPFFG == null || fPDCHBKPFFG.JHOIKBGPPNG != ABJEDIEEDJO.ADPAILIINPA.OEECCOFCAAN.Add || fPDCHBKPFFG.FBHMAIGJIKH != ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG.NNGOOGGGNBI.Interaction)
			{
				continue;
			}
			MDBIEGNJCMF(fPDCHBKPFFG.DAMCOCEBPJB);
			(bool, Vector2Int, Vector2Int) tuple = NBLAHAGMJFA(fPDCHBKPFFG.DAMCOCEBPJB);
			if (tuple.Item1)
			{
				if (GCGLPPKMCCH == null)
				{
					GCGLPPKMCCH = new Dictionary<uint, HashSet<uint>>();
				}
				if (NBCOLMNCAHJ == null)
				{
					NBCOLMNCAHJ = new Dictionary<uint, ALJKDHKEDGI>();
				}
				Vector2Int item = tuple.Item2;
				Vector2Int item2 = tuple.Item3;
				CCDJAAGJPBB(item, item2, GCGLPPKMCCH);
				CCDJAAGJPBB(item2, item, GCGLPPKMCCH);
				NBNIBBENINJ(item, item2, NBCOLMNCAHJ);
			}
		}
	}

	private static void CCDJAAGJPBB(Vector2Int FEJNILNCPEL, Vector2Int BHPNAHLMIHE, Dictionary<uint, HashSet<uint>> GCGLPPKMCCH)
	{
		uint key = OEOECJDKKGM.OOMJHFMKNCA((ushort)FEJNILNCPEL.x, (ushort)FEJNILNCPEL.y);
		uint item = OEOECJDKKGM.OOMJHFMKNCA((ushort)BHPNAHLMIHE.x, (ushort)BHPNAHLMIHE.y);
		if (!GCGLPPKMCCH.TryGetValue(key, out var value))
		{
			value = new HashSet<uint>();
			GCGLPPKMCCH.Add(key, value);
		}
		value.Add(item);
	}

	public static ALJKDHKEDGI JAGNINFANHG(Vector2Int MKFBKAAKLNP, Vector2Int PDOJHIHOJKC)
	{
		ALJKDHKEDGI result = ALJKDHKEDGI.Error;
		if (MKFBKAAKLNP.x == PDOJHIHOJKC.x)
		{
			if (MKFBKAAKLNP.y + 1 == PDOJHIHOJKC.y)
			{
				result = ALJKDHKEDGI.Up;
			}
			else if (MKFBKAAKLNP.y - 1 == PDOJHIHOJKC.y)
			{
				result = ALJKDHKEDGI.Down;
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC("两点坐标位置有问题, 不可能两个攀爬点不是相邻的点, down:{0}, up:{1}", MKFBKAAKLNP, PDOJHIHOJKC);
			}
		}
		else if (MKFBKAAKLNP.y == PDOJHIHOJKC.y)
		{
			if (MKFBKAAKLNP.x + 1 == PDOJHIHOJKC.x)
			{
				result = ALJKDHKEDGI.Right;
			}
			else if (MKFBKAAKLNP.x - 1 == PDOJHIHOJKC.x)
			{
				result = ALJKDHKEDGI.Left;
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC("两点坐标位置有问题, 不可能两个攀爬点不是相邻的点, down:{0}, up:{1}", MKFBKAAKLNP, PDOJHIHOJKC);
			}
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC("两点坐标位置有问题, 不可能两个攀爬点不是相邻的点, down:{0}, up:{1}", MKFBKAAKLNP, PDOJHIHOJKC);
		}
		return result;
	}

	public static void JEJLECPALBD(FHOACECHAHK KHOENFHDIMN, ALJKDHKEDGI GLINJFIJCKD)
	{
		var (eEOEGAGJIHD, eEOEGAGJIHD2) = LOCBNIHMGKC(GLINJFIJCKD);
		BGOHICJEKIB(KHOENFHDIMN, eEOEGAGJIHD);
		BGOHICJEKIB(KHOENFHDIMN, eEOEGAGJIHD2);
	}

	private static (bool, Vector2Int, Vector2Int) NBLAHAGMJFA(ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB NOIDFEFDALM)
	{
		(bool, Vector2Int, Vector2Int) result = (false, Vector2Int.zero, Vector2Int.zero);
		if (NOIDFEFDALM == null)
		{
			return result;
		}
		uint num = NOIDFEFDALM.CAPFJNDIMAF;
		IJMALJNDOLO dataById = LKPKEOCIFAI.CEHDOFKDMMH.GetDataById(num);
		if (dataById == null)
		{
			return result;
		}
		IFPCCNPLCMG dataById2 = LKPKEOCIFAI.GLIGGOJOOMK.GetDataById(dataById.FABOHEPPGNP);
		if (dataById2 == null)
		{
			return result;
		}
		if (dataById2.PAPJDGEPNMB != 41)
		{
			return result;
		}
		int result2 = 0;
		int result3 = 0;
		int result4 = 0;
		int result5 = 0;
		string[] array = dataById.DDFILLABJKL.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		if (array.Length != 2)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Stair2Slg] 预设梯子动态参数错误,无法解析成两个攀爬点");
			return result;
		}
		string[] array2 = array[0].Split(FOLNGIKNDAM.DLOCGCPIOLD);
		if (array2.Length != 2 || !int.TryParse(array2[0], out result2) || !int.TryParse(array2[1], out result3))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Stair2Slg] 预设梯子动态参数错误,Up点数据无法解析");
			return result;
		}
		string[] array3 = array[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
		if (array3.Length != 2 || !int.TryParse(array3[0], out result4) || !int.TryParse(array3[1], out result5))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Stair2Slg] 预设梯子动态参数错误,Down点数据无法解析");
			return result;
		}
		return (true, new Vector2Int(result2, result3), new Vector2Int(result4, result5));
	}

	private static void NBNIBBENINJ(Vector2Int MKFBKAAKLNP, Vector2Int PDOJHIHOJKC, Dictionary<uint, ALJKDHKEDGI> NBCOLMNCAHJ)
	{
		ALJKDHKEDGI aLJKDHKEDGI = JAGNINFANHG(MKFBKAAKLNP, PDOJHIHOJKC);
		if (aLJKDHKEDGI != ALJKDHKEDGI.Error)
		{
			uint key = OEOECJDKKGM.OOMJHFMKNCA((ushort)MKFBKAAKLNP.x, (ushort)MKFBKAAKLNP.y);
			if (NBCOLMNCAHJ.TryGetValue(key, out var value))
			{
				value |= aLJKDHKEDGI;
				NBCOLMNCAHJ.set_Item(key, value);
			}
			else
			{
				NBCOLMNCAHJ.Add(key, aLJKDHKEDGI);
			}
		}
	}

	public static void OGEDKCPHMHN()
	{
		ABPLIFHHIEO(LKPKEOCIFAI.FNDKCHDODEH.JILGLLLAPDM);
	}

	private static void MDBIEGNJCMF(ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB NOIDFEFDALM)
	{
		uint iHCHOJFOAAJ = NOIDFEFDALM.BJHIGAPDGBP;
		if (!DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(iHCHOJFOAAJ, out var PLJIMODMACH))
		{
			DGJLFHADLFC dGJLFHADLFC = new DGJLFHADLFC();
			dGJLFHADLFC.CDDHONHLOCA = 2u;
			dGJLFHADLFC.EJKEKIMBJLB = NOIDFEFDALM.CAPFJNDIMAF;
			dGJLFHADLFC.BJHIGAPDGBP = NOIDFEFDALM.BJHIGAPDGBP;
			dGJLFHADLFC.BMPKMJAHGJB = new FCBAIIPIBMH
			{
				IKJFNPEOLAC = NOIDFEFDALM.BEGGJMADLDC.IKJFNPEOLAC,
				GDHJNDIODKJ = NOIDFEFDALM.BEGGJMADLDC.GDHJNDIODKJ,
				EBPAPNPPMIB = NOIDFEFDALM.BEGGJMADLDC.EBPAPNPPMIB,
				IONGNCKDGBP = NOIDFEFDALM.BEGGJMADLDC.IONGNCKDGBP
			};
			DMAIBPDOCDD.LJDOEGJAKGD.NNFADBALEHG(dGJLFHADLFC, KECMJIJHEPD.PKAHHCEKBPK.KFEPNBEHGIC);
		}
		else
		{
			PMGDNBGNODK pMGDNBGNODK = PLJIMODMACH.EECLMFDFDOC.JKHMLMIAGKA;
			if (pMGDNBGNODK == PMGDNBGNODK.PreStair)
			{
				PLJIMODMACH.LHPOIMFHADD(DAEJCEHFLKJ.ExitAOI, JLDANEKNAAH: false);
			}
		}
	}

	public static void EACDLAMGFFI(FHOACECHAHK KHOENFHDIMN, Dictionary<uint, ALJKDHKEDGI> NBCOLMNCAHJ)
	{
		if (NBCOLMNCAHJ == null || !NBCOLMNCAHJ.TryGetValue(KHOENFHDIMN.BJHIGAPDGBP, out var value))
		{
			return;
		}
		int num = 16;
		for (int num2 = 1; num2 < num; num2 <<= 1)
		{
			ALJKDHKEDGI aLJKDHKEDGI = (ALJKDHKEDGI)num2;
			if (value.HasFlag(aLJKDHKEDGI))
			{
				JEJLECPALBD(KHOENFHDIMN, aLJKDHKEDGI);
			}
		}
	}

	public static void CLHABJEFCPK(FHOACECHAHK KHOENFHDIMN, Dictionary<uint, HashSet<uint>> GCGLPPKMCCH)
	{
		if (GCGLPPKMCCH == null || !GCGLPPKMCCH.TryGetValue(KHOENFHDIMN.BJHIGAPDGBP, out var value))
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(KHOENFHDIMN.MPBJCGNEAGC))
		{
			string[] array = KHOENFHDIMN.MPBJCGNEAGC.Split(',');
			foreach (string text in array)
			{
				if (!uint.TryParse(text, out var result))
				{
					ICGIBJMKKJL.HCACLDKOOCC($"转换失败，数据:{text}, 整条数据:{KHOENFHDIMN.MPBJCGNEAGC}, 格子id：{KHOENFHDIMN.IHCHOJFOAAJ}");
					return;
				}
				value.Add(result);
			}
		}
		int num = 0;
		foreach (uint item in value)
		{
			if (num == 0)
			{
				KHOENFHDIMN.MPBJCGNEAGC = $"{item}";
			}
			else
			{
				KHOENFHDIMN.MPBJCGNEAGC = $"{KHOENFHDIMN.MPBJCGNEAGC}{','}{item}";
			}
			num++;
		}
		KHOENFHDIMN.NLCEOGLCJCH |= 16u;
	}

	private static (int, int) LOCBNIHMGKC(ALJKDHKEDGI OHCIIIEBAMG)
	{
		switch (OHCIIIEBAMG)
		{
		case ALJKDHKEDGI.Up:
			return (0, 1);
		case ALJKDHKEDGI.Right:
			return (2, 3);
		case ALJKDHKEDGI.Down:
			return (4, 5);
		case ALJKDHKEDGI.Left:
			return (6, 7);
		default:
			ICGIBJMKKJL.HCACLDKOOCC("不应该会跑到这里，要是有需要好好检查了!!!!!");
			return (0, 0);
		}
	}

	public static void ABPLIFHHIEO(double KABDNJFGKME)
	{
		IBIJAPDKBIM = KABDNJFGKME;
	}
}
