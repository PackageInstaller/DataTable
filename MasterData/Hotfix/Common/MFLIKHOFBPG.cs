using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GF2.Battle.Meta;
using GF2.Data;
using GF2.FixedMath;

public class MFLIKHOFBPG
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GFAGBICEABC
	{
		public ECKCCONAFPA calData;

		public BattleExpressionParams battleExpressionParams;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct FAPCKHCPEGN
	{
		public uint tableKey;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct NPFFEOKGGFO
	{
		public LBNMMGDCDFN evaParam;
	}

	private static Dictionary<uint, Func<BattleExpressionParams, double>> HDHKMIJNBBA = new Dictionary<uint, Func<BattleExpressionParams, double>>();

	private static Dictionary<long, Func<BattleExpressionParams, double>> MJBKIEIDFGB = new Dictionary<long, Func<BattleExpressionParams, double>>();

	[ThreadStatic]
	private static List<double> ACBNCKAPPFH;

	private static readonly HashSet<uint> KNCCKCELFCL = new HashSet<uint>();

	private static int NNPLLDMLEOB(JGLEJONPJJG OCFPBMHKNFO, uint BFFHIBEPOLI)
	{
		MLDEKLKGKEO mLDEKLKGKEO = OCFPBMHKNFO.EMLACPILNKI().NKGFNBPBCGI<MLDEKLKGKEO>();
		LAOKFHPMJFF lAOKFHPMJFF = OCFPBMHKNFO.EMLACPILNKI().NKGFNBPBCGI<LAOKFHPMJFF>();
		int result = 0;
		if (mLDEKLKGKEO != null)
		{
			FMBKFPANHPM fMBKFPANHPM = mLDEKLKGKEO.EMJLFHOMIFE;
			switch (BFFHIBEPOLI)
			{
			case 1u:
				result = fMBKFPANHPM.EJJHKBHIGPH;
				break;
			case 2u:
				result = lAOKFHPMJFF.OFBMILKDMPN(OCFPBMHKNFO.HPMLIOLJFFH);
				break;
			case 3u:
				result = lAOKFHPMJFF.OFBMILKDMPN(StageSide.Player1);
				break;
			case 4u:
				result = lAOKFHPMJFF.OFBMILKDMPN(StageSide.Player2);
				break;
			default:
				return 0;
			}
		}
		return result;
	}

	private static void LJBEMAJHONH(DJMPNNCHGHD APLMHLOACEN, ref BattleExpressionParams KPEMDHGNDED)
	{
		if (APLMHLOACEN.EFGOPBPPDPG.LEKIOGABNJP != 0)
		{
			int MGGLMBMIOLE = -1;
			if (APLMHLOACEN.EFGOPBPPDPG.LEKIOGABNJP == 1)
			{
				APLMHLOACEN.OCFPBMHKNFO.LGFBNBECLIA(out MGGLMBMIOLE);
			}
			else if (APLMHLOACEN.EFGOPBPPDPG.LEKIOGABNJP == 2)
			{
				APLMHLOACEN.IEELGIJIDAL.LGFBNBECLIA(out MGGLMBMIOLE);
			}
			if (MGGLMBMIOLE != -1)
			{
				ACBNCKAPPFH.Add(MGGLMBMIOLE);
				KPEMDHGNDED.LvOnMagicfield = MGGLMBMIOLE;
			}
		}
	}

	private static int BBIOADBKFCA(JGLEJONPJJG DKCCIKDMMLJ, uint BHEFEOACDDB)
	{
		if (DKCCIKDMMLJ == null)
		{
			return 0;
		}
		if (BHEFEOACDDB == 0)
		{
			return 0;
		}
		return DKCCIKDMMLJ.BBIOADBKFCA(BHEFEOACDDB);
	}

	private static int HDELMNIDCHO(JGLEJONPJJG DKCCIKDMMLJ, DPAFJKMGHOM GMMAIHHPFDJ)
	{
		if (DKCCIKDMMLJ == null)
		{
			return 0;
		}
		if (DKCCIKDMMLJ is KPMGCBPIFBH kPMGCBPIFBH && kPMGCBPIFBH.CIDMEPDFGNC(out KLAMDHJEEBM AAKDAINNPBB) && AAKDAINNPBB.GFGGGEAIMHE(GMMAIHHPFDJ, out var AANCOLACKNB))
		{
			return AANCOLACKNB;
		}
		return 0;
	}

	private static void HJNABKMNHGC(DJMPNNCHGHD APLMHLOACEN, ref BattleExpressionParams GBCOPEEGOEF)
	{
		for (int i = 0; i < APLMHLOACEN.EFGOPBPPDPG.MHOFPOBEPCK.Length; i++)
		{
			int num = LILBKCOACFI(APLMHLOACEN.EFGOPBPPDPG.MHOFPOBEPCK[i].JHFANBOIACB, APLMHLOACEN.EFGOPBPPDPG.MHOFPOBEPCK[i].HPLIODFOHEG, APLMHLOACEN.EFGOPBPPDPG.MHOFPOBEPCK[i].FMINDLDNIMF, APLMHLOACEN.OCFPBMHKNFO, APLMHLOACEN.IEELGIJIDAL);
			GBCOPEEGOEF.Property.LDLOOKIHCMO(i, num);
			ACBNCKAPPFH.Add(num);
		}
	}

	[CompilerGenerated]
	internal static double KAAPOAHAEMP(double GLDFJPFKFBD, ref FAPCKHCPEGN P_1)
	{
		if (double.IsNaN(GLDFJPFKFBD))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"表达式结果出现0/0错误,id:{P_1.tableKey}, 结果修正为0");
			return 0.0;
		}
		if (GLDFJPFKFBD > 2147483647.0)
		{
			return 2147483647.0;
		}
		if (GLDFJPFKFBD < -2147483648.0)
		{
			return -2147483648.0;
		}
		return GLDFJPFKFBD;
	}

	private static JGLEJONPJJG OBEOHFINKNA(uint DPDLIBIBEPA, JGLEJONPJJG OCFPBMHKNFO, JGLEJONPJJG IEELGIJIDAL, JGLEJONPJJG BPOHPIOMAGP = null)
	{
		return DPDLIBIBEPA switch
		{
			1u => IEELGIJIDAL, 
			3u => BPOHPIOMAGP, 
			_ => OCFPBMHKNFO, 
		};
	}

	private static int LILBKCOACFI(uint JHFANBOIACB, string CKHLANJCAPL, bool AMJAOIOFJBB, JGLEJONPJJG OCFPBMHKNFO, JGLEJONPJJG IEELGIJIDAL)
	{
		switch (JHFANBOIACB)
		{
		case 1u:
		{
			if (HKJNOGHMEIP(CKHLANJCAPL, out var BHEFEOACDDB2))
			{
				return BBIOADBKFCA(OCFPBMHKNFO, BHEFEOACDDB2);
			}
			if (BJGEBIBJIIC(CKHLANJCAPL, out var GMMAIHHPFDJ2))
			{
				return HDELMNIDCHO(OCFPBMHKNFO, GMMAIHHPFDJ2);
			}
			if (!AMJAOIOFJBB)
			{
				return OCFPBMHKNFO.JMJGDAGECHD(CKHLANJCAPL.FGGNFGFHFCG(), GMBJCDEDILC: true);
			}
			return OCFPBMHKNFO.JMJGDAGECHD(CKHLANJCAPL.FGGNFGFHFCG());
		}
		case 2u:
		{
			if (HKJNOGHMEIP(CKHLANJCAPL, out var BHEFEOACDDB))
			{
				return BBIOADBKFCA(IEELGIJIDAL, BHEFEOACDDB);
			}
			if (BJGEBIBJIIC(CKHLANJCAPL, out var GMMAIHHPFDJ))
			{
				return HDELMNIDCHO(IEELGIJIDAL, GMMAIHHPFDJ);
			}
			if (!AMJAOIOFJBB)
			{
				return IEELGIJIDAL.JMJGDAGECHD(CKHLANJCAPL.FGGNFGFHFCG(), GMBJCDEDILC: true);
			}
			return IEELGIJIDAL.JMJGDAGECHD(CKHLANJCAPL.FGGNFGFHFCG());
		}
		default:
			return 0;
		}
	}

	private static (int, fix64) AMKKBJFBEPE(ECKCCONAFPA EOEOMCINJGO, string LJEJFFHEBDB, in BattleExpressionParams KPEMDHGNDED, bool COENDBFBPHD = false, int OFJEPGMJDBG = 0)
	{
		if (!"battleExpressionParams".Equals("battleExpressionParams"))
		{
			NKPCJIMOOLG.HCACLDKOOCC("计算函数声明的参数名称与常量声明对不上，请改名核对");
			return (0, fix64.MEKONCAOKFG(0));
		}
		if (ACBNCKAPPFH.Count <= 0)
		{
			return (0, fix64.MEKONCAOKFG(0));
		}
		FAPCKHCPEGN fAPCKHCPEGN = default;
		fAPCKHCPEGN.tableKey = EOEOMCINJGO.IHCHOJFOAAJ;
		fix64 fix65;
		if (COENDBFBPHD)
		{
			long key = (long)(((ulong)fAPCKHCPEGN.tableKey << 32) | (uint)OFJEPGMJDBG);
			if (MJBKIEIDFGB.TryGetValue(key, out var value))
			{
				fix65 = fix64.MEKONCAOKFG(KAAPOAHAEMP(value(KPEMDHGNDED), ref fAPCKHCPEGN));
				return (fix64.BJOMNPPFKNI(fix65), fix65);
			}
			fix65 = fix64.MEKONCAOKFG(KAAPOAHAEMP(AGHOBGMFLAE(fAPCKHCPEGN.tableKey, LJEJFFHEBDB, COENDBFBPHD: true, OFJEPGMJDBG)(KPEMDHGNDED), ref fAPCKHCPEGN));
			return (fix64.BJOMNPPFKNI(fix65), fix65);
		}
		if (LGGKMGKFCNE.GAKCPHDFIAB.TryGetValue((int)EOEOMCINJGO.GIAHPCHDFPO, out var value2))
		{
			fix65 = fix64.MEKONCAOKFG(KAAPOAHAEMP(value2(ACBNCKAPPFH, EOEOMCINJGO.AJMADLLLLDF), ref fAPCKHCPEGN));
			return (fix64.BJOMNPPFKNI(fix65), fix65);
		}
		if (KNCCKCELFCL.Add(fAPCKHCPEGN.tableKey))
		{
			NKPCJIMOOLG.HCACLDKOOCC($" 未发现表达式静态代码 ：表达式表id ：{fAPCKHCPEGN.tableKey} 尝试使用解释执行");
		}
		if (HDHKMIJNBBA.TryGetValue(fAPCKHCPEGN.tableKey, out var value3))
		{
			fix65 = fix64.MEKONCAOKFG(KAAPOAHAEMP(value3(KPEMDHGNDED), ref fAPCKHCPEGN));
			return (fix64.BJOMNPPFKNI(fix65), fix65);
		}
		fix65 = fix64.MEKONCAOKFG(KAAPOAHAEMP(AGHOBGMFLAE(fAPCKHCPEGN.tableKey, LJEJFFHEBDB)(KPEMDHGNDED), ref fAPCKHCPEGN));
		return (fix64.BJOMNPPFKNI(fix65), fix65);
	}

	private static void EIENPHCILMK(DJMPNNCHGHD APLMHLOACEN, ref BattleExpressionParams GBCOPEEGOEF)
	{
		for (int i = 0; i < APLMHLOACEN.EFGOPBPPDPG.EJANMECLEKH.Length; i++)
		{
			int num = LFDAIBGGEIB(APLMHLOACEN.EFGOPBPPDPG.EJANMECLEKH[i].JHFANBOIACB, APLMHLOACEN.EFGOPBPPDPG.EJANMECLEKH[i].HPLIODFOHEG.AENKFOPPAGP(), APLMHLOACEN.OCFPBMHKNFO, APLMHLOACEN.IEELGIJIDAL);
			GBCOPEEGOEF.DynamicProperty.LDLOOKIHCMO(i, num);
			ACBNCKAPPFH.Add(num);
		}
	}

	private static void DNPGJLOGKPG(DJMPNNCHGHD APLMHLOACEN, ref BattleExpressionParams KPEMDHGNDED)
	{
		if (APLMHLOACEN.EFGOPBPPDPG.BFBKEBALALA.Length == 0)
		{
			return;
		}
		BGNNJEKBEJL bGNNJEKBEJL = APLMHLOACEN.OCFPBMHKNFO.EMLACPILNKI().NKGFNBPBCGI<BGNNJEKBEJL>();
		if (bGNNJEKBEJL.LMIAJLCNPBB == null || !bGNNJEKBEJL.LMIAJLCNPBB.EBNAGCMNMLJ<MIPAFNONDKM>(ILEINPEKAFP.Rouge, out var DMLAAAJAFLL))
		{
			return;
		}
		NPFFEOKGGFO nPFFEOKGGFO = default;
		for (int i = 0; i < APLMHLOACEN.EFGOPBPPDPG.BFBKEBALALA.Length; i++)
		{
			nPFFEOKGGFO.evaParam = APLMHLOACEN.EFGOPBPPDPG.BFBKEBALALA[i];
			if (nPFFEOKGGFO.evaParam != null)
			{
				int num = 0;
				switch (nPFFEOKGGFO.evaParam.NLCEOGLCJCH)
				{
				case FGGJALEHDEI.FactionPoints:
					num = DLLBENDOMMM(DMLAAAJAFLL.CMHBJJGMMHH, DMLAAAJAFLL.KIPPKLFKIAP, ref nPFFEOKGGFO);
					break;
				case FGGJALEHDEI.CompanionsOwned:
					num = DLLBENDOMMM(DMLAAAJAFLL.EFNENIIFMPA, DMLAAAJAFLL.MOMADICGFPL, ref nPFFEOKGGFO);
					break;
				case FGGJALEHDEI.UnitEnhanceCountByAttr:
					num = DLLBENDOMMM(DMLAAAJAFLL.OELPNJJFLFA, DMLAAAJAFLL.GKPKAENCNGI, ref nPFFEOKGGFO);
					break;
				case FGGJALEHDEI.ChipsByFaction:
					num = DLLBENDOMMM(DMLAAAJAFLL.JGLACPJPBOH, DMLAAAJAFLL.LPFGKLOAOCM, ref nPFFEOKGGFO);
					break;
				case FGGJALEHDEI.CuriosTotalCount:
					num = (int)DMLAAAJAFLL.EIPOHCOLOLI;
					break;
				case FGGJALEHDEI.ShopCurrency:
					num = (int)DMLAAAJAFLL.OGBKNMDCBFK;
					break;
				case FGGJALEHDEI.ShopCurrencyLost:
					num = (int)DMLAAAJAFLL.KNBFMFGCNOP;
					break;
				case FGGJALEHDEI.FactionShopPluginsOwned:
					num = DMLAAAJAFLL.IJLFMCAOKJN;
					break;
				case FGGJALEHDEI.FactionEventCount:
					num = (int)DMLAAAJAFLL.ABPIEOAKPFG;
					break;
				}
				KPEMDHGNDED.SysParameters.LDLOOKIHCMO(i, num);
				ACBNCKAPPFH.Add(num);
			}
		}
	}

	private static int LFDAIBGGEIB(uint JHFANBOIACB, PFFAKNLBFMI CKHLANJCAPL, JGLEJONPJJG OCFPBMHKNFO, JGLEJONPJJG IEELGIJIDAL)
	{
		Unique.HKCCDPJNJKL(OCFPBMHKNFO.GPNEDNDNELJ, out var FJLPDJOIEAI);
		Unique.HKCCDPJNJKL(IEELGIJIDAL.GPNEDNDNELJ, out var FJLPDJOIEAI2);
		int IMBDBDFDNLH;
		switch (JHFANBOIACB)
		{
		case 1u:
			if (OCFPBMHKNFO.GPJCCEENAEL(CKHLANJCAPL, out IMBDBDFDNLH, Unique.Default, Unique.Default))
			{
				return IMBDBDFDNLH;
			}
			break;
		case 2u:
			if (IEELGIJIDAL.GPJCCEENAEL(CKHLANJCAPL, out IMBDBDFDNLH, Unique.Default, Unique.Default))
			{
				return IMBDBDFDNLH;
			}
			break;
		case 3u:
			if (OCFPBMHKNFO.GPJCCEENAEL(CKHLANJCAPL, out IMBDBDFDNLH, FJLPDJOIEAI, FJLPDJOIEAI2))
			{
				return IMBDBDFDNLH;
			}
			break;
		case 4u:
			if (IEELGIJIDAL.GPJCCEENAEL(CKHLANJCAPL, out IMBDBDFDNLH, FJLPDJOIEAI, FJLPDJOIEAI2))
			{
				return IMBDBDFDNLH;
			}
			break;
		}
		return 0;
	}

	private static Func<BattleExpressionParams, double> AGHOBGMFLAE(uint ENJEPJGFMHH, string LJEJFFHEBDB, bool COENDBFBPHD = false, int OFJEPGMJDBG = 0)
	{
		try
		{
			Func<BattleExpressionParams, double> func = EPLFJBBIAMI.KIEJAKPPPOK<BattleExpressionParams, double>(LJEJFFHEBDB, new string[1] { "battleExpressionParams" });
			if (COENDBFBPHD)
			{
				long key = (long)(((ulong)ENJEPJGFMHH << 32) | (uint)OFJEPGMJDBG);
				MJBKIEIDFGB.set_Item(key, func);
			}
			else
			{
				HDHKMIJNBBA.set_Item(ENJEPJGFMHH, func);
			}
			return func;
		}
		catch (Exception arg)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"【表达式容错日志】表达式出错：表达式表id ：{ENJEPJGFMHH} 源表达式{LJEJFFHEBDB}，堆栈：{arg}");
			return null;
		}
	}

	private static void PJGNAOGMBGK(DJMPNNCHGHD APLMHLOACEN, ref BattleExpressionParams KPEMDHGNDED)
	{
		if (APLMHLOACEN.EFGOPBPPDPG.GLPLDKIFAPH.Length == 0)
		{
			return;
		}
		DEJLAFDAGEA dEJLAFDAGEA = APLMHLOACEN.OCFPBMHKNFO.EMLACPILNKI().NKGFNBPBCGI<DEJLAFDAGEA>();
		if (dEJLAFDAGEA == null)
		{
			return;
		}
		for (int i = 0; i < APLMHLOACEN.EFGOPBPPDPG.NPEOAPBKJJP.Length; i++)
		{
			NJGEIFOGKLG nJGEIFOGKLG = APLMHLOACEN.EFGOPBPPDPG.NPEOAPBKJJP[i];
			if (nJGEIFOGKLG != null)
			{
				int num = dEJLAFDAGEA.LKADOELKCKB(APLMHLOACEN.OCFPBMHKNFO.HPMLIOLJFFH, (uint)nJGEIFOGKLG.IOBJJHNEPDJ);
				KPEMDHGNDED.Energy.LDLOOKIHCMO(i, num);
				ACBNCKAPPFH.Add(num);
			}
		}
	}

	[CompilerGenerated]
	internal static int DLLBENDOMMM(uint FKFAIAPINCK, IReadOnlyDictionary<uint, uint> PGBOJOIBNEE, ref NPFFEOKGGFO P_2)
	{
		if (P_2.evaParam.IOBJJHNEPDJ == -1)
		{
			return (int)FKFAIAPINCK;
		}
		if (PGBOJOIBNEE.TryGetValue((uint)P_2.evaParam.IOBJJHNEPDJ, out var value))
		{
			return (int)value;
		}
		return 0;
	}

	internal static bool BJGEBIBJIIC(string CKHLANJCAPL, out DPAFJKMGHOM GMMAIHHPFDJ)
	{
		GMMAIHHPFDJ = DPAFJKMGHOM.None;
		if (string.IsNullOrWhiteSpace(CKHLANJCAPL))
		{
			return false;
		}
		if (!CKHLANJCAPL.DMILCPDEDKK("Support_"))
		{
			return false;
		}
		char c = CKHLANJCAPL.get_Chars(CKHLANJCAPL.Length - 1);
		if (!char.IsDigit(c))
		{
			return false;
		}
		int num = c - 48;
		if (num < 1 || num > 6)
		{
			return false;
		}
		GMMAIHHPFDJ = (DPAFJKMGHOM)num;
		return true;
	}

	private static void LEDDBPOBLKG(DJMPNNCHGHD APLMHLOACEN, ref BattleExpressionParams KPEMDHGNDED)
	{
		CABEPHEIHFG oACFCFMPIEC = APLMHLOACEN.EFGOPBPPDPG.OACFCFMPIEC;
		if (oACFCFMPIEC != null)
		{
			int num = 0;
			JGLEJONPJJG jGLEJONPJJG = ((oACFCFMPIEC.ABJMHMEFHOE == 2) ? APLMHLOACEN.IEELGIJIDAL : APLMHLOACEN.OCFPBMHKNFO);
			PNBEGPAEPMH pNBEGPAEPMH = jGLEJONPJJG?.EMLACPILNKI()?.NKGFNBPBCGI<PNBEGPAEPMH>();
			if (pNBEGPAEPMH != null)
			{
				num = pNBEGPAEPMH.MHGOPGAECNH(jGLEJONPJJG.LHDLJFHBFHA, oACFCFMPIEC.HIEIAKBBOAE);
			}
			KPEMDHGNDED.Displacement = num;
			ACBNCKAPPFH.Add(num);
		}
	}

	public static bool HKJNOGHMEIP(string CKHLANJCAPL, out uint BHEFEOACDDB)
	{
		BHEFEOACDDB = 0u;
		if (string.IsNullOrWhiteSpace(CKHLANJCAPL))
		{
			return false;
		}
		if (!CKHLANJCAPL.Contains("shield_hp_type"))
		{
			return false;
		}
		char c = CKHLANJCAPL.get_Chars(CKHLANJCAPL.Length - 1);
		if (!char.IsDigit(c))
		{
			return false;
		}
		BHEFEOACDDB = (uint)(c - 48);
		return true;
	}

	[CompilerGenerated]
	internal static int JGGPMEHGCBB(PieceWishStage FGFDEEDIBAO, ref GFAGBICEABC P_1)
	{
		if (FGFDEEDIBAO.Formula == null)
		{
			return FGFDEEDIBAO.Value;
		}
		int num = 0;
		fix64.MEKONCAOKFG(0);
		return AMKKBJFBEPE(P_1.calData, FGFDEEDIBAO.Formula, in P_1.battleExpressionParams, COENDBFBPHD: true, FGFDEEDIBAO.Idx).Item1;
	}

	private static void CPNIFANJFPK(DJMPNNCHGHD APLMHLOACEN, ref BattleExpressionParams KPEMDHGNDED)
	{
		if (APLMHLOACEN.EFGOPBPPDPG.HEPNPHGIGBL.Length == 0)
		{
			return;
		}
		for (int i = 0; i < APLMHLOACEN.EFGOPBPPDPG.HEPNPHGIGBL.Length; i++)
		{
			OGEENFDMLCM oGEENFDMLCM = APLMHLOACEN.EFGOPBPPDPG.HEPNPHGIGBL[i];
			int num = 0;
			if (oGEENFDMLCM.KKGEHCPMFDC != 1)
			{
				if (oGEENFDMLCM.KKGEHCPMFDC != 2)
				{
					num = ((oGEENFDMLCM.KKGEHCPMFDC != 0) ? APLMHLOACEN.OCFPBMHKNFO.FNGHJIKLKFA((uint)oGEENFDMLCM.DKHBOGAMFFE) : APLMHLOACEN.OCFPBMHKNFO.FNGHJIKLKFA((uint)oGEENFDMLCM.DKHBOGAMFFE));
				}
				else
				{
					num = APLMHLOACEN.IEELGIJIDAL.FNGHJIKLKFA((uint)oGEENFDMLCM.DKHBOGAMFFE);
				}
			}
			else
			{
				num = APLMHLOACEN.OCFPBMHKNFO.FNGHJIKLKFA((uint)oGEENFDMLCM.DKHBOGAMFFE);
			}
			KPEMDHGNDED.AbilityUsageTimes.LDLOOKIHCMO(i, num);
			ACBNCKAPPFH.Add(num);
		}
	}

	private static void JBEBEAOANBD(DJMPNNCHGHD APLMHLOACEN, ref BattleExpressionParams GBCOPEEGOEF)
	{
		for (int i = 0; i < APLMHLOACEN.EFGOPBPPDPG.JNKCLFNLODO.Length; i++)
		{
			JDLPEDDFGJM jDLPEDDFGJM = APLMHLOACEN.EFGOPBPPDPG.JNKCLFNLODO[i];
			JGLEJONPJJG jGLEJONPJJG = OBEOHFINKNA(jDLPEDDFGJM.JHFANBOIACB, APLMHLOACEN.OCFPBMHKNFO, APLMHLOACEN.IEELGIJIDAL, APLMHLOACEN.BPOHPIOMAGP);
			if (jGLEJONPJJG == null)
			{
				ACBNCKAPPFH.Add(0.0);
				continue;
			}
			int num = 0;
			switch (jDLPEDDFGJM.JDFHLANLIOJ)
			{
			case 1:
			{
				if (jGLEJONPJJG.INBCFDPJHFF((int)jDLPEDDFGJM.CFIPIDHJMFG, out var FOKABPCGHLP) && !FOKABPCGHLP.LADOMFNPHAO)
				{
					GBCOPEEGOEF.Buffs.LDLOOKIHCMO(i, FOKABPCGHLP.NGPABPFGPOL);
					num = FOKABPCGHLP.NGPABPFGPOL;
				}
				break;
			}
			case 2:
			{
				if (jGLEJONPJJG.GEIOAFJDADI((int)jDLPEDDFGJM.CFIPIDHJMFG, out var FOKABPCGHLP2) && !FOKABPCGHLP2.LADOMFNPHAO)
				{
					GBCOPEEGOEF.Buffs.LDLOOKIHCMO(i, FOKABPCGHLP2.NGPABPFGPOL);
					num = FOKABPCGHLP2.NGPABPFGPOL;
				}
				break;
			}
			case 3:
			{
				List<JBLGOBPAHFH> list = global::CBJBMMNFNCJ<List<JBLGOBPAHFH>>.BPNNBLKPKGL();
				jGLEJONPJJG.BIOGELCGAHA(jDLPEDDFGJM.CFIPIDHJMFG, list);
				if (list.Count > 0)
				{
					GBCOPEEGOEF.Buffs.LDLOOKIHCMO(i, list.Count);
					num = list.Count;
				}
				global::CBJBMMNFNCJ<List<JBLGOBPAHFH>>.ReleaseGlobal(list);
				break;
			}
			case 4:
			{
				int num2 = jGLEJONPJJG.NMKOJKMNMNJ((uint)jDLPEDDFGJM.CFIPIDHJMFG, jGLEJONPJJG.GPNEDNDNELJ, 0, 0);
				GBCOPEEGOEF.Buffs.LDLOOKIHCMO(i, num2);
				num = num2;
				break;
			}
			}
			ACBNCKAPPFH.Add(num);
		}
	}

	private static void FCMLFOEDGGM(DJMPNNCHGHD APLMHLOACEN, ref BattleExpressionParams KPEMDHGNDED)
	{
		if (!APLMHLOACEN.OCFPBMHKNFO.AJFCAMKKJAB)
		{
			return;
		}
		for (int i = 0; i < APLMHLOACEN.EFGOPBPPDPG.BJEMHNEFBGE.Length; i++)
		{
			int jFDBEBMJNEE = APLMHLOACEN.EFGOPBPPDPG.BJEMHNEFBGE[i];
			if (APLMHLOACEN.OCFPBMHKNFO.MPLBFNGELEB(APLMHLOACEN.KFIGOFFLGFA, jFDBEBMJNEE, out var IMBDBDFDNLH))
			{
				KPEMDHGNDED.WeaponPartSepc.LDLOOKIHCMO(i, IMBDBDFDNLH);
				ACBNCKAPPFH.Add(IMBDBDFDNLH);
			}
			else
			{
				ACBNCKAPPFH.Add(0.0);
			}
		}
	}

	private static int MEAMGDOKMDE(uint JHFANBOIACB, string CKHLANJCAPL, JGLEJONPJJG OCFPBMHKNFO, JGLEJONPJJG IEELGIJIDAL)
	{
		switch (JHFANBOIACB)
		{
		case 1u:
		{
			if (OCFPBMHKNFO.MHCOMKDCKAI(CKHLANJCAPL, out var IMBDBDFDNLH2))
			{
				return IMBDBDFDNLH2;
			}
			break;
		}
		case 2u:
		{
			if (IEELGIJIDAL.MHCOMKDCKAI(CKHLANJCAPL, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			break;
		}
		}
		return 0;
	}

	private static void KCHBMONOPIO(DJMPNNCHGHD APLMHLOACEN, ref BattleExpressionParams GBCOPEEGOEF)
	{
		for (int i = 0; i < APLMHLOACEN.EFGOPBPPDPG.DHGCEIDGBDO.Length; i++)
		{
			int num = MEAMGDOKMDE(APLMHLOACEN.EFGOPBPPDPG.DHGCEIDGBDO[i].JHFANBOIACB, APLMHLOACEN.EFGOPBPPDPG.DHGCEIDGBDO[i].HPLIODFOHEG, APLMHLOACEN.OCFPBMHKNFO, APLMHLOACEN.IEELGIJIDAL);
			GBCOPEEGOEF.RegisterValue.LDLOOKIHCMO(i, num);
			ACBNCKAPPFH.Add(num);
		}
	}

	public MFLIKHOFBPG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public static int NNANHFAGKBI(in DJMPNNCHGHD APLMHLOACEN)
	{
		GFAGBICEABC gFAGBICEABC = default;
		gFAGBICEABC.calData = APLMHLOACEN.EFGOPBPPDPG;
		if (ACBNCKAPPFH == null)
		{
			ACBNCKAPPFH = new List<double>();
		}
		ACBNCKAPPFH.Clear();
		gFAGBICEABC.battleExpressionParams = default;
		HJNABKMNHGC(APLMHLOACEN, ref gFAGBICEABC.battleExpressionParams);
		EIENPHCILMK(APLMHLOACEN, ref gFAGBICEABC.battleExpressionParams);
		JBEBEAOANBD(APLMHLOACEN, ref gFAGBICEABC.battleExpressionParams);
		KCHBMONOPIO(APLMHLOACEN, ref gFAGBICEABC.battleExpressionParams);
		int num = 0;
		if (string.IsNullOrEmpty(gFAGBICEABC.calData.KCINAODCKFF))
		{
			num = 0;
		}
		else if (gFAGBICEABC.calData.KCINAODCKFF.Equals("1"))
		{
			num = OEOECJDKKGM.ODBMOHONKKM(APLMHLOACEN.OCFPBMHKNFO, APLMHLOACEN.IEELGIJIDAL).MOKLNBFLMFP();
			ACBNCKAPPFH.Add(num);
		}
		else
		{
			num = 0;
			ACBNCKAPPFH.Add(num);
		}
		int num2 = 0;
		if (string.IsNullOrEmpty(gFAGBICEABC.calData.MOPLFOBEBKG))
		{
			num2 = 0;
		}
		else if (gFAGBICEABC.calData.MOPLFOBEBKG.Equals("1"))
		{
			num2 = APLMHLOACEN.OCFPBMHKNFO.KFEFKPKMNBF;
			ACBNCKAPPFH.Add(num2);
		}
		else
		{
			num2 = 0;
			ACBNCKAPPFH.Add(num2);
		}
		FCMLFOEDGGM(APLMHLOACEN, ref gFAGBICEABC.battleExpressionParams);
		DNPGJLOGKPG(APLMHLOACEN, ref gFAGBICEABC.battleExpressionParams);
		int num3 = 0;
		if (gFAGBICEABC.calData.DDPBKONGMOC != 0)
		{
			num3 = NNPLLDMLEOB(APLMHLOACEN.OCFPBMHKNFO, gFAGBICEABC.calData.GNNMBHMPIHO);
			ACBNCKAPPFH.Add(num3);
		}
		PJGNAOGMBGK(APLMHLOACEN, ref gFAGBICEABC.battleExpressionParams);
		CPNIFANJFPK(APLMHLOACEN, ref gFAGBICEABC.battleExpressionParams);
		LJBEMAJHONH(APLMHLOACEN, ref gFAGBICEABC.battleExpressionParams);
		LEDDBPOBLKG(APLMHLOACEN, ref gFAGBICEABC.battleExpressionParams);
		gFAGBICEABC.battleExpressionParams.Distance = num;
		gFAGBICEABC.battleExpressionParams.Round = num3;
		gFAGBICEABC.battleExpressionParams.Potential = num2;
		int num4 = 0;
		fix64 fix65 = fix64.MEKONCAOKFG(0);
		(num4, fix65) = AMKKBJFBEPE(gFAGBICEABC.calData, gFAGBICEABC.calData.DPIODKGHJHB, in gFAGBICEABC.battleExpressionParams);
		if (gFAGBICEABC.calData.LDKMLPMALJA != null && gFAGBICEABC.calData.LDKMLPMALJA.Count > 0)
		{
			bool flag = false;
			foreach (PieceWishStage item in gFAGBICEABC.calData.LDKMLPMALJA)
			{
				if (fix64.FNCJFNAMCBH(fix65, fix64.MEKONCAOKFG(item.Min)) && fix64.EADCAHOAADH(fix65, fix64.MEKONCAOKFG(item.Max)))
				{
					num4 = JGGPMEHGCBB(item, ref gFAGBICEABC);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				num4 = JGGPMEHGCBB(gFAGBICEABC.calData.LDKMLPMALJA.get_Item(gFAGBICEABC.calData.LDKMLPMALJA.Count - 1), ref gFAGBICEABC);
			}
		}
		return num4;
	}
}
