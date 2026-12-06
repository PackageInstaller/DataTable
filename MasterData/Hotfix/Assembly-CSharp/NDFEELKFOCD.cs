using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using MiniGames.Chess;

public class NDFEELKFOCD
{
	private int IAKBKOCGKEE;

	private int OBBICPDEHIK;

	private int CFCCPJILAJC;

	private int BFBPFLLFHBC;

	private float OKOKHEIPANO;

	private bool KAEOMMIGDDA;

	public MIDCHPOCOAJ FOGGPDJOKBP;

	public uint BBDOHCJJNOP;

	private bool AEFJLFDPFBF;

	private Dictionary<MIDCHPOCOAJ, int> DPKDPBMKCBM = new Dictionary<MIDCHPOCOAJ, int>();

	private LinkedList<float> IECCFKAAPLC = new LinkedList<float>();

	private KOLKCGIIHIP DAKIFLNNEFB;

	private Dictionary<int, int> PLCDCDFMLHP = new Dictionary<int, int>();

	public IAECLCFMGFI JKBFIAPPDKF;

	public Dictionary<int, KGMEOKPHIPD> IGOBFIMOEFB;

	private Dictionary<int, List<int>> FLBDDKFDLPB = new Dictionary<int, List<int>>();

	private List<EFEOGLDKDEB.ODPHCBDEBIK> HNLOGACKEFG = new List<EFEOGLDKDEB.ODPHCBDEBIK>();

	private static Dictionary<int, int> CGBKKHODJPI = new Dictionary<int, int>();

	private List<MIDCHPOCOAJ> CIPFLCOEANI = new List<MIDCHPOCOAJ>();

	public int MCECGOJNAPA => IAKBKOCGKEE;

	public int MPGDGALNHOB => OBBICPDEHIK;

	public int MDCDDELBKCD => CFCCPJILAJC;

	public int AMHKHEFCHAO => BFBPFLLFHBC;

	public float HKNFNJFENIB => OKOKHEIPANO;

	public MDOOOEFIHNC GIHKAGKCKEL => DAKIFLNNEFB?.AGFOOEIJDHF;

	public KGMEOKPHIPD DBFKIMHNINJ
	{
		get
		{
			if (IGOBFIMOEFB == null)
			{
				return null;
			}
			if (!IGOBFIMOEFB.TryGetValue(OBBICPDEHIK, out var value))
			{
				if (OBBICPDEHIK <= 1)
				{
					return null;
				}
				if (IGOBFIMOEFB.TryGetValue(1, out var value2))
				{
					return value2;
				}
			}
			return value;
		}
	}

	public float LHJFJJAMNIH
	{
		get
		{
			float num = (float)DLPLGNHPJKE.OBMBLPHCNOB(DAKIFLNNEFB.AGFOOEIJDHF as MIDCHPOCOAJ, null, JKBFIAPPDKF.LMPKNNDBFFF);
			if (num != 0f)
			{
				return num;
			}
			return 999999f;
		}
	}

	public uint PCKHODGKEKK => (uint)DLPLGNHPJKE.OBMBLPHCNOB(DAKIFLNNEFB.AGFOOEIJDHF as MIDCHPOCOAJ, null, DBFKIMHNINJ?.IICGPCLBPMP ?? "0");

	public RepeatedField<int> PFKHHCLLGDN => JKBFIAPPDKF.FOALNGBDNFN;

	public bool EPJLJEHHCFI => OBBICPDEHIK > 0;

	public int PGLFKGMIOIB => DBFKIMHNINJ?.MGECHKNIMJO ?? 0;

	public List<string> LHDJANCHGAA => DBFKIMHNINJ?.OHONBAIHFMB.Split('|').ToList() ?? new List<string> { "0" };

	public int APNJGHJGDPP => DBFKIMHNINJ?.OHOKMCJHPDP ?? 0;

	public List<string> AKIHDMDKGEJ => DBFKIMHNINJ?.NOBNKIMLHNG.Split(',').ToList();

	public int IONAFDMJKEA
	{
		get
		{
			if (AKIHDMDKGEJ.Count < 1)
			{
				return 0;
			}
			return (int)DLPLGNHPJKE.OBMBLPHCNOB(FOGGPDJOKBP, null, AKIHDMDKGEJ?.get_Item(0) ?? "0");
		}
	}

