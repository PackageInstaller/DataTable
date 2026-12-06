using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class FOPPEEBGHKL : Singleton<FOPPEEBGHKL>
{
	[CompilerGenerated]
	private sealed class KIBCAADLBGG
	{
		public MHFIKIPKGJJ info;

		internal bool CBNCHOONHGL(MHFIKIPKGJJ q)
		{
			return q.BJJDGJBHGNC == info.BJJDGJBHGNC;
		}

		public KIBCAADLBGG()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class KLPGHBBFMOG
	{
		public uint questId;

		public KLPGHBBFMOG()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool ONNEDPHLIPC(MHFIKIPKGJJ q)
		{
			return q.BJJDGJBHGNC == questId;
		}
	}

	[CompilerGenerated]
	private sealed class PNOPCPHGHFJ
	{
		public List<uint> hasCatalogueIdList;

		internal bool PODIIHIEOEC(uint d)
		{
			return hasCatalogueIdList.Contains(d);
		}

		public PNOPCPHGHFJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public static readonly string MABEHABHPGH = "GunQuestNewPointKey_";

	public static readonly string KPCHEEDFMFM = "Assets/_UI/UIRes/Atlas/ES/Outside/Img_ESOutside_Atlas_Num";

	public static readonly string[] OPMDDKKIPGA = new string[10]
	{
		KPCHEEDFMFM + "0.png",
		KPCHEEDFMFM + "1.png",
		KPCHEEDFMFM + "2.png",
		KPCHEEDFMFM + "3.png",
		KPCHEEDFMFM + "4.png",
		KPCHEEDFMFM + "5.png",
		KPCHEEDFMFM + "6.png",
		KPCHEEDFMFM + "7.png",
		KPCHEEDFMFM + "8.png",
		KPCHEEDFMFM + "9.png"
	};

	private readonly HashSet<uint> EKELINKDEPG = new HashSet<uint>();

	private List<JKFIBNPHCOI> ADAAKMAHCAF;

	[CompilerGenerated]
	private List<MHFIKIPKGJJ> CANGLHNOGON__BackingField = new List<MHFIKIPKGJJ>();

	private readonly Dictionary<uint, MHFIKIPKGJJ> GPCCKEMHBLH = new Dictionary<uint, MHFIKIPKGJJ>();

	[CompilerGenerated]
	private List<GDFEHAAFFIP> HDAIOKKGLKG__BackingField = new List<GDFEHAAFFIP>();

	private readonly Dictionary<uint, GDFEHAAFFIP> NHKMHMDNKGE = new Dictionary<uint, GDFEHAAFFIP>();

	public const string JGCAHNDNPEB = "ESHandbookInternalRedRoot/ESHandbook_Quest_Root/MainQuest";

	public const string JFDBIJNDKHO = "ESHandbookInternalRedRoot/ESHandbook_Quest_Root/SideQuest";

	private const string JJGKABBPJFM = "ESHandbookQuest";

	public List<JKFIBNPHCOI> CFFMNHGFLJH
	{
		get
		{
			if (ADAAKMAHCAF == null)
			{
				LKPKEOCIFAI.OLKLEPGMKIP.ForcePreLoadAll();
				ADAAKMAHCAF = LKPKEOCIFAI.OLKLEPGMKIP.GetList();
				ADAAKMAHCAF = ADAAKMAHCAF.OrderBy((JKFIBNPHCOI o) => o.HDLBLNMJEIF).ToList();
			}
			return ADAAKMAHCAF;
		}
	}

	public List<MHFIKIPKGJJ> KOABBIJMCAC
	{
		[CompilerGenerated]
		get
		{
			return CANGLHNOGON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CANGLHNOGON__BackingField = value;
		}
	}

	public List<GDFEHAAFFIP> DNEILMGMDOH
	{
		[CompilerGenerated]
		get
		{
			return HDAIOKKGLKG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HDAIOKKGLKG__BackingField = value;
		}
	}

	public bool DEPCJMAMHPN(uint IHCHOJFOAAJ)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(MABEHABHPGH + IHCHOJFOAAJ, 0) == 0;
	}

	public GDFEHAAFFIP LIKDBGDOEIO(uint IHCHOJFOAAJ)
	{
		NHKMHMDNKGE.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	public void LBIDHCKCPPB()
	{
		LKPKEOCIFAI.KFBBFBOLJJE.ForcePreLoadAll();
		foreach (AKHBHEAOCBC item in LKPKEOCIFAI.KFBBFBOLJJE.GetList())
		{
			if (ONFNJBPPOMK(item.IHCHOJFOAAJ))
			{
				JFHCOEFDHOO(item.IHCHOJFOAAJ);
			}
		}
	}

	public void OLOJEJJCJHG(uint IHCHOJFOAAJ)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(MABEHABHPGH + IHCHOJFOAAJ, 1);
	}

	private void AMCGFFHNCLJ(HJGDFFEPLIG JBMFNALODFH)
	{
		EKELINKDEPG.Add(JBMFNALODFH.BJJDGJBHGNC);
		FLDIIMDLGFO(JBMFNALODFH.BJJDGJBHGNC);
		KJBBPCJNGIL(JBMFNALODFH.BJJDGJBHGNC);
		ICIPPGILMKC();
		BMBDOKBHLEG();
	}

	private void GHCBGHLLNIB(KAGDFKLAEAK IHIJNGMLPPK)
	{
		foreach (uint item in IHIJNGMLPPK.KFADGNCMBGM.CFDANMGIOGE)
		{
			EKELINKDEPG.Add(item);
			FLDIIMDLGFO(item);
			KJBBPCJNGIL(item);
		}
		ICIPPGILMKC();
		BMBDOKBHLEG();
	}

	public void FEHIECMDNFM(uint JIIPEPEMJPO, uint MDGKPNMCALN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PNAOLOENKFB pNAOLOENKFB = new PNAOLOENKFB();
		pNAOLOENKFB.BJJDGJBHGNC = JIIPEPEMJPO;
		pNAOLOENKFB.AEBGIGLHENM = MDGKPNMCALN;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pNAOLOENKFB, JJKNCOLEFOO);
	}

	public List<DONAABFPGAM> FDPDMNHLJDO()
	{
		LKPKEOCIFAI.PDCMCHABAIA.ForcePreLoadAll();
		return LKPKEOCIFAI.PDCMCHABAIA.GetList();
	}

	public string OICKMEMHBCP(uint DHIALHLNLFH, uint JBNLGMDCFFI, uint IHCHOJFOAAJ)
	{
		return string.Format("{0}/map_{1}/chapter_{2}/{3}", "ESHandbookInternalRedRoot/ESHandbook_Quest_Root/MainQuest", DHIALHLNLFH, JBNLGMDCFFI, IHCHOJFOAAJ);
	}

	private void LCNKFCLIEPO(DGCLLOMMHCN DMIPNMCOHFF)
	{
		if (DMIPNMCOHFF.BKBOJJGDJMC != null)
		{
			EKELINKDEPG.Clear();
			EKELINKDEPG.UnionWith(DMIPNMCOHFF.BKBOJJGDJMC.IPGIMOAEKGF);
			FGLOBEIPNCB(DMIPNMCOHFF.BKBOJJGDJMC.BKBOJJGDJMC);
		}
		else
		{
			EKELINKDEPG.Clear();
			FGLOBEIPNCB(null);
		}
		ICIPPGILMKC();
		BMBDOKBHLEG();
	}

	public void JBCGHECNOJH(List<uint> BNNFDFJMDGK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BLEMFPDEHBM bLEMFPDEHBM = new BLEMFPDEHBM();
		bLEMFPDEHBM.CFDANMGIOGE.AddRange(BNNFDFJMDGK);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bLEMFPDEHBM, JJKNCOLEFOO);
	}

	private int DEKLMBDCDNE(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint iHCHOJFOAAJ = (uint)CBJNHMPKKCN.LCHDHKPOFMB;
		GDFEHAAFFIP gDFEHAAFFIP = Singleton<FOPPEEBGHKL>.Instance.LIKDBGDOEIO(iHCHOJFOAAJ);
		if (gDFEHAAFFIP == null)
		{
			return 0;
		}
		if (gDFEHAAFFIP.GJHJEKPILND() && gDFEHAAFFIP.HNOBDDMAMNP.MLBONCLPFGJ == 1)
		{
			return 1;
		}
		if (gDFEHAAFFIP.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit && gDFEHAAFFIP.HNOBDDMAMNP.HHMAEAELOEM == 1)
		{
			return 1;
		}
		if (gDFEHAAFFIP.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.InProgress && gDFEHAAFFIP.HNOBDDMAMNP.HHMAEAELOEM == 1)
		{
			bool flag = true;
			foreach (HGMFEIEDOKA item in gDFEHAAFFIP.LJAGHNDEDCH)
			{
				if (item.HNOBDDMAMNP.PBIPMMHIDBI == 0 && !item.ANCLLGMIGPE())
				{
					flag = false;
				}
				if (item.NLCEOGLCJCH == MKHGICGKFKH.EsTargetItemSubmit && !item.ANCLLGMIGPE())
				{
					OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.AAPHKFHNEPB.BGHNGDJOPPC[0]);
					if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(oIJFLKHENML.IHCHOJFOAAJ, 0L) >= item.AAPHKFHNEPB.CCFNJIAIHMB)
					{
						return 1;
					}
				}
			}
			if (flag)
			{
				int num = int.MaxValue;
				foreach (HGMFEIEDOKA item2 in gDFEHAAFFIP.BFANOJMOAPK)
				{
					if (item2.MLCNICPDMMA > num)
					{
						break;
					}
					if (item2.NLCEOGLCJCH == MKHGICGKFKH.EsTargetItemSubmit && !item2.ANCLLGMIGPE())
					{
						OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(item2.AAPHKFHNEPB.BGHNGDJOPPC[0]);
						if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(oIJFLKHENML2.IHCHOJFOAAJ, 0L) >= item2.AAPHKFHNEPB.CCFNJIAIHMB)
						{
							return 1;
						}
					}
					if (item2.HNOBDDMAMNP.PBIPMMHIDBI == 0 && !item2.ANCLLGMIGPE())
					{
						num = item2.MLCNICPDMMA;
					}
				}
			}
			return 0;
		}
		return 0;
	}

	public bool KFGMBMKHECJ(uint IHCHOJFOAAJ)
	{
		FFBBIJDNCNP dataById = LKPKEOCIFAI.GOKEGKGDPKA.GetDataById(IHCHOJFOAAJ);
		bool result = true;
		if (ONFNJBPPOMK(dataById.BJJDGJBHGNC))
		{
			return true;
		}
		foreach (uint item in dataById.NAODINOFJIK)
		{
			if (!ONFNJBPPOMK(item))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public string PENFGMMNIMD(uint IHCHOJFOAAJ)
	{
		return string.Format("{0}/{1}", "ESHandbookInternalRedRoot/ESHandbook_Quest_Root/SideQuest", IHCHOJFOAAJ);
	}

	public GJGMEGAKADF EEPOKEANKCB(uint DHIALHLNLFH, uint JBNLGMDCFFI)
	{
		foreach (uint item in LKPKEOCIFAI.GABPODJBDJE.GetDataById(DHIALHLNLFH).BJHIGAPDGBP)
		{
			GJGMEGAKADF dataById = LKPKEOCIFAI.NFFBJIFNKEP.GetDataById(item);
			if (JBNLGMDCFFI == dataById.DDEBGGPJONC)
			{
				return dataById;
			}
		}
		return null;
	}

	public List<FFBBIJDNCNP> NNIMKKEFOCP()
	{
		List<FFBBIJDNCNP> list = new List<FFBBIJDNCNP>();
		LKPKEOCIFAI.GOKEGKGDPKA.ForcePreLoadAll();
		foreach (FFBBIJDNCNP item in LKPKEOCIFAI.GOKEGKGDPKA.GetList())
		{
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= item.GMLFOLFOMEC)
			{
				list.Add(item);
			}
		}
		return list.OrderBy((FFBBIJDNCNP o) => o.EPNNPHEFEIH).ToList();
	}

	public List<GDFEHAAFFIP> BABKHLKLPIA()
	{
		List<GDFEHAAFFIP> list = new List<GDFEHAAFFIP>();
		LKPKEOCIFAI.KFBBFBOLJJE.ForcePreLoadAll();
		foreach (AKHBHEAOCBC item2 in LKPKEOCIFAI.KFBBFBOLJJE.GetList())
		{
			if (ONFNJBPPOMK(item2.IHCHOJFOAAJ))
			{
				GDFEHAAFFIP item = new GDFEHAAFFIP(LKPKEOCIFAI.KJPEADEJLAH.GetDataById(item2.IHCHOJFOAAJ).IHCHOJFOAAJ);
				list.Add(item);
			}
		}
		return list.OrderBy((GDFEHAAFFIP d) => LKPKEOCIFAI.KFBBFBOLJJE.GetDataById(d.BJHIGAPDGBP).JPFCMHEDDEJ).ToList();
	}

	private void JIPOCMKOFAC(IGHDFGLDKBA JBMFNALODFH)
	{
		foreach (MHFIKIPKGJJ item in JBMFNALODFH.ACKBJCHJADL)
		{
			if (LMGPIMEHPBB(item.BJJDGJBHGNC))
			{
				CDAHDDJALBI(item);
				KJBBPCJNGIL(item.BJJDGJBHGNC);
			}
		}
		BMBDOKBHLEG();
	}

	public bool OMBNAEHHAJN(uint JIIPEPEMJPO, out MHFIKIPKGJJ CBJNHMPKKCN)
	{
		return GPCCKEMHBLH.TryGetValue(JIIPEPEMJPO, out CBJNHMPKKCN);
	}

	private void BMBDOKBHLEG()
	{
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestStoryTab");
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestWeeklyTab");
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESHandbookInternalRedRoot/ESHandbook_Quest_Root");
		Singleton<MessageSystemEx>.Instance.SendMessage(GKOJEFOGDGD.OnQuestUpdate, null, null);
	}

	private int MCCOFJEAKLA(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint jIIPEPEMJPO = (uint)CBJNHMPKKCN.LCHDHKPOFMB;
		bool flag = ONFNJBPPOMK(jIIPEPEMJPO);
		bool flag2 = FIMGIMAJIDD(jIIPEPEMJPO);
		if (flag)
		{
			if (!flag2)
			{
				return 1;
			}
			return 0;
		}
		return 0;
	}

	public void BJIDIKFBHHG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.AAKHFCJBCFP(KOPMICJCOBG.Darkov))
		{
			LEJLFJACKNM dKMPBDOFJNA = new LEJLFJACKNM();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
		JJKNCOLEFOO?.Invoke(-1000002);
	}

	private void KJBBPCJNGIL(uint JIIPEPEMJPO)
	{
		HADMJIALLOH dataById = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(JIIPEPEMJPO);
		if (dataById != null && dataById.MLBONCLPFGJ == 1 && NHKMHMDNKGE.TryGetValue(JIIPEPEMJPO, out var value))
		{
			value.JLECCHDJNKL();
		}
	}

	public void MEGDLAAOIAC(uint ICLIEMBNOEI, MHFIKIPKGJJ IIIIEPOLHFC)
	{
		FLDIIMDLGFO(ICLIEMBNOEI);
		CDAHDDJALBI(IIIIEPOLHFC);
		ICIPPGILMKC();
	}

	private void FLDIIMDLGFO(uint JIIPEPEMJPO)
	{
		KLPGHBBFMOG CS_0024_003C_003E8__locals3 = new KLPGHBBFMOG();
		CS_0024_003C_003E8__locals3.questId = JIIPEPEMJPO;
		if (GPCCKEMHBLH.Remove(CS_0024_003C_003E8__locals3.questId))
		{
			KOABBIJMCAC.RemoveAll((MHFIKIPKGJJ q) => q.BJJDGJBHGNC == CS_0024_003C_003E8__locals3.questId);
		}
	}

	private void ICIPPGILMKC()
	{
		FJEBPJMGMCK("OutsideQuestList.Clear");
		DNEILMGMDOH.Clear();
		NHKMHMDNKGE.Clear();
		LKPKEOCIFAI.KJPEADEJLAH.ForcePreLoadAll();
		foreach (HADMJIALLOH item in LKPKEOCIFAI.KJPEADEJLAH.GetList())
		{
			if (item.AELBMEJBFEB != 1 && (item.PAPJDGEPNMB == 1 || item.PAPJDGEPNMB == 2 || item.PAPJDGEPNMB == 3))
			{
				GDFEHAAFFIP gDFEHAAFFIP = new GDFEHAAFFIP(item.IHCHOJFOAAJ);
				DNEILMGMDOH.Add(gDFEHAAFFIP);
				NHKMHMDNKGE.set_Item(gDFEHAAFFIP.BJJDGJBHGNC, gDFEHAAFFIP);
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(DIMDDAKHCEB.AFPGKDHOLML(item.BJHIGAPDGBP), DEKLMBDCDNE, 0u, BPKBEEDKILM: false, item.BJHIGAPDGBP);
			}
		}
		DNEILMGMDOH = DNEILMGMDOH.OrderBy((GDFEHAAFFIP q) => q.BJJDGJBHGNC).ToList();
	}

	public void LHNNGAJCGKE(uint JIIPEPEMJPO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AHIBMHPAAGO aHIBMHPAAGO = new AHIBMHPAAGO();
		aHIBMHPAAGO.BJJDGJBHGNC = JIIPEPEMJPO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aHIBMHPAAGO, JJKNCOLEFOO);
	}

	private void NOAHLCKNLGJ(FOELINPBIKK JBMFNALODFH)
	{
		CDAHDDJALBI(JBMFNALODFH.ACKBJCHJADL);
		KJBBPCJNGIL(JBMFNALODFH.ACKBJCHJADL.BJJDGJBHGNC);
		BMBDOKBHLEG();
	}

	public bool LDMPMEBIOGJ(uint IHCHOJFOAAJ)
	{
		FFBBIJDNCNP dataById = LKPKEOCIFAI.GOKEGKGDPKA.GetDataById(IHCHOJFOAAJ);
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.AONOBFFFPFK;
	}

	public void LMLCEHKLHEL(uint JIIPEPEMJPO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GCDKGDJINKH gCDKGDJINKH = new GCDKGDJINKH();
		gCDKGDJINKH.BJJDGJBHGNC = JIIPEPEMJPO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gCDKGDJINKH, JJKNCOLEFOO);
	}

	private void CDAHDDJALBI(MHFIKIPKGJJ CBJNHMPKKCN)
	{
		KIBCAADLBGG CS_0024_003C_003E8__locals7 = new KIBCAADLBGG();
		CS_0024_003C_003E8__locals7.info = CBJNHMPKKCN;
		if (GPCCKEMHBLH.ContainsKey(CS_0024_003C_003E8__locals7.info.BJJDGJBHGNC))
		{
			KOABBIJMCAC.set_Item(KOABBIJMCAC.FindIndex((MHFIKIPKGJJ q) => q.BJJDGJBHGNC == CS_0024_003C_003E8__locals7.info.BJJDGJBHGNC), CS_0024_003C_003E8__locals7.info);
		}
		else
		{
			KOABBIJMCAC.Add(CS_0024_003C_003E8__locals7.info);
		}
		GPCCKEMHBLH.set_Item(CS_0024_003C_003E8__locals7.info.BJJDGJBHGNC, CS_0024_003C_003E8__locals7.info);
	}

	public void JFHCOEFDHOO(uint JIIPEPEMJPO)
	{
		if (ONFNJBPPOMK(JIIPEPEMJPO))
		{
			PGCDLFJOLEL.HOFNHGOGACB(string.Format("{0}{1}", "ESHandbookQuest", JIIPEPEMJPO), true);
			Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESHandbookInternalRedRoot/ESHandbook_Quest_Root");
		}
	}

	public static void FJEBPJMGMCK(string EFBNCCHMFCE)
	{
		LoggerHelper.Info("[NetCmdESQuestData] " + EFBNCCHMFCE);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DGCLLOMMHCN>(AFKDMDMGOAJ.MsgScDarkovGetQuests, LCNKFCLIEPO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FOELINPBIKK>(AFKDMDMGOAJ.MsgScDarkovReceiveQuest, NOAHLCKNLGJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IGHDFGLDKBA>(AFKDMDMGOAJ.MsgScDarkovUpdateQuest, JIPOCMKOFAC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HJGDFFEPLIG>(AFKDMDMGOAJ.MsgScDarkovFinishQuest, AMCGFFHNCLJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KAGDFKLAEAK>(AFKDMDMGOAJ.MsgScDarkovFinishQuests, GHCBGHLLNIB);
	}

	private void FGLOBEIPNCB(IEnumerable<MHFIKIPKGJJ> PEIEIOMAKFM)
	{
		KOABBIJMCAC.Clear();
		GPCCKEMHBLH.Clear();
		if (PEIEIOMAKFM == null)
		{
			return;
		}
		foreach (MHFIKIPKGJJ item in PEIEIOMAKFM)
		{
			CDAHDDJALBI(item);
		}
	}

	public void KKJPBBOMBKO()
	{
		LKPKEOCIFAI.OEMBCBFOLNP.ForcePreLoadAll();
		foreach (AFPAFNDDPKD item in LKPKEOCIFAI.OEMBCBFOLNP.GetList())
		{
			if (ONFNJBPPOMK(item.IHCHOJFOAAJ))
			{
				JFHCOEFDHOO(item.IHCHOJFOAAJ);
			}
		}
	}

	private void FFPLHBKIIFI()
	{
		LKPKEOCIFAI.OEMBCBFOLNP.ForcePreLoadAll();
		foreach (AFPAFNDDPKD item in LKPKEOCIFAI.OEMBCBFOLNP.GetList())
		{
			string jOKMLKMJMFD = OICKMEMHBCP(item.PGBOJOIBNEE, item.DDEBGGPJONC, item.IHCHOJFOAAJ);
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, MCCOFJEAKLA, 0u, BPKBEEDKILM: false, item.IHCHOJFOAAJ);
		}
		LKPKEOCIFAI.KFBBFBOLJJE.ForcePreLoadAll();
		foreach (AKHBHEAOCBC item2 in LKPKEOCIFAI.KFBBFBOLJJE.GetList())
		{
			string jOKMLKMJMFD2 = PENFGMMNIMD(item2.IHCHOJFOAAJ);
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD2, MCCOFJEAKLA, 0u, BPKBEEDKILM: false, item2.IHCHOJFOAAJ);
		}
	}

	public void GJMCPFPGJDC()
	{
		FFPLHBKIIFI();
	}

	public bool ONFNJBPPOMK(uint JIIPEPEMJPO)
	{
		if (EKELINKDEPG.Contains(JIIPEPEMJPO))
		{
			return true;
		}
		return false;
	}

	private bool FIMGIMAJIDD(uint JIIPEPEMJPO)
	{
		return PGCDLFJOLEL.HMJGALHBBFB(string.Format("{0}{1}", "ESHandbookQuest", JIIPEPEMJPO));
	}

	public bool EKJPJDCKMHK(uint JIIPEPEMJPO)
	{
		PNOPCPHGHFJ CS_0024_003C_003E8__locals3 = new PNOPCPHGHFJ();
		AFPAFNDDPKD dataById = LKPKEOCIFAI.OEMBCBFOLNP.GetDataById(JIIPEPEMJPO);
		AFGNBJBMHEN dataById2 = LKPKEOCIFAI.NFLCCMAJPIC.GetDataById(dataById.PGBOJOIBNEE);
		CS_0024_003C_003E8__locals3.hasCatalogueIdList = new List<uint>();
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			AFPAFNDDPKD dataById3 = LKPKEOCIFAI.OEMBCBFOLNP.GetDataById(item);
			if (dataById3.DDEBGGPJONC == dataById.DDEBGGPJONC)
			{
				CS_0024_003C_003E8__locals3.hasCatalogueIdList.Add(dataById3.IHCHOJFOAAJ);
			}
		}
		if (EKELINKDEPG.Any((uint d) => CS_0024_003C_003E8__locals3.hasCatalogueIdList.Contains(d)))
		{
			return true;
		}
		return false;
	}

	public void HIEEPMPIBJD()
	{
		EKELINKDEPG.Clear();
		FGLOBEIPNCB(null);
		DNEILMGMDOH.Clear();
		NHKMHMDNKGE.Clear();
		ADAAKMAHCAF = null;
	}

	public bool LMGPIMEHPBB(uint JIIPEPEMJPO)
	{
		return GPCCKEMHBLH.ContainsKey(JIIPEPEMJPO);
	}

	public uint DOIFPJFFCJD(uint JIIPEPEMJPO)
	{
		if (GPCCKEMHBLH.TryGetValue(JIIPEPEMJPO, out var value))
		{
			HADMJIALLOH dataById = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(JIIPEPEMJPO);
			foreach (MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN item in value.CELBPCHDMMA)
			{
				if (item.AEBGIGLHENM == dataById.EOEGAAFJLHM[0])
				{
					return item.NAEJIDJEDKH;
				}
			}
		}
		return 0u;
	}
}