	public int KAOIJNKPIEC
	{
		get
		{
			if (AKIHDMDKGEJ.Count < 2)
			{
				return 0;
			}
			return Convert.ToInt32(AKIHDMDKGEJ?.get_Item(1) ?? "0");
		}
	}

	public int HGFGAIIGHIA
	{
		get
		{
			if (AKIHDMDKGEJ.Count < 3)
			{
				return 0;
			}
			return Convert.ToInt32(AKIHDMDKGEJ?.get_Item(2) ?? "0");
		}
	}

	public void IEMCLILCILM()
	{
		KGMEOKPHIPD kGMEOKPHIPD = DBFKIMHNINJ;
		if ((kGMEOKPHIPD != null && kGMEOKPHIPD.JEHLKOILBPO == 1) || JKBFIAPPDKF == null)
		{
			return;
		}
		float num = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK;
		bool flag = IECCFKAAPLC.Count > 0 && num >= IECCFKAAPLC.First.Value;
		switch ((PINICFKFGME)JKBFIAPPDKF.NLANGODLLBN)
		{
		case PINICFKFGME.Singleton:
			if (flag)
			{
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff] buffid[{IAKBKOCGKEE}] layer[{OBBICPDEHIK}] 时间到[curTime:{num}]>=[dieTime:{IECCFKAAPLC.First.Value}], buff层数将消亡");
				}
				MAJGKFIAEMH();
			}
			break;
		case PINICFKFGME.MultiWithRefreshTime:
			if (flag)
			{
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff] buffid[{IAKBKOCGKEE}] layer[{OBBICPDEHIK}] 时间到[curTime:{num}]>=[dieTime:{IECCFKAAPLC.First.Value}], buff层数将消亡");
				}
				MAJGKFIAEMH(OBBICPDEHIK);
			}
			break;
		case PINICFKFGME.MultiUnique:
			while (flag)
			{
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff] buffid[{IAKBKOCGKEE}] layer[{OBBICPDEHIK}] 时间到[curTime:{num}]>=[oldest dieTime:{IECCFKAAPLC.First.Value}], buff层数将消亡");
				}
				MAJGKFIAEMH();
				flag = IECCFKAAPLC.Count > 0 && num >= IECCFKAAPLC.First.Value;
			}
			break;
		default:
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-WARNING] 未处理的叠加类型type=[{JKBFIAPPDKF?.NLANGODLLBN}]//BuffId=[{IAKBKOCGKEE}]");
			}
			break;
		}
	}

	public void BHJJHABHLIL(object BLBAOLKJKLI)
	{
		if (ChessDebug.DBGPrintBuff)
		{
			LoggerHelper.Info($"[ChessBuff-Trigger] 开始尝试触发buff:id=[{IAKBKOCGKEE}] layer=[{OBBICPDEHIK}]");
		}
		uint num = PCKHODGKEKK;
		if (num != 0 && CFCCPJILAJC >= num)
		{
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-WARNING] 触发参数已达上限 不再触发:id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]");
			}
			return;
		}
		float num2 = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK;
		double num3 = DLPLGNHPJKE.OBMBLPHCNOB(DAKIFLNNEFB.AGFOOEIJDHF, null, DBFKIMHNINJ?.IKKFHMCIDIP ?? "0");
		if (num3 > 0.0 && OKOKHEIPANO > 0f && (double)OKOKHEIPANO + num3 > (double)num2)
		{
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-WARNING] 距上次触发间隔太短，不可触发. 上次触发=[{OKOKHEIPANO}],当前间隔=[{num2 - OKOKHEIPANO}], 需求间隔=[{num3}]//id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]");
			}
		}
		else if (DBFKIMHNINJ != null)
		{
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-Trigger] 尝试触发 SUCCESS, 开始记录触发 // id=[{IAKBKOCGKEE}] layer=[{OBBICPDEHIK}]");
			}
			CFCCPJILAJC++;
			OKOKHEIPANO = num2;
			BFBPFLLFHBC = 0;
			foreach (int item in DBFKIMHNINJ.PLDNADKNAIA)
			{
				if (item == 0)
				{
					continue;
				}
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff-Trigger] |--触发 Result // id=[{IAKBKOCGKEE}] layer=[{OBBICPDEHIK}] resultId=[{(uint)item}]");
				}
				int? num4 = LKPKEOCIFAI.HGAFFOBCBML.GetDataById((uint)item)?.JLJKODIMNGI;
				MIDCHPOCOAJ iEELGIJIDAL = null;
				if (num4 == 2)
				{
					iEELGIJIDAL = DAKIFLNNEFB.AMOLKPBCCLB;
				}
				else if (num4 == 3)
				{
					if (BLBAOLKJKLI is MIDCHPOCOAJ mIDCHPOCOAJ)
					{
						iEELGIJIDAL = mIDCHPOCOAJ;
					}
				}
				else if (num4 == 4)
				{
					iEELGIJIDAL = DAKIFLNNEFB.PNLKAMHDFNG;
				}
				else if (DAKIFLNNEFB.AGFOOEIJDHF is AKJAHNFLLBL eJKOKIMPEGE)
				{
					List<MIDCHPOCOAJ> list = Singleton<CCIBFPNNJGO>.Instance.DHLPJOAAGFN(FOGGPDJOKBP, eJKOKIMPEGE, (uint)item);
					iEELGIJIDAL = ((list.Count > 0) ? list.get_Item(0) : null);
				}
				else
				{
					iEELGIJIDAL = Singleton<CCIBFPNNJGO>.Instance.DDDIEPGEELJ(DAKIFLNNEFB.KFNJFGGPNCE, (uint)item);
				}
				Singleton<CCIBFPNNJGO>.Instance.OJGBOMBIPDB(new OFDDBOLHJPB(FOGGPDJOKBP, iEELGIJIDAL, (uint)item, null, HPHDMAHFDOP()));
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff-Trigger] |--Result 触发成功 // id=[{IAKBKOCGKEE}] layer=[{OBBICPDEHIK}] resultId=[{(uint)item}]");
				}
			}
			ALKPHMHCNPG(3);
			KGMEOKPHIPD kGMEOKPHIPD = DBFKIMHNINJ;
			if (kGMEOKPHIPD == null || kGMEOKPHIPD.JEHLKOILBPO != 1)
			{
				return;
			}
			if (num != 0 && CFCCPJILAJC >= num)
			{
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff-Trigger] |--次数消亡 Trigger后削减一层layer // id=[{IAKBKOCGKEE}] layer=[{OBBICPDEHIK}]");
				}
				MAJGKFIAEMH();
			}
			else if (num == 0 && ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-WARNING] Buff配置了次数用完消亡、但是没有次数上限，是配置问题吗？id=[{IAKBKOCGKEE}] layer=[{OBBICPDEHIK}]");
			}
		}
		else if (ChessDebug.DBGPrintBuff)
		{
			LoggerHelper.Info($"[ChessBuff-WARNING] StcDataLayer 为空，触发失败//id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]");
		}
	}

	private void GCLCCDGFPGD()
	{
		List<int> list = OCNJKDHAFPM();
		CEPLGABIMLC cEPLGABIMLC = DAKIFLNNEFB?.KFNJFGGPNCE?.HFDJAMHIMAA<CEPLGABIMLC>();
		if (cEPLGABIMLC == null)
		{
			return;
		}
		foreach (int item in list)
		{
			if (item > 0)
			{
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff] 触发 Attr-Result // id=[{IAKBKOCGKEE}] layer=[{OBBICPDEHIK}] attrResultId=[{item}] _source=[{FOGGPDJOKBP?.IIHMKDNGOAA.name}]");
				}
				if (!PLCDCDFMLHP.ContainsKey(item))
				{
					PLCDCDFMLHP.set_Item(item, 0);
				}
				PLCDCDFMLHP.get_Item(item)++;
				cEPLGABIMLC.GFFOBFOAPAN(item, FOGGPDJOKBP);
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff] Attr-Result 触发成功 // id=[{IAKBKOCGKEE}] layer=[{OBBICPDEHIK}] attrResultId=[{item}] _source=[{FOGGPDJOKBP?.IIHMKDNGOAA.name}]");
				}
			}
		}
	}

	public static void FODNPEOBFHG()
	{
		CGBKKHODJPI.Clear();
	}

	public void GHFCPOABICD()
	{
		bool aEFJLFDPFBF = AEFJLFDPFBF;
		AEFJLFDPFBF = APNJGHJGDPP > 0;
		if (!aEFJLFDPFBF && AEFJLFDPFBF)
		{
			global::FOPNFGLPHPP<FOBFIBAIDJM>.IMEHFOJFKKB.EABIJJGBEII(this);
		}
		else if (aEFJLFDPFBF && !AEFJLFDPFBF)
		{
			DAJEPJKPIEC();
		}
	}

	public NDFEELKFOCD(int JDIOPLGDMBD, KOLKCGIIHIP EIPIMJNNHOG, MIDCHPOCOAJ IMJEPJKHLDA, int MOOIAKONNFG = 1, bool ENEANMHCBIP = false, uint BNOHMDCHBAM = 0u)
	{
		DAKIFLNNEFB = EIPIMJNNHOG;
		FOGGPDJOKBP = IMJEPJKHLDA;
		BBDOHCJJNOP = BNOHMDCHBAM;
		if (ChessDebug.DBGPrintBuff)
		{
			LoggerHelper.Info($"[ChessBuff] Buff 开始初始化，buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]");
		}
		IAKBKOCGKEE = JDIOPLGDMBD;
		OBBICPDEHIK = 0;
		CFCCPJILAJC = 0;
		OKOKHEIPANO = 0f;
		BFBPFLLFHBC = 0;
		KAEOMMIGDDA = ENEANMHCBIP;
		IECCFKAAPLC.Clear();
		DPKDPBMKCBM.Clear();
		JKBFIAPPDKF = LKPKEOCIFAI.GJNPILPNENE.GetDataById(IAKBKOCGKEE);
		GMMDNDBLHGF dataById = LKPKEOCIFAI.NMOMOPIMNNN.GetDataById(IAKBKOCGKEE);
		IGOBFIMOEFB = new Dictionary<int, KGMEOKPHIPD>(dataById?.BJHIGAPDGBP?.Count ?? 0);
		if (dataById?.BJHIGAPDGBP != null)
		{
			foreach (int item in dataById.BJHIGAPDGBP)
			{
				KGMEOKPHIPD dataById2 = LKPKEOCIFAI.NPFMKLHLCOP.GetDataById(item, ignoreEmpty: true);
				if (dataById2 == null)
				{
					if (ChessDebug.DBGPrintBuff)
					{
						LoggerHelper.Info($"[ChessBuff] BuffLayer数据缺失,buffLayerId=[{item}]");
					}
				}
				else
				{
					IGOBFIMOEFB.Add(dataById2.AKPDMDMOEBL, dataById2);
				}
			}
		}
		for (int i = 0; i < MOOIAKONNFG; i++)
		{
			PCAOGANCGPC(1, PKMOINEKCNC: true);
		}
		FLBDDKFDLPB.Clear();
		string text = DBFKIMHNINJ?.LGAAHFEPEML;
		RepeatedField<int> repeatedField = DBFKIMHNINJ?.AOILIMPLLND;
		if (!MFOJJCADFLK.FNGCCMMKDEK(text) && repeatedField != null)
		{
			string[] array = text.Split('|');
			if (array.Length == repeatedField.Length)
			{
				int num = 0;
				string[] array2 = array;
				for (int j = 0; j < array2.Length; j++)
				{
					string[] array3 = array2[j].Split(',');
					for (int k = 0; k < array3.Length; k++)
					{
						int key = array3[k].BGEHJPHGIKO();
						if (!FLBDDKFDLPB.ContainsKey(key))
						{
							FLBDDKFDLPB.set_Item(key, new List<int>());
						}
						FLBDDKFDLPB.get_Item(key).Add(repeatedField[num]);
					}
					num++;
				}
			}
			else if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-ERROR] <color=#ee0000> StcDataLayer[{DBFKIMHNINJ.IHCHOJFOAAJ}] 的特效时机与特效id组数量没有匹配上，请检查设置 </color>");
			}
		}
		if (ChessDebug.DBGPrintBuff)
		{
			LoggerHelper.Info($"[ChessBuff] Buff 初始化完成，buff id=[{IAKBKOCGKEE}] owner=[{DAKIFLNNEFB.AGFOOEIJDHF.IIHMKDNGOAA.name}] 当前层数={OBBICPDEHIK} dieTime[{IECCFKAAPLC.First?.Value}] LastTime[{LHJFJJAMNIH}]");
		}
		GHFCPOABICD();
		ALKPHMHCNPG(1);
		DAKIFLNNEFB.IGGPAILHDAB(ACKOOLJKGCD.OnBuffChanged);
	}

	public static void JPEFIHEOBJL(int JDIOPLGDMBD)
	{
		if (!CGBKKHODJPI.ContainsKey(JDIOPLGDMBD))
		{
			CGBKKHODJPI.set_Item(JDIOPLGDMBD, 0);
		}
		CGBKKHODJPI.get_Item(JDIOPLGDMBD)++;
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.GlobalAddon, new List<int>
		{
			JDIOPLGDMBD,
			CGBKKHODJPI.get_Item(JDIOPLGDMBD)
		}));
	}

	public void KLLMPBLCMNF()
	{
		foreach (EFEOGLDKDEB.ODPHCBDEBIK item in HNLOGACKEFG)
		{
			DAKIFLNNEFB.HFDJAMHIMAA<EFEOGLDKDEB>()?.OLHFJCKFJBL(item);
		}
		HNLOGACKEFG.Clear();
	}

	public void EDEHHCMDKBJ()
	{
		CIPFLCOEANI.Clear();
		foreach (KeyValuePair<MIDCHPOCOAJ, int> item in DPKDPBMKCBM)
		{
			if (item.Key.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die || item.Key.GKHFIMHFEOP == null)
			{
				CIPFLCOEANI.Add(item.Key);
				continue;
			}
			uint num = 0u;
			if (DAKIFLNNEFB.AGFOOEIJDHF is MIDCHPOCOAJ mIDCHPOCOAJ)
			{
				if (mIDCHPOCOAJ.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die || mIDCHPOCOAJ.GKHFIMHFEOP == null)
				{
					CIPFLCOEANI.Add(item.Key);
					continue;
				}
				num = DLPLGNHPJKE.NDBEAIKIAEE(item.Key.KPPMGLIFBPL, mIDCHPOCOAJ.KPPMGLIFBPL);
			}
			else if (DAKIFLNNEFB.AGFOOEIJDHF is AKJAHNFLLBL aKJAHNFLLBL)
			{
				num = DLPLGNHPJKE.NDBEAIKIAEE(item.Key.KPPMGLIFBPL, aKJAHNFLLBL.JJHIEGJDPCP);
			}
			if (num > IONAFDMJKEA)
			{
				CIPFLCOEANI.Add(item.Key);
			}
		}
		foreach (MIDCHPOCOAJ item2 in CIPFLCOEANI)
		{
			BGIAKABKKGO(item2);
		}
	}

	public void FKBEHNIDJED()
	{
		DAJEPJKPIEC();
		int num = 0;
		while (OBBICPDEHIK > 0 && num++ < 30)
		{
			MAJGKFIAEMH();
		}
		if (num >= 30)
		{
			LoggerHelper.Error("[ChessBuff] Dispose 削减层数时死循环");
		}
		KLLMPBLCMNF();
		ALKPHMHCNPG(4);
		DAKIFLNNEFB.IGGPAILHDAB(ACKOOLJKGCD.OnBuffChanged);
		LABLCIOKMGB(IAKBKOCGKEE);
	}

	private void ALKPHMHCNPG(int KABNCFELFCB)
	{
		if (!FLBDDKFDLPB.TryGetValue(KABNCFELFCB, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			EFEOGLDKDEB.ODPHCBDEBIK oDPHCBDEBIK = DAKIFLNNEFB.HFDJAMHIMAA<EFEOGLDKDEB>()?.GBHAOOAIMGA(item);
			if (KABNCFELFCB != 4 && oDPHCBDEBIK != null)
			{
				HNLOGACKEFG.Add(oDPHCBDEBIK);
			}
		}
	}

	private void AGPHAGNJMDH()
	{
		CFCCPJILAJC = 0;
		OKOKHEIPANO = 0f;
	}

	public static void LABLCIOKMGB(int JDIOPLGDMBD)
	{
		if (CGBKKHODJPI.ContainsKey(JDIOPLGDMBD) && CGBKKHODJPI.get_Item(JDIOPLGDMBD) > 0)
		{
			CGBKKHODJPI.get_Item(JDIOPLGDMBD)--;
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.GlobalAddon, new List<int>
			{
				JDIOPLGDMBD,
				CGBKKHODJPI.get_Item(JDIOPLGDMBD)
			}));
		}
	}

	public void KBAPPLMJGEM(int INBEPFFJIJG = 1)
	{
		BFBPFLLFHBC += INBEPFFJIJG;
	}

	private void MBNHENFIIBK()
	{
		List<int> list = OCNJKDHAFPM();
		CEPLGABIMLC cEPLGABIMLC = DAKIFLNNEFB?.KFNJFGGPNCE?.HFDJAMHIMAA<CEPLGABIMLC>();
		if (cEPLGABIMLC == null)
		{
			return;
		}
		foreach (int item in list)
		{
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff] 消除 Attr-Result // id=[{IAKBKOCGKEE}] layer=[{OBBICPDEHIK}] attrResultId=[{item}] _source=[{FOGGPDJOKBP?.IIHMKDNGOAA.name}]");
			}
			if (PLCDCDFMLHP.TryGetValue(item, out var value))
			{
				for (int i = 0; i < value; i++)
				{
					cEPLGABIMLC.LNOECHGIPDM(item);
				}
				PLCDCDFMLHP.Remove(item);
			}
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff] Attr-Result 消除完成 // id=[{IAKBKOCGKEE}] layer=[{OBBICPDEHIK}] attrResultId=[{item}] _source=[{FOGGPDJOKBP?.IIHMKDNGOAA.name}]");
			}
		}
	}

	public static int JMLHOOGPOFB(int JDIOPLGDMBD)
	{
		if (!CGBKKHODJPI.TryGetValue(JDIOPLGDMBD, out var value))
		{
			return 0;
		}
		return value;
	}

	public void MAJGKFIAEMH(int INBEPFFJIJG = 1, bool GKNNIMNMJOG = false)
	{
		if (INBEPFFJIJG <= 0)
		{
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-WARNING] 错误的num数值=[{INBEPFFJIJG}], 不能削减一个非正数数值");
			}
			return;
		}
		if (ChessDebug.DBGPrintBuff)
		{
			LoggerHelper.Info($"[ChessBuff] Buff 层数开始消亡，buff id=[{IAKBKOCGKEE}] owner=[{DAKIFLNNEFB.AGFOOEIJDHF.IIHMKDNGOAA.name}], 当前层数={OBBICPDEHIK}");
		}
		if (!GKNNIMNMJOG)
		{
			MBNHENFIIBK();
		}
		int num = 0;
		switch ((PINICFKFGME)JKBFIAPPDKF.NLANGODLLBN)
		{
		case PINICFKFGME.Singleton:
			num = OBBICPDEHIK;
			if (num > 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.DisposeLayer, null, new List<object> { GIHKAGKCKEL, IAKBKOCGKEE }));
			}
			OBBICPDEHIK = 0;
			break;
		case PINICFKFGME.MultiWithRefreshTime:
			num = Math.Min(OBBICPDEHIK, INBEPFFJIJG);
			if (num > 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.DisposeLayer, null, new List<object> { GIHKAGKCKEL, IAKBKOCGKEE }));
			}
			OBBICPDEHIK -= num;
			break;
		case PINICFKFGME.MultiUnique:
		{
			num = Math.Min(OBBICPDEHIK, INBEPFFJIJG);
			if (num > 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.DisposeLayer, null, new List<object> { GIHKAGKCKEL, IAKBKOCGKEE }));
			}
			OBBICPDEHIK -= num;
			for (int i = 0; i < num; i++)
			{
				IECCFKAAPLC.RemoveFirst();
			}
			break;
		}
		default:
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-WARNING] 未处理的叠加类型type=[{JKBFIAPPDKF.NLANGODLLBN}]//BuffId=[{IAKBKOCGKEE}]");
			}
			break;
		}
		if (!GKNNIMNMJOG)
		{
			GCLCCDGFPGD();
			GHFCPOABICD();
		}
		if (num > 0)
		{
			DAKIFLNNEFB.IGGPAILHDAB(ACKOOLJKGCD.OnBuffChanged);
		}
		if (ChessDebug.DBGPrintBuff)
		{
			LoggerHelper.Info($"[ChessBuff] Buff 层数消亡结束，buff id=[{IAKBKOCGKEE}] owner=[{DAKIFLNNEFB.AGFOOEIJDHF.IIHMKDNGOAA.name}], 当前层数={OBBICPDEHIK}, 此次消亡变化层数={num}");
		}
	}

	public void PCAOGANCGPC(int INBEPFFJIJG = 1, bool PKMOINEKCNC = false)
	{
		if (INBEPFFJIJG <= 0)
		{
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-WARNING] 错误的num数值=[{INBEPFFJIJG}], 此接口仅用于增加Layer,消除请用 DisposeLayer");
			}
			return;
		}
		if (!PKMOINEKCNC && !EPJLJEHHCFI)
		{
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-WARNING] 尝试给一个正在消亡的buff增加层数, buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]");
			}
			return;
		}
		int num = (int)DLPLGNHPJKE.OBMBLPHCNOB(DAKIFLNNEFB.AGFOOEIJDHF as MIDCHPOCOAJ, null, JKBFIAPPDKF.AKPDMDMOEBL);
		float num2 = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK;
		MBNHENFIIBK();
		int oBBICPDEHIK = OBBICPDEHIK;
		if (ChessDebug.DBGPrintBuff)
		{
			LoggerHelper.Info($"[ChessBuff] Buff 尝试叠层，buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]");
		}
		switch ((PINICFKFGME)JKBFIAPPDKF.NLANGODLLBN)
		{
		case PINICFKFGME.Singleton:
			if (PKMOINEKCNC)
			{
				OBBICPDEHIK = 1;
				IECCFKAAPLC.AddLast(num2 + LHJFJJAMNIH);
				AGPHAGNJMDH();
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff] |--叠层成功，buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]，当前层数={OBBICPDEHIK}//最大层数={num} curTime[{num2}] LastTime[{LHJFJJAMNIH}]");
				}
			}
			else if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff] 单层类buff：此类 buff 不能叠层，buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]");
			}
			break;
		case PINICFKFGME.MultiWithRefreshTime:
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff] 叠层刷新时间类buff：buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]，当前层数={OBBICPDEHIK}//最大层数={num}");
			}
			if (OBBICPDEHIK < num)
			{
				OBBICPDEHIK = Math.Min(OBBICPDEHIK + INBEPFFJIJG, num);
				if (PKMOINEKCNC)
				{
					IECCFKAAPLC.AddLast(num2 + LHJFJJAMNIH);
				}
				else
				{
					IECCFKAAPLC.Last.Value = num2 + LHJFJJAMNIH;
				}
				AGPHAGNJMDH();
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff] |--叠层成功，buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]，当前层数={OBBICPDEHIK}//最大层数={num} curTime[{num2}] LastTime[{LHJFJJAMNIH}]");
				}
			}
			else
			{
				MAJGKFIAEMH(INBEPFFJIJG, GKNNIMNMJOG: true);
				OBBICPDEHIK = Math.Min(OBBICPDEHIK + INBEPFFJIJG, num);
				IECCFKAAPLC.Last.Value = num2 + LHJFJJAMNIH;
				AGPHAGNJMDH();
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff] |--达到最大层数，刷新时间，buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]，当前层数={OBBICPDEHIK}//最大层数={num}");
				}
			}
			break;
		case PINICFKFGME.MultiUnique:
		{
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff] 各层独立计算时间类buff：buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]，当前层数={OBBICPDEHIK}//最大层数={num}");
			}
			if (OBBICPDEHIK + INBEPFFJIJG <= num)
			{
				OBBICPDEHIK += INBEPFFJIJG;
				for (int i = 0; i < INBEPFFJIJG; i++)
				{
					IECCFKAAPLC.AddLast(num2 + LHJFJJAMNIH);
				}
				AGPHAGNJMDH();
				if (ChessDebug.DBGPrintBuff)
				{
					LoggerHelper.Info($"[ChessBuff] |--叠层成功，buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]，当前层数={OBBICPDEHIK}//最大层数={num} curTime[{num2}] LastTime[{LHJFJJAMNIH}]");
				}
				break;
			}
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff] |--达到最大层数，开始置换最早buff,num=[{INBEPFFJIJG}],buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]，当前层数={OBBICPDEHIK}//最大层数={num}");
			}
			int num3 = OBBICPDEHIK + INBEPFFJIJG - num;
			int num4 = num - OBBICPDEHIK;
			OBBICPDEHIK = num;
			for (int j = 0; j < num4; j++)
			{
				IECCFKAAPLC.AddLast(num2 + LHJFJJAMNIH);
			}
			MAJGKFIAEMH(num3, GKNNIMNMJOG: true);
			OBBICPDEHIK = num;
			for (int k = 0; k < num3; k++)
			{
				IECCFKAAPLC.AddLast(num2 + LHJFJJAMNIH);
			}
			AGPHAGNJMDH();
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff] |--叠层成功，buff id=[{IAKBKOCGKEE}] ownerId=[{DAKIFLNNEFB.AGFOOEIJDHF.OKNPJEMAEGG}]，当前层数={OBBICPDEHIK}//最大层数={num} curTime[{num2}] LastTime[{LHJFJJAMNIH}]");
			}
			break;
		}
		default:
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-WARNING] 未处理的叠加类型type=[{JKBFIAPPDKF.NLANGODLLBN}]//BuffId=[{IAKBKOCGKEE}]");
			}
			break;
		}
		GHFCPOABICD();
		GCLCCDGFPGD();
		if (!PKMOINEKCNC)
		{
			ALKPHMHCNPG(2);
		}
		if (oBBICPDEHIK < OBBICPDEHIK)
		{
			DAKIFLNNEFB.IGGPAILHDAB(ACKOOLJKGCD.OnBuffChanged);
			DAKIFLNNEFB.KNDBDCBBPOH(0, new FDCMMMEJFPM(ICNBOCJADDK.Acquire, new List<int> { IAKBKOCGKEE }));
			DAKIFLNNEFB.KNDBDCBBPOH(15, new FDCMMMEJFPM(ICNBOCJADDK.OnEnterAttrInterval));
		}
		if (!PKMOINEKCNC)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.GlobalBuffLayerChanged, new List<int> { IAKBKOCGKEE, OBBICPDEHIK }));
		}
	}

	private HashSet<LDFCDLCBJGF> HPHDMAHFDOP()
	{
		return new HashSet<LDFCDLCBJGF>
		{
			LDFCDLCBJGF.Skill,
			KAEOMMIGDDA ? LDFCDLCBJGF.Active : LDFCDLCBJGF.Passive
		};
	}

	public void OJEJFKGGMHC(MIDCHPOCOAJ IEELGIJIDAL)
	{
		if (!DPKDPBMKCBM.ContainsKey(IEELGIJIDAL) && (HGFGAIIGHIA == 99 || DPKDPBMKCBM.Count < HGFGAIIGHIA) && !((KAOIJNKPIEC == 1) ^ DLPLGNHPJKE.HBHPMJLBJMM(FOGGPDJOKBP, IEELGIJIDAL)))
		{
			IEELGIJIDAL.HFDJAMHIMAA<KOLKCGIIHIP>().MGENFCLAJHM(APNJGHJGDPP, FOGGPDJOKBP);
			DPKDPBMKCBM.Add(IEELGIJIDAL, APNJGHJGDPP);
		}
	}

	public void DAJEPJKPIEC()
	{
		foreach (KeyValuePair<MIDCHPOCOAJ, int> item in DPKDPBMKCBM)
		{
			item.Key?.HFDJAMHIMAA<KOLKCGIIHIP>()?.PBGBGPNEIGL(item.Value);
		}
		DPKDPBMKCBM.Clear();
		global::FOPNFGLPHPP<FOBFIBAIDJM>.IMEHFOJFKKB.DNJIGNFDDMK(this);
	}

	private List<int> OCNJKDHAFPM()
	{
		List<int> list = new List<int>();
		if (OBBICPDEHIK == 0)
		{
			return list;
		}
		if (DBFKIMHNINJ?.JOAGHNNAEOK != null)
		{
			foreach (int item in DBFKIMHNINJ.JOAGHNNAEOK)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void BGIAKABKKGO(MIDCHPOCOAJ IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null && DPKDPBMKCBM.ContainsKey(IEELGIJIDAL))
		{
			IEELGIJIDAL.HFDJAMHIMAA<KOLKCGIIHIP>()?.PBGBGPNEIGL(DPKDPBMKCBM.get_Item(IEELGIJIDAL));
			DPKDPBMKCBM.Remove(IEELGIJIDAL);
		}
	}

	public void HIKBLMGNBEH()
	{
		MBNHENFIIBK();
		GCLCCDGFPGD();
	}
}
