using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using ProtoCsmsg;
using Unity.Mathematics;
using UnityEngine;

public class KILGDGPEMBF : Singleton<KILGDGPEMBF>
{
	private MapField<uint, bool> BDFHLEFNKMA;

	private RepeatedField<uint> DOIDNBFDGMO;

	private MapField<uint, uint> IAFJGBFIAOH;

	private List<AJOLHIHCOCD> LJNIHFKKHOL = new List<AJOLHIHCOCD>();

	private MapField<uint, AJOLHIHCOCD> JHCIOGGJBOA = new MapField<uint, AJOLHIHCOCD>();

	private Dictionary<uint, List<DDGLJAGIPOG>> IAHKKECJKKL = new Dictionary<uint, List<DDGLJAGIPOG>>();

	private Dictionary<uint, List<JOPIFKDFMPK>> ILDFBPDAHIM = new Dictionary<uint, List<JOPIFKDFMPK>>();

	private Dictionary<uint, uint> AMHADMAPDJO = new Dictionary<uint, uint>();

	private uint NGAMFJNPIPD;

	private uint CJMKOOAOHJF;

	private bool JJCOOJMGHFA;

	private List<uint> AMPJANBPBHF = new List<uint>();

	private List<uint> NDIGAGFMLEC = new List<uint>();

	private uint OBKJIACIHBE;

	private HOLDFJCGOMP IBNPHOPHKLC;

	private Dictionary<uint, List<OBNDPEFMLBD>> GHBCHFKCNHB = new Dictionary<uint, List<OBNDPEFMLBD>>();

	private List<AMPKFGEEPJM> PLDNADKNAIA = new List<AMPKFGEEPJM>(20);

	private Dictionary<uint, List<IFJCCKIFPHC>> KODGDNHNOLL;

	public Dictionary<CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD, RepeatedField<PGCEMCDNEJI>> OJMFDCDMILN = new Dictionary<CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD, RepeatedField<PGCEMCDNEJI>>();

	private List<uint> PCMAPCLHLIH;

	private BDNAHCANFJC BLEKKLAMJNE;

	private Queue<BDNAHCANFJC> OGHDIAHNLPL = new Queue<BDNAHCANFJC>();

	[CompilerGenerated]
	private uint EPOFPJKOPHH__BackingField;

	[CompilerGenerated]
	private uint DDJDMKPKMCB__BackingField;

	private MKMCNLGKGJO CBHMHAPILKD;

	private Dictionary<EAOCDGOHLLM, List<MKMCNLGKGJO>> IBHBCNOMGNM = new Dictionary<EAOCDGOHLLM, List<MKMCNLGKGJO>>();

	private Dictionary<EAOCDGOHLLM, MKMCNLGKGJO> NBBOMHNPHCL = new Dictionary<EAOCDGOHLLM, MKMCNLGKGJO>();

	private Dictionary<uint, uint> DFDLGHHOFLP = new Dictionary<uint, uint>();

	private Dictionary<uint, uint> HCHGLJGKCNC = new Dictionary<uint, uint>();

	private Dictionary<uint, List<uint>> IIJINCCFKNK = new Dictionary<uint, List<uint>>();

	private Dictionary<uint, uint> MBIGOJAEHGA = new Dictionary<uint, uint>();

	[CompilerGenerated]
	private uint CLNPJLDHJOL__BackingField;

	[CompilerGenerated]
	private FHIFAENBOCN BOELEOBHAHI__BackingField;

	[CompilerGenerated]
	private MapField<uint, JDENBPILABA> JELFBJKAEPJ__BackingField;

	[CompilerGenerated]
	private uint KLFLIHAPFLB__BackingField;

	[CompilerGenerated]
	private uint MLJCOKDAFEG__BackingField;

	public List<EIOOJNIJIDC> BEJILJJLIDI = new List<EIOOJNIJIDC>();

	public List<EIOOJNIJIDC> FBGADLCOCNN = new List<EIOOJNIJIDC>();

	public List<EIOOJNIJIDC> JEAIAILEHOH = new List<EIOOJNIJIDC>();

	public const uint IGBOKALMJDF = 1u;

	public uint MNKDAIEENCI => NGAMFJNPIPD;

	public uint ABPFAHMNMME => CJMKOOAOHJF;

	public bool PAEKNCFDEKI
	{
		get
		{
			return JJCOOJMGHFA;
		}
		set
		{
			JJCOOJMGHFA = value;
		}
	}

	public List<uint> NGMIELIIHEB => AMPJANBPBHF;

	public List<uint> KELCPMHHFLC => NDIGAGFMLEC;

	public Dictionary<uint, uint> DOCPJFECHPB
	{
		get
		{
			if (AMHADMAPDJO.Count == 0)
			{
				AMHADMAPDJO.Clear();
				LKPKEOCIFAI.KBEKMLKIMEA.ForcePreLoadAll();
				StcTableDataMap<NIHHHLGHNAM> stcTableDataMap = LKPKEOCIFAI.KBEKMLKIMEA;
				if (stcTableDataMap.Count == 0L)
				{
					return AMHADMAPDJO;
				}
				for (int i = 0; i < stcTableDataMap.Count; i++)
				{
					NIHHHLGHNAM dataByIndex = stcTableDataMap.GetDataByIndex(i);
					if (dataByIndex != null && dataByIndex.CLNNKKGPLNE != 0)
					{
						AMHADMAPDJO.set_Item(dataByIndex.CLNNKKGPLNE, dataByIndex.BJHIGAPDGBP);
					}
				}
			}
			return AMHADMAPDJO;
		}
	}

	public List<uint> EPGMPJBNIEC
	{
		get
		{
			return PCMAPCLHLIH;
		}
		set
		{
			PCMAPCLHLIH = value;
		}
	}

	public uint KPCMPBNGIAI
	{
		[CompilerGenerated]
		get
		{
			return EPOFPJKOPHH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EPOFPJKOPHH__BackingField = value;
		}
	}

	public uint MENKJHKDAGA
	{
		[CompilerGenerated]
		get
		{
			return DDJDMKPKMCB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DDJDMKPKMCB__BackingField = value;
		}
	}

	public MKMCNLGKGJO EDCBMGDOMME => CBHMHAPILKD;

	public uint DDJAKAEPCPB
	{
		[CompilerGenerated]
		get
		{
			return CLNPJLDHJOL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CLNPJLDHJOL__BackingField = value;
		}
	}

	public int ALHOEGLGBIO => (int)IBNPHOPHKLC.ONOJMFBFPFL.KJCIKGFCDEP[IBNPHOPHKLC.ALHOEGLGBIO - 1];

	public FHIFAENBOCN MPFNIIIBKHI
	{
		[CompilerGenerated]
		get
		{
			return BOELEOBHAHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BOELEOBHAHI__BackingField = value;
		}
	}

	public MapField<uint, JDENBPILABA> IIAIANNHIIN
	{
		[CompilerGenerated]
		get
		{
			return JELFBJKAEPJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JELFBJKAEPJ__BackingField = value;
		}
	}

	public uint OBPJINCKIEE
	{
		[CompilerGenerated]
		get
		{
			return KLFLIHAPFLB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KLFLIHAPFLB__BackingField = value;
		}
	}

	public uint PPMEDKKEMKC
	{
		[CompilerGenerated]
		get
		{
			return MLJCOKDAFEG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MLJCOKDAFEG__BackingField = value;
		}
	}

	public void ECJJAEJIHPF(uint PAPNJOHELJJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EFMIJDEJDJJ eFMIJDEJDJJ = new EFMIJDEJDJJ();
		eFMIJDEJDJJ.GICFPAGICGE = PAPNJOHELJJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eFMIJDEJDJJ, JJKNCOLEFOO);
	}

	public AMPKFGEEPJM BIIDICIMOFC(long CABMHIFLLGP)
	{
		IDOKMKAAFBL iDOKMKAAFBL = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<IDOKMKAAFBL>();
		PLDNADKNAIA.Clear();
		iDOKMKAAFBL.CIJKMGCPJOM(ref PLDNADKNAIA);
		foreach (AMPKFGEEPJM pLDNADKNAIum in PLDNADKNAIA)
		{
			if (pLDNADKNAIum.IEBJBCIMBDM == CABMHIFLLGP)
			{
				return pLDNADKNAIum;
			}
		}
		return null;
	}

	private void JELBJONPGEB()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DKNDJMLHJBB>(AFKDMDMGOAJ.MsgScSimCombatInfo, HEGLLDLNPMH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PEADBGDIANN>(AFKDMDMGOAJ.MsgScRealRanking, JOAHOLOKMEO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AMMFKDGCHEP>(AFKDMDMGOAJ.MsgScPlan, DOFFMCOGLEO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MJEFAGEGNDM>(AFKDMDMGOAJ.MsgScLeaderBoard, ELIPKBOEGBO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HDLFCIHAHMJ>(AFKDMDMGOAJ.MsgScLeaderBoardDetail, JFMIHOBFDJO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MINGNIDPOHI>(AFKDMDMGOAJ.MsgScSimCombatWeeklyIpUpdate, AOBCJBFLMIF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FOOEFFHGAGP>(AFKDMDMGOAJ.MsgScSimCombatAdvancedTraining, NCMKIECELKG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KBAPBHFNJLL>(AFKDMDMGOAJ.MsgScSimCombatWeeklyInfo, ODGHHFDEPPG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OJIIBGDIPCB>(AFKDMDMGOAJ.MsgScSimCombatWeekStart, MCBIGJDDMOH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MJOJBKEEHEC>(AFKDMDMGOAJ.MsgScSimCombatWeekStepBscore, ECLGJKOGFIM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NKGGFMIDMOF>(AFKDMDMGOAJ.MsgScSimCombatWeekRetreat, CCCAAEEFAMJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MEMBBBEIBGM>(AFKDMDMGOAJ.MsgScSimCombatWeekStartNextStorey, CFDIFFHICLO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IJBPCAIOFBO>(AFKDMDMGOAJ.MsgScGetAutoDismantleRulesInfo, IONLHHEAEPI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OAKELIJPHKL>(AFKDMDMGOAJ.MsgScSetAutoDismantleModRule, BGPKIDHOIMH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DIKGPMFLBJO>(AFKDMDMGOAJ.MsgScSimCombatTutorialInfoV2, DFJFEFHMEHM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EGMHMKOFGHL>(AFKDMDMGOAJ.MsgScSimCombatTutorialSectionGetRewardV2, NECNCEPLPGL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JCMOCJFAELF>(AFKDMDMGOAJ.MsgScSimCombatTutorialSectionChange, LFOGDDGJOHD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DOHKIJLODGD>(AFKDMDMGOAJ.MsgScSimCombatTutorialChapterGetRewardV2, FBEGIIIIDLD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EEPBPFMOIBO>(AFKDMDMGOAJ.MsgScDifficultUnlockStory, EAECDGDMKOE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DDBNLIPJFDH>(AFKDMDMGOAJ.MsgScDifficultChapterRaid, BOIBGPIIDOP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GNBDGLMGCGE>(AFKDMDMGOAJ.MsgScDifficultStoryRaid, LOABOHKNLCK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BAEHGNOJOAN>(AFKDMDMGOAJ.MsgCsDifficultInfo, GMEAJLJBKEN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ADCPLGJOENN>(AFKDMDMGOAJ.MsgScDifficultChapterTakeReward, MBEGAFIGPKD);
		LPODCIIGHID.GGBAEPMBPOH<CANAGLEKBPJ>(AFKDMDMGOAJ.MsgScStageForceExit, KLMIFDAJCCO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GMIOFGDJLNA>(AFKDMDMGOAJ.MsgScDifficultStoryRaidDailyRefresh, FOJDDONKFAK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PAIGPGJDIHE>(AFKDMDMGOAJ.MsgScSimCombatUniteInfo, BAEEPFFPDJG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AJANIEJBLOM>(AFKDMDMGOAJ.MsgScSimCombatUniteUpdate, FMEEHEEGIHF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DBDNABMHFIF>(AFKDMDMGOAJ.MsgScSimCombatUniteClaimReward, BLDNIILBLEA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OBCLIKCGOLJ>(AFKDMDMGOAJ.MsgScSimCombatUniteEnter, LOLOCGCLHNO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LKKEDIHHLCP>(AFKDMDMGOAJ.MsgScSimCombatUniteGetHistory, DADNHEINPDG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FMAFKNEMPED>(AFKDMDMGOAJ.MsgScSimCombatUniteGetHistory, DOLEFJCAHLF);
	}

	public void APNIPMMMHJB(uint LLHOLOLDGHL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MGAPIACJOLK dKMPBDOFJNA = new MGAPIACJOLK
		{
			NLCEOGLCJCH = AIDCPJEOOBB.AutoDismantleModStageMod,
			JDGFJCNMMAB = new PODCMCLBMIA
			{
				PAGECEJFOIE = LLHOLOLDGHL
			}
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	[Obsolete("Old Version Tutorial")]
	public bool KCCMPMGDHHC(uint KHGIFNELEKF)
	{
		if (BDFHLEFNKMA.ContainsKey(KHGIFNELEKF))
		{
			return BDFHLEFNKMA[KHGIFNELEKF];
		}
		return false;
	}

	private void CFDIFFHICLO(MEMBBBEIBGM FJIJPJEHALB)
	{
		if (FJIJPJEHALB.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB)
		{
			IBNPHOPHKLC.AFAJKNONLJO(FJIJPJEHALB.MDKKOGGBLHG);
			IBNPHOPHKLC.PHCFLBDKOMC();
		}
		else if (FJIJPJEHALB.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final)
		{
			IBNPHOPHKLC.HEHKMGPBCCC(FJIJPJEHALB);
		}
	}

	public bool GPGELEJNFHM()
	{
		return false;
	}

	public bool OFODEDLMNFH()
	{
		if (EDCBMGDOMME == null)
		{
			return false;
		}
		MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(24L);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.AKJFLNJEBCF != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF))
		{
			return false;
		}
		if (IBNPHOPHKLC == null || IBNPHOPHKLC.ONOJMFBFPFL == null || IBNPHOPHKLC.IJDMPPPNHAP == null)
		{
			return false;
		}
		if (!IBNPHOPHKLC.NFGGEHOEKBI())
		{
			return false;
		}
		if (IBNPHOPHKLC.HOMGLMGCJGP())
		{
			return true;
		}
		if (IBNPHOPHKLC.HOMAFKDAAOJ())
		{
			return true;
		}
		if (IBNPHOPHKLC.NOFNBGLKNBF())
		{
			return true;
		}
		return false;
	}

	public int KHKMMMPFIJG()
	{
		JDENBPILABA jDENBPILABA = EEACBDHKFNO();
		if (jDENBPILABA == null)
		{
			return 0;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(jDENBPILABA.PHFCPKNENHD).PFDFBLLGMIF;
		_ = repeatedField.Count;
		int num = 0;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			IILCJCLDEJN dataById = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(repeatedField[i]);
			HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.MKFKIGOPDGB);
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.MKFKIGOPDGB, NOFFPLPFIDD: false);
			if (oJKLJBHFLLF == null || dataById2 == null)
			{
				continue;
			}
			RepeatedField<uint> repeatedField2 = dataById2.EODFAJBFABI;
			uint aCCGGGPIHAM = oJKLJBHFLLF.ILCLKEOEEBF;
			int count = repeatedField2.Count;
			int num2 = 0;
			for (int j = 0; j < count; j++)
			{
				if (Singleton<ANLAMDLLMCM>.Instance.GBDFBGAHJFO(aCCGGGPIHAM, 1 << j) > 0)
				{
					num2++;
				}
			}
			num += num2;
		}
		return num;
	}

	public uint AMEPHJEIIMP()
	{
		JDENBPILABA jDENBPILABA = EEACBDHKFNO();
		if (jDENBPILABA == null)
		{
			return 0u;
		}
		return LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(jDENBPILABA.PHFCPKNENHD).DKCJECGOOKP;
	}

	public void FAMPLIDKFCN(uint AFDKIKMNAHL)
	{
		OBPJINCKIEE = AFDKIKMNAHL;
	}

	public void HIILIHBAIGA(KIKCLDAPMJK KAFAHOEACOA, uint MEPHPNNKMMM, FPMEMJGMAJF JJKNCOLEFOO)
	{
		if (!NFGGEHOEKBI())
		{
			return;
		}
		List<List<EOICOPLMKAL>> list = null;
		list = ((KAFAHOEACOA != KIKCLDAPMJK.Normal) ? IBNPHOPHKLC.ACEPNIKGHLC(IBNPHOPHKLC.EDAPDGLIPPA(MEPHPNNKMMM).IHCHOJFOAAJ) : IBNPHOPHKLC.ACEPNIKGHLC(MEPHPNNKMMM));
		ACIEKEPCELH aCIEKEPCELH = new ACIEKEPCELH();
		aCIEKEPCELH.OFCHBADIANN = ((KAFAHOEACOA == KIKCLDAPMJK.Normal) ? MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB : MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final);
		if (KAFAHOEACOA == KIKCLDAPMJK.CustomBoss)
		{
			aCIEKEPCELH.EAGMCKIKIIG = MEPHPNNKMMM;
		}
		List<CKLBEDHILPO> list2 = new List<CKLBEDHILPO>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == null || list.get_Item(i).Count == 0)
			{
				continue;
			}
			CKLBEDHILPO cKLBEDHILPO = new CKLBEDHILPO();
			foreach (EOICOPLMKAL item in list.get_Item(i))
			{
				cKLBEDHILPO.BJHIGAPDGBP.Add((uint)item.BJHIGAPDGBP);
			}
			list2.Add(cKLBEDHILPO);
		}
		aCIEKEPCELH.AILLJFKNAEJ.AddRange(list2);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aCIEKEPCELH, JJKNCOLEFOO);
	}

	public List<IFJCCKIFPHC> EDAEPNMJCCI(uint PAPJDGEPNMB)
	{
		List<IFJCCKIFPHC> list = MFHAGAEGOEJ(PAPJDGEPNMB);
		if (list != null)
		{
			List<IFJCCKIFPHC> list2 = new List<IFJCCKIFPHC>(list);
			list2.Sort((IFJCCKIFPHC left, IFJCCKIFPHC right) =>
			{
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Invalid comparison between Unknown and Obj
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Invalid comparison between Unknown and I4
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Invalid comparison between Unknown and I4
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloca 88 (out-of-bounds)*/)
				{
					if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
					{
						if (/*Error near IL_000f: Stack underflow*/ != /*Error near IL_000f: Stack underflow*/)
						{
							goto IL_0032;
						}
						if ((int)/*Error near IL_0012: Stack underflow*/ >= 7)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0012: stloc 87 (out-of-bounds)*/;
						if (/*Error near IL_0016: Stack underflow*/ > /*Error near IL_0016: Stack underflow*/)
						{
							if (/*Error near IL_004b: Stack underflow*/ - /*Error near IL_004a: Stack underflow*/* /*Error near IL_004a: Stack underflow*/<= 2)
							{
								/*Error: Invalid branch target*/;
							}
							goto IL_004e;
						}
					}
					if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0018: stloc 87 (out-of-bounds)*/;
					if (/*Error near IL_001c: Stack underflow*/ == /*Error near IL_001c: Stack underflow*/)
					{
						/*OpCode not supported: DebugBreak*/;
						if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0020: Stack underflow*/) < Unsafe.As<IFJCCKIFPHC, UIntPtr>(ref right))
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0020: stloc 88 (out-of-bounds)*/;
						if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((/*Error near IL_0026: Stack underflow*/ & (/*Error near IL_0025: Stack underflow*/ % /*Error near IL_0025: Stack underflow*/)) <= /*Error near IL_0026: ldloc 49 (out-of-bounds)*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0032: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						goto IL_0032;
					}
				}
				else
				{
					if (/*Error near IL_003e: Stack underflow*/ < /*Error near IL_003c: Stack underflow*/+ 324613917)
					{
						/*Error: Invalid branch target*/;
					}
					if ((/*Error near IL_0040: Stack underflow*/ & (/*Error near IL_003f: Stack underflow*/ % /*Error near IL_003f: Stack underflow*/)) <= /*Error near IL_0040: ldloc 49 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_004c: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_004e: Stack underflow*/ <= /*Error near IL_004e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				}
				goto IL_004e;
				IL_004e:
				if (/*Error near IL_0051: Stack underflow*/ <= /*Error near IL_004e: ldarg 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error near IL_0052: Read out of bounds.*/;
				IL_0032:
				if (/*Error near IL_0034: Stack underflow*/ <= /*Error near IL_0034: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0037: Stack underflow*/ <= /*Error near IL_0034: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_003a: Stack underflow*/ < 7)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_003a: stloc 88 (out-of-bounds)*/;
				if (/*Error near IL_003e: Stack underflow*/ < /*Error near IL_003e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((/*Error near IL_0040: Stack underflow*/ & (/*Error near IL_003f: Stack underflow*/ % /*Error near IL_003f: Stack underflow*/)) <= /*Error near IL_0040: ldloc 49 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_004c: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_004e: Stack underflow*/ <= /*Error near IL_004e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				goto IL_004e;
			});
			return list2;
		}
		return null;
	}

	public void HKGFONIOFDM(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ALPNLMECBOG dKMPBDOFJNA = new ALPNLMECBOG();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void LOLOCGCLHNO(OBCLIKCGOLJ DCAPJGFNDFA)
	{
		for (int i = 0; i < DCAPJGFNDFA.FOACDNMBADG.Count; i++)
		{
			if (IIAIANNHIIN.TryGetValue(DCAPJGFNDFA.FOACDNMBADG[i].PHFCPKNENHD, out var _))
			{
				IIAIANNHIIN[DCAPJGFNDFA.FOACDNMBADG[i].PHFCPKNENHD] = DCAPJGFNDFA.FOACDNMBADG[i];
			}
			else
			{
				IIAIANNHIIN.Add(DCAPJGFNDFA.FOACDNMBADG[i].PHFCPKNENHD, DCAPJGFNDFA.FOACDNMBADG[i]);
			}
		}
	}

	private void ODGHHFDEPPG(KBAPBHFNJLL FJIJPJEHALB)
	{
		if (FJIJPJEHALB.GNFCOGGNDKE != null)
		{
			if (IBNPHOPHKLC == null)
			{
				IBNPHOPHKLC = new HOLDFJCGOMP();
			}
			IBNPHOPHKLC.HPIIIGCHOPH(FJIJPJEHALB.HKAFINEKHHO, FJIJPJEHALB.GNFCOGGNDKE, FJIJPJEHALB.EIODCFPPAHE);
		}
	}

	public void EGAAOGADCGG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AEHFJBPEPPN dKMPBDOFJNA = new AEHFJBPEPPN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool GOGKCJDDHJB(uint OFJABDAKEHP)
	{
		CEIALKKAAJD dataById = LKPKEOCIFAI.KBOPGFPGOIA.GetDataById(655L, ignoreEmpty: true);
		if (dataById == null)
		{
			return true;
		}
		if (dataById.BIOFALBEGEH != OFJABDAKEHP)
		{
			return true;
		}
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.ACFFDNHHDGH;
	}

	[Obsolete("Old Version Tutorial")]
	private void AOOGCPALNLI(AOLJFIBLGEC FJIJPJEHALB)
	{
		BDFHLEFNKMA.Add(FJIJPJEHALB.HLGOBEKGCCA, value: true);
	}

	public MapField<uint, AJOLHIHCOCD> GMNPEGMNAKN()
	{
		LKPKEOCIFAI.KBEKMLKIMEA.ForcePreLoadAll();
		if (LJNIHFKKHOL.Count != 0)
		{
			return JHCIOGGJBOA;
		}
		StcTableDataMap<FAEHAADGHNP> stcTableDataMap = LKPKEOCIFAI.JGEBGIIMNHD;
		for (int i = 0; i < stcTableDataMap.Count; i++)
		{
			FAEHAADGHNP dataByIndex = stcTableDataMap.GetDataByIndex(i);
			AJOLHIHCOCD aJOLHIHCOCD = new AJOLHIHCOCD(dataByIndex);
			JHCIOGGJBOA[dataByIndex.IHCHOJFOAAJ] = aJOLHIHCOCD;
			LJNIHFKKHOL.Add(aJOLHIHCOCD);
		}
		return JHCIOGGJBOA;
	}

	private void NCMKIECELKG(FOOEFFHGAGP FJIJPJEHALB)
	{
		OBKJIACIHBE = FJIJPJEHALB.PCMMOEJPPCC;
	}

	public int MLDBPKMMPDG()
	{
		JDENBPILABA jDENBPILABA = Singleton<KILGDGPEMBF>.Instance.EEACBDHKFNO();
		if (jDENBPILABA == null)
		{
			return 40;
		}
		LOMLPPMLFJB lOMLPPMLFJB = Singleton<KILGDGPEMBF>.Instance.BAKENJCBIMI(jDENBPILABA.PHFCPKNENHD);
		int index = lOMLPPMLFJB.CJMOHNKPPKA.Count - 1;
		return (int)lOMLPPMLFJB.CJMOHNKPPKA[index];
	}

	public void KJBIAIFOFKO(uint KHGIFNELEKF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KPJCOMCAHIN kPJCOMCAHIN = new KPJCOMCAHIN();
		kPJCOMCAHIN.HLGOBEKGCCA = KHGIFNELEKF;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kPJCOMCAHIN, JJKNCOLEFOO);
	}

	private int NNOOGCJADGK(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		bool flag = false;
		foreach (AAINJJBBNDM item in HOMJKCMHFCE.PNJEHNMBAKO())
		{
			flag = flag || Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(item.IHCHOJFOAAJ) != 0;
		}
		bool flag2 = Singleton<KILGDGPEMBF>.Instance.ANIMFDKLFLF() || Singleton<KILGDGPEMBF>.Instance.HCFDCLNFDFI() || Singleton<KILGDGPEMBF>.Instance.GPGELEJNFHM() || Singleton<KILGDGPEMBF>.Instance.PDGBNAGGECM();
		if (!(flag | flag2))
		{
			return 0;
		}
		return 1;
	}

	public void HIEEPMPIBJD()
	{
		IBNPHOPHKLC = null;
		OBKJIACIHBE = 0u;
		BDFHLEFNKMA = null;
		DOIDNBFDGMO = null;
		IAFJGBFIAOH = null;
		GHBCHFKCNHB.Clear();
		IAHKKECJKKL.Clear();
		if (KODGDNHNOLL != null)
		{
			KODGDNHNOLL.Clear();
		}
		DFDLGHHOFLP.Clear();
		HCHGLJGKCNC.Clear();
		IIJINCCFKNK.Clear();
		OJMFDCDMILN.Clear();
		DDJAKAEPCPB = 0u;
		KPCMPBNGIAI = 0u;
		MENKJHKDAGA = 0u;
	}

	public uint OAOMEHOOOPF()
	{
		uint num = 0u;
		if (IIAIANNHIIN != null)
		{
			foreach (KeyValuePair<uint, JDENBPILABA> item in IIAIANNHIIN)
			{
				uint key = item.Key;
				LOMLPPMLFJB lOMLPPMLFJB = BAKENJCBIMI(key);
				if (lOMLPPMLFJB != null)
				{
					num += DIHOIHKBCLA(lOMLPPMLFJB.IHCHOJFOAAJ, key);
				}
				if (num != 0)
				{
					break;
				}
			}
		}
		return num;
	}

	public bool DOKFFMBMHLF(uint PAPNJOHELJJ)
	{
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PAPNJOHELJJ);
		if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
		{
			return true;
		}
		return false;
	}

	public string NFPBMIKGLLE()
	{
		if (OAHFAAMNMIG().NGLJEBCOOLF() == null || OAHFAAMNMIG().CEBIILFIKEG == 0)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(108100);
		}
		return OAHFAAMNMIG().NGLJEBCOOLF().LOFOELMBDBM.EFBNCCHMFCE;
	}

	public bool LLOMPMPKCEL(OBNDPEFMLBD DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			LoggerHelper.Error("SimCombatResourceData is null!");
			return false;
		}
		if (DMLAAAJAFLL.GHNANCLMLEJ == 0)
		{
			return true;
		}
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(DMLAAAJAFLL.GHNANCLMLEJ);
		if (oJKLJBHFLLF != null)
		{
			return oJKLJBHFLLF.IGAHIEELFOG > 0;
		}
		return false;
	}

	public bool MLOBILMLLLL()
	{
		if (PAEKNCFDEKI)
		{
			return false;
		}
		if (CJMKOOAOHJF == NGAMFJNPIPD)
		{
			return false;
		}
		return true;
	}

	private void CCCAAEEFAMJ(NKGGFMIDMOF FJIJPJEHALB)
	{
		IBNPHOPHKLC.KEEFDKIAKGG(FJIJPJEHALB.OFCHBADIANN, FJIJPJEHALB.KJCIKGFCDEP, FJIJPJEHALB.CEBIILFIKEG);
		IBNPHOPHKLC.DDNJGLMIDJG(FJIJPJEHALB.OFCHBADIANN, FJIJPJEHALB.KJCIKGFCDEP);
	}

	private void NECNCEPLPGL(EGMHMKOFGHL FJIJPJEHALB)
	{
		if (!AMPJANBPBHF.Contains(FJIJPJEHALB.BJHIGAPDGBP))
		{
			AMPJANBPBHF.Add(FJIJPJEHALB.BJHIGAPDGBP);
		}
	}

	public void JOAHOLOKMEO(PEADBGDIANN APDBJJMICNP)
	{
		if (APDBJJMICNP.BNPFPFMGHMC != null)
		{
			IBNPHOPHKLC.HMOJFJCLNFC(APDBJJMICNP);
		}
	}

	[Obsolete("Old Version Tutorial")]
	public void MIICODPBIGD(uint KHGIFNELEKF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AONEJEKPGCM aONEJEKPGCM = new AONEJEKPGCM();
		aONEJEKPGCM.HLGOBEKGCCA = KHGIFNELEKF;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aONEJEKPGCM, JJKNCOLEFOO);
	}

	private void DNMBGNEOJPI()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DKNDJMLHJBB>(AFKDMDMGOAJ.MsgScSimCombatInfo, HEGLLDLNPMH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PEADBGDIANN>(AFKDMDMGOAJ.MsgScRealRanking, JOAHOLOKMEO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AMMFKDGCHEP>(AFKDMDMGOAJ.MsgScPlan, DOFFMCOGLEO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MJEFAGEGNDM>(AFKDMDMGOAJ.MsgScLeaderBoard, ELIPKBOEGBO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HDLFCIHAHMJ>(AFKDMDMGOAJ.MsgScLeaderBoardDetail, JFMIHOBFDJO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MINGNIDPOHI>(AFKDMDMGOAJ.MsgScSimCombatWeeklyIpUpdate, AOBCJBFLMIF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FOOEFFHGAGP>(AFKDMDMGOAJ.MsgScSimCombatAdvancedTraining, NCMKIECELKG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KBAPBHFNJLL>(AFKDMDMGOAJ.MsgScSimCombatWeekInfo, ODGHHFDEPPG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OJIIBGDIPCB>(AFKDMDMGOAJ.MsgScSimCombatWeekStart, MCBIGJDDMOH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MJOJBKEEHEC>(AFKDMDMGOAJ.MsgScSimCombatWeekStepBscore, ECLGJKOGFIM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NKGGFMIDMOF>(AFKDMDMGOAJ.MsgScSimCombatWeekRetreat, CCCAAEEFAMJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KHDJNGCPBPB>(AFKDMDMGOAJ.MsgScSimCombatWeekQuit, JBLLPJCGEFN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MEMBBBEIBGM>(AFKDMDMGOAJ.MsgScSimCombatWeekStartNextStorey, CFDIFFHICLO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IJBPCAIOFBO>(AFKDMDMGOAJ.MsgScGetAutoDismantleRulesInfo, IONLHHEAEPI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OAKELIJPHKL>(AFKDMDMGOAJ.MsgScSetAutoDismantleModRule, BGPKIDHOIMH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DIKGPMFLBJO>(AFKDMDMGOAJ.MsgScSimCombatTutorialInfoV2, DFJFEFHMEHM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EGMHMKOFGHL>(AFKDMDMGOAJ.MsgScSimCombatTutorialSectionGetRewardV2, NECNCEPLPGL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JCMOCJFAELF>(AFKDMDMGOAJ.MsgScSimCombatTutorialSectionChange, LFOGDDGJOHD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DOHKIJLODGD>(AFKDMDMGOAJ.MsgScSimCombatTutorialChapterGetRewardV2, FBEGIIIIDLD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EEPBPFMOIBO>(AFKDMDMGOAJ.MsgScDifficultUnlockStory, EAECDGDMKOE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DDBNLIPJFDH>(AFKDMDMGOAJ.MsgScDifficultChapterRaid, BOIBGPIIDOP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GNBDGLMGCGE>(AFKDMDMGOAJ.MsgScDifficultStoryRaid, LOABOHKNLCK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BAEHGNOJOAN>(AFKDMDMGOAJ.MsgScDifficultInfo, GMEAJLJBKEN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ADCPLGJOENN>(AFKDMDMGOAJ.MsgScDifficultChapterTakeReward, MBEGAFIGPKD);
		LPODCIIGHID.LAJFHCIHOJL<CANAGLEKBPJ>(AFKDMDMGOAJ.MsgScStageForceExit, KLMIFDAJCCO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GMIOFGDJLNA>(AFKDMDMGOAJ.MsgScDifficultStoryRaidDailyRefresh, FOJDDONKFAK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PAIGPGJDIHE>(AFKDMDMGOAJ.MsgScSimCombatUniteInfo, BAEEPFFPDJG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AJANIEJBLOM>(AFKDMDMGOAJ.MsgScSimCombatUniteUpdate, FMEEHEEGIHF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DBDNABMHFIF>(AFKDMDMGOAJ.MsgScSimCombatUniteClaimReward, BLDNIILBLEA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OBCLIKCGOLJ>(AFKDMDMGOAJ.MsgScSimCombatUniteEnter, LOLOCGCLHNO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LKKEDIHHLCP>(AFKDMDMGOAJ.MsgScSimCombatUniteGetHistory, DADNHEINPDG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FMAFKNEMPED>(AFKDMDMGOAJ.MsgScSimCombatUniteExpandStarUpdate, DOLEFJCAHLF);
	}

	public bool EOFBELJJFLN(uint PAPNJOHELJJ)
	{
		AFCKECHJEKA dataById = LKPKEOCIFAI.EOBCIONHJNF.GetDataById(PAPNJOHELJJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (!dataById.AKJFLNJEBCF)
		{
			return true;
		}
		return MEIONPDFAGJ(dataById.DDEBGGPJONC) >= PAPNJOHELJJ;
	}

	public List<IFJCCKIFPHC> MFHAGAEGOEJ(uint PAPJDGEPNMB)
	{
		List<IFJCCKIFPHC> value = null;
		if (KODGDNHNOLL == null)
		{
			KODGDNHNOLL = new Dictionary<uint, List<IFJCCKIFPHC>>();
		}
		if (!KODGDNHNOLL.TryGetValue(PAPJDGEPNMB, out value))
		{
			value = new List<IFJCCKIFPHC>(5);
			LDAKDGIGNHA dataById = LKPKEOCIFAI.CNJCIFNIAEN.GetDataById(PAPJDGEPNMB);
			if (dataById != null)
			{
				for (int i = 0; i < dataById.BJHIGAPDGBP.Length; i++)
				{
					uint num = dataById.BJHIGAPDGBP[i];
					IFJCCKIFPHC item = new IFJCCKIFPHC(LKPKEOCIFAI.KILMIAGCNLI.GetDataById(num), JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklyChallenge);
					value.Add(item);
				}
			}
			KODGDNHNOLL.set_Item(PAPJDGEPNMB, value);
		}
		return value;
	}

	public void CHECJJHGOAC(uint EMOAEIIAJCD, uint CJMOHNKPPKA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LKLHFDGMJFK lKLHFDGMJFK = new LKLHFDGMJFK();
		lKLHFDGMJFK.PHFCPKNENHD = EMOAEIIAJCD;
		lKLHFDGMJFK.BMEIDPOBFAE = CJMOHNKPPKA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lKLHFDGMJFK, JJKNCOLEFOO);
	}

	public (uint, uint) FGLFJDELHBA(int PAPNJOHELJJ, uint DONIJOKCEHD)
	{
		uint num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
		Singleton<JMFPODHBGBC>.Instance.JHPBAEMGMDL.TryGetValue(DONIJOKCEHD, out var value);
		Singleton<JMFPODHBGBC>.Instance.DOPPIAMEPKA.TryGetValue(DONIJOKCEHD, out var value2);
		uint num2 = 0u;
		HPPHKKKPFKF hPPHKKKPFKF = Singleton<JMFPODHBGBC>.Instance.AFEFBLCNOHI(DONIJOKCEHD);
		if (hPPHKKKPFKF != null)
		{
			num2 = hPPHKKKPFKF.JNMBCMFDCOD;
			uint num3 = 0u;
			LIGJMEELLJJ dataById = LKPKEOCIFAI.CAKJJCLJCAF.GetDataById(DONIJOKCEHD);
			if (dataById != null)
			{
				foreach (uint item in dataById.BJHIGAPDGBP)
				{
					MOODOJDJEEL dataById2 = LKPKEOCIFAI.JCNDBCDOOBC.GetDataById(item);
					if (dataById2 != null && Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, dataById2.BJHIGAPDGBP) == PNJFNFMIEAA.Received)
					{
						num3 += dataById2.ICGIOOANFAI;
					}
				}
			}
			num2 = (uint)Mathf.Max(0f, num2 - num3);
		}
		uint num4 = value + value2 + num2;
		return (num, num + num4);
	}

	public uint DIHOIHKBCLA(uint MMKGADMBFAA, uint AFDKIKMNAHL)
	{
		LOMLPPMLFJB dataById = LKPKEOCIFAI.FBLJGIGHLOF.GetDataById(MMKGADMBFAA);
		int num = 0;
		if (dataById != null)
		{
			num = dataById.CJMOHNKPPKA.Count;
		}
		uint num2 = 0u;
		for (uint num3 = 1u; num3 <= num; num3++)
		{
			switch (MILPBPMDAIB(MMKGADMBFAA, AFDKIKMNAHL, num3))
			{
			case 1:
				num2++;
				break;
			default:
				continue;
			case 0:
				break;
			}
			break;
		}
		return num2;
	}

	public HOLDFJCGOMP OAHFAAMNMIG()
	{
		return IBNPHOPHKLC;
	}

	public void HFFDIMCMJFJ(uint PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BBHLAFPBOFF bBHLAFPBOFF = new BBHLAFPBOFF();
		bBHLAFPBOFF.NLCEOGLCJCH = PAPJDGEPNMB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bBHLAFPBOFF, JJKNCOLEFOO);
	}

	public List<MKMCNLGKGJO> JCBHONPEHGP(EAOCDGOHLLM NAKOJHMLEDK)
	{
		if (!IBHBCNOMGNM.ContainsKey(NAKOJHMLEDK))
		{
			return null;
		}
		return IBHBCNOMGNM.get_Item(NAKOJHMLEDK);
	}

	public string HHPAGENNGMD(uint IEIBFCDKJDK)
	{
		return "TODO 开放时间";
	}

	public bool NMNMGAOFBDB(EAOCDGOHLLM NAKOJHMLEDK)
	{
		MKMCNLGKGJO mKMCNLGKGJO = (NBBOMHNPHCL.ContainsKey(NAKOJHMLEDK) ? NBBOMHNPHCL.get_Item(NAKOJHMLEDK) : null);
		if (mKMCNLGKGJO != null && mKMCNLGKGJO.ONICPOLHFEP > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() && mKMCNLGKGJO.INGKKACELNO <= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
		{
			return true;
		}
		return false;
	}

	public void PGPADPFDFAM(uint BOOGEHJAJCE)
	{
		MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(BOOGEHJAJCE);
		if (dataById != null)
		{
			PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ResourcesStage" + dataById.IHCHOJFOAAJ, 1);
		}
	}

	public bool LGKGBIEGBOA()
	{
		return OFODEDLMNFH();
	}

	public bool NFGGEHOEKBI()
	{
		return IBNPHOPHKLC.NFGGEHOEKBI();
	}

	public List<CPCBPKGPFOG> PJIPOIPJOJD()
	{
		return new List<CPCBPKGPFOG>();
	}

	public int LDCPEAGNBFE(int PAPJDGEPNMB, uint KOPEKKOAHAD, int FEECPGKJAHD, bool CNGDKBAHIJF = false)
	{
		switch (PAPJDGEPNMB)
		{
		case 24:
			return FEECPGKJAHD;
		case 51:
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF)
			{
				int num = Singleton<JMFPODHBGBC>.Instance.HONFMFCILMG(pDGJKNFBLCF.KAHENOIHBPM, KOPEKKOAHAD, FEECPGKJAHD, CNGDKBAHIJF);
				if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(KOPEKKOAHAD) != null)
				{
					num = math.min(num, FEECPGKJAHD);
				}
				return num;
			}
			break;
		}
		return FEECPGKJAHD;
	}

	public void BOIBGPIIDOP(DDBNLIPJFDH DCAPJGFNDFA)
	{
		if (DFDLGHHOFLP.ContainsKey(DCAPJGFNDFA.KOIMMNKCGEE))
		{
			DFDLGHHOFLP.set_Item(DCAPJGFNDFA.KOIMMNKCGEE, DCAPJGFNDFA.FGNBMOKEJJL);
		}
		else
		{
			DFDLGHHOFLP.Add(DCAPJGFNDFA.KOIMMNKCGEE, DCAPJGFNDFA.FGNBMOKEJJL);
		}
		DDJAKAEPCPB = DCAPJGFNDFA.HOLIBPEEAEM;
	}

	public void GKLGPGCAEJM(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FPHEOPKGMJC dKMPBDOFJNA = new FPHEOPKGMJC();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void BGPKIDHOIMH(OAKELIJPHKL FJIJPJEHALB)
	{
		if (FJIJPJEHALB.NLCEOGLCJCH == AIDCPJEOOBB.AutoDismantleModStageMod)
		{
			MENKJHKDAGA = FJIJPJEHALB.JDGFJCNMMAB.PAGECEJFOIE;
		}
	}

	public bool FLAKMCGMODO()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(11008u);
	}

	private void ECLGJKOGFIM(MJOJBKEEHEC FJIJPJEHALB)
	{
		IBNPHOPHKLC.DEMPAFMLJNN = IBNPHOPHKLC.JJIDAMGCEDH();
		IBNPHOPHKLC.HNCIDHFOOEB = FJIJPJEHALB.OOPCDMFNNIE;
		IBNPHOPHKLC.NABHLKCBAIB = FJIJPJEHALB.BDLHOACPNMP;
	}

	private void AHIDMKJMJKG()
	{
		foreach (OBNDPEFMLBD item in LKPKEOCIFAI.HJACKGNMAOD.GetList())
		{
			if (!GHBCHFKCNHB.ContainsKey(item.ADJBNPIFEKD))
			{
				GHBCHFKCNHB.set_Item(item.ADJBNPIFEKD, new List<OBNDPEFMLBD>());
			}
			GHBCHFKCNHB.get_Item(item.ADJBNPIFEKD).Add(item);
		}
		foreach (List<OBNDPEFMLBD> value in GHBCHFKCNHB.Values)
		{
			value.Sort((OBNDPEFMLBD l, OBNDPEFMLBD r) => (int)(l.IHCHOJFOAAJ - r.IHCHOJFOAAJ));
		}
	}

	[Obsolete("Old Version Tutorial")]
	private void KMNCICOCIEM(CDJNHDDHMKA FJIJPJEHALB)
	{
		if (BDFHLEFNKMA.ContainsKey(FJIJPJEHALB.HLGOBEKGCCA))
		{
			BDFHLEFNKMA[FJIJPJEHALB.HLGOBEKGCCA] = true;
		}
		else
		{
			BDFHLEFNKMA.Add(FJIJPJEHALB.HLGOBEKGCCA, value: true);
		}
	}

	public void AOBCJBFLMIF(MINGNIDPOHI OHLLHOPBMBI)
	{
		if (OHLLHOPBMBI.NBPPJHMEIBG != null)
		{
			IBNPHOPHKLC.ACKAIBHPNNM.set_Item(OHLLHOPBMBI.OMPKIALFHKL, OHLLHOPBMBI.NBPPJHMEIBG.NDJKIMIILAN(DevelopProperty.Hp));
		}
	}

	public bool BEJMJAJHKFM()
	{
		if (Singleton<KILGDGPEMBF>.Instance.OAOMEHOOOPF() == 0)
		{
			return Singleton<KILGDGPEMBF>.Instance.IEIIONMPAGP() != 0;
		}
		return true;
	}

	public List<DDGLJAGIPOG> DIFIJAHBGON(uint OFJABDAKEHP)
	{
		if (!IAHKKECJKKL.ContainsKey(OFJABDAKEHP))
		{
			FAEHAADGHNP dataById = LKPKEOCIFAI.JGEBGIIMNHD.GetDataById(OFJABDAKEHP);
			List<DDGLJAGIPOG> list = new List<DDGLJAGIPOG>();
			for (int i = 0; i < dataById.LEOHHLCKNGG.Count; i++)
			{
				DDGLJAGIPOG dDGLJAGIPOG = new DDGLJAGIPOG(LKPKEOCIFAI.PLDIPLFPECF.GetDataById(dataById.LEOHHLCKNGG[i]));
				dDGLJAGIPOG.LJDBGKGKDKE = i + 1;
				list.Add(dDGLJAGIPOG);
			}
			IAHKKECJKKL.Add(OFJABDAKEHP, list);
		}
		return IAHKKECJKKL.get_Item(OFJABDAKEHP);
	}

	public void FOJDDONKFAK(GMIOFGDJLNA DCAPJGFNDFA)
	{
		DDJAKAEPCPB = 0u;
		KPCMPBNGIAI = 0u;
	}

	public bool LJEADEMNELG()
	{
		foreach (AJOLHIHCOCD item in LJNIHFKKHOL)
		{
			if (!item.NCJGGAEGIEC)
			{
				return false;
			}
			if (item.NCJGGAEGIEC && !item.EDLALKJILIH)
			{
				return false;
			}
		}
		return true;
	}

	private void DOLEFJCAHLF(FMAFKNEMPED IALCNEAMIKK)
	{
		EEACBDHKFNO().MDDPNHHJHFK = IALCNEAMIKK.MDDPNHHJHFK;
	}

	public void HKAKNIALLJA(uint EBOECFBDJOD, uint FHHHHHIMABG, uint LHAOJABFECP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ECHDPJBNHIN eCHDPJBNHIN = new ECHDPJBNHIN();
		eCHDPJBNHIN.GICFPAGICGE = EBOECFBDJOD;
		eCHDPJBNHIN.JOFKANPGNHN = FHHHHHIMABG;
		eCHDPJBNHIN.FNLPOAIONDF = LHAOJABFECP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eCHDPJBNHIN, JJKNCOLEFOO);
	}

	public bool PMNKEIMHDFI(uint HLFBECJGMPA)
	{
		if (HLFBECJGMPA == 0)
		{
			return false;
		}
		uint num = MEIONPDFAGJ(HLFBECJGMPA);
		foreach (AFCKECHJEKA item in HOMJKCMHFCE.ABBDJGLAEJA(HLFBECJGMPA))
		{
			if (num >= item.IHCHOJFOAAJ)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item2 in item.GOHLAPNFOGC)
			{
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item2.Key, 0L) >= item2.Value)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void AOIKIPFDDLD()
	{
		CEGMFEDDFFH cEGMFEDDFFH = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as CEGMFEDDFFH;
		if (cEGMFEDDFFH.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB)
		{
			IBNPHOPHKLC.OCDCKONJGKO = IBNPHOPHKLC.HNCIDHFOOEB;
			IBNPHOPHKLC.IOCPAPANDED(IBNPHOPHKLC.NABHLKCBAIB);
			return;
		}
		JGDOJLGJDMC jGDOJLGJDMC = IBNPHOPHKLC.IOGHKANJHHC(cEGMFEDDFFH.AKNBEFCHJDP);
		if (jGDOJLGJDMC != null)
		{
			jGDOJLGJDMC.OOPCDMFNNIE = IBNPHOPHKLC.HNCIDHFOOEB;
			jGDOJLGJDMC.LFMMHPPNMOA = IBNPHOPHKLC.NABHLKCBAIB;
		}
	}

	public bool HCFDCLNFDFI(uint OFJABDAKEHP = 0u)
	{
		return false;
	}

	public void CEEBIKNACGO(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BBHLAFPBOFF bBHLAFPBOFF = new BBHLAFPBOFF();
		bBHLAFPBOFF.NLCEOGLCJCH = 1u;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bBHLAFPBOFF, JJKNCOLEFOO);
	}

	public uint NAOFBGGNHAD()
	{
		return HOMJKCMHFCE.OMFPOKKFHHO(OAHFAAMNMIG().ONOJMFBFPFL.BCOPOLNMIFO.First().Key).BJHIGAPDGBP;
	}

	public void EPDAPDMKJAD(MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB PKLHLHFFCLD, uint MEPHPNNKMMM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (NFGGEHOEKBI())
		{
			EBOKHCBJNKC eBOKHCBJNKC = new EBOKHCBJNKC();
			eBOKHCBJNKC.OFCHBADIANN = PKLHLHFFCLD;
			eBOKHCBJNKC.EAGMCKIKIIG = MEPHPNNKMMM;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eBOKHCBJNKC, JJKNCOLEFOO);
		}
	}

	public AMPKFGEEPJM HBEPOLEFLIO(uint GLMHFKJLMDP)
	{
		IDOKMKAAFBL iDOKMKAAFBL = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<IDOKMKAAFBL>();
		PLDNADKNAIA.Clear();
		iDOKMKAAFBL.CIJKMGCPJOM(ref PLDNADKNAIA);
		foreach (AMPKFGEEPJM pLDNADKNAIum in PLDNADKNAIA)
		{
			if (pLDNADKNAIum.GALMAOEBDKA(GLMHFKJLMDP))
			{
				return pLDNADKNAIum;
			}
		}
		return null;
	}

	public void HPGMCBGKIAF(BDNAHCANFJC ENPMFOFGGLK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LCDMMCJDHAM lCDMMCJDHAM = new LCDMMCJDHAM();
		lCDMMCJDHAM.DLEKOMJHMGP = 0u;
		lCDMMCJDHAM.BBLBJBOMNOP = ENPMFOFGGLK.IILPPJKCLIO - 1;
		lCDMMCJDHAM.PFINJNBFBFG = ENPMFOFGGLK.PFINJNBFBFG;
		BLEKKLAMJNE = ENPMFOFGGLK;
		OGHDIAHNLPL.Enqueue(ENPMFOFGGLK);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lCDMMCJDHAM, JJKNCOLEFOO);
	}

	public float OJMLOIMIBDH(uint GFHBHDFDDJK)
	{
		if (IBNPHOPHKLC == null)
		{
			return 0f;
		}
		IFDFNKDPLIN dataById = LKPKEOCIFAI.AMODLBEBBLO.GetDataById(GFHBHDFDDJK);
		if (dataById == null)
		{
			Debug.LogError("Not Find WeeklyBStoryData:" + GFHBHDFDDJK);
			return 0f;
		}
		IDOKMKAAFBL iDOKMKAAFBL = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<IDOKMKAAFBL>();
		long num = 0L;
		PLDNADKNAIA.Clear();
		foreach (uint item in dataById.DAJBNJAJBGA)
		{
			iDOKMKAAFBL.IDOCDHOFALO(StageSide.Player2, (int)item, ref PLDNADKNAIA);
		}
		foreach (AMPKFGEEPJM pLDNADKNAIum in PLDNADKNAIA)
		{
			num += pLDNADKNAIum.FBMBIMJPKCH();
		}
		return Mathf.Floor(num * dataById.GKHDCEDMCNH);
	}

	[Obsolete("Old Version Tutorial")]
	public void FIOIHPIGLGJ(uint AIMGHAIDJFD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IANEKCJBAFH iANEKCJBAFH = new IANEKCJBAFH();
		iANEKCJBAFH.BJHIGAPDGBP = AIMGHAIDJFD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iANEKCJBAFH, JJKNCOLEFOO);
	}

	public void GMEAJLJBKEN(BAEHGNOJOAN DCAPJGFNDFA)
	{
		OBJCMDFCGJH oBJCMDFCGJH = DCAPJGFNDFA.EPBHCECOEDL;
		DFDLGHHOFLP.Clear();
		foreach (KeyValuePair<uint, uint> item in oBJCMDFCGJH.HFIBKNHBNNB)
		{
			DFDLGHHOFLP.Add(item.Key, item.Value);
		}
		HCHGLJGKCNC.Clear();
		IIJINCCFKNK.Clear();
		foreach (KeyValuePair<uint, HOGEADCPFMJ> item2 in oBJCMDFCGJH.GNFCOGGNDKE)
		{
			HCHGLJGKCNC.Add(item2.Key, item2.Value.CLNNKKGPLNE);
			IIJINCCFKNK.Add(item2.Key, item2.Value.MFGJLCBHDMG.ToList());
		}
		MBIGOJAEHGA.Clear();
		foreach (KeyValuePair<uint, uint> item3 in oBJCMDFCGJH.LPNHCNDAKJB)
		{
			MBIGOJAEHGA.Add(item3.Key, item3.Value);
		}
		KPCMPBNGIAI = oBJCMDFCGJH.HOLIBPEEAEM;
	}

	public void JHBPOFNNHEK(uint EMOAEIIAJCD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LDBIELPHEND lDBIELPHEND = new LDBIELPHEND();
		lDBIELPHEND.PHFCPKNENHD = EMOAEIIAJCD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lDBIELPHEND, JJKNCOLEFOO);
	}

	[Obsolete("Old Version Tutorial")]
	private void OGGDOEGACMG(MMONDOHLEJA FJIJPJEHALB)
	{
		DOIDNBFDGMO.Add(FJIJPJEHALB.BJHIGAPDGBP);
	}

	public float FCAEGBHBLLM(int PAPNJOHELJJ)
	{
		return 0f;
	}

	private void MCBIGJDDMOH(OJIIBGDIPCB FJIJPJEHALB)
	{
		if (FJIJPJEHALB.OCBKOKIHDOB == OJIIBGDIPCB.BLBDLHOIBIA.StepB)
		{
			IBNPHOPHKLC.POGGNNDBNJO(FJIJPJEHALB.ALGMICAGLAA);
		}
		else if (FJIJPJEHALB.OCBKOKIHDOB == OJIIBGDIPCB.BLBDLHOIBIA.Final)
		{
			IBNPHOPHKLC.FNLAHKENGAM(FJIJPJEHALB.PNLGLJCACPE);
		}
	}

	public bool PCIKJIPJHFM(uint FIKNIOEOJOJ)
	{
		IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(FIKNIOEOJOJ);
		if (dataById.PAPJDGEPNMB == 2)
		{
			if (FIKNIOEOJOJ == 4)
			{
				bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF);
				bool flag2 = false;
				foreach (uint item in dataById.GILKJABBCCK)
				{
					flag2 |= IMICCJEIDII(item);
				}
				return flag & flag2;
			}
			LoggerHelper.Error("只接收stageIndexId为4!!!");
			return false;
		}
		LoggerHelper.Error("只接收查询类型为2的StageIndexId!!!");
		return false;
	}

	public uint OPABFHLFEIO(uint FKCONNJNMAI)
	{
		uint result = 0u;
		if (MBIGOJAEHGA.TryGetValue(FKCONNJNMAI, out var value))
		{
			result = value;
		}
		return result;
	}

	public void DNMEBMEOAHJ(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ONFCHAMIIHM dKMPBDOFJNA = new ONFCHAMIIHM();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool DFDCJEJFMNG(uint IEIBFCDKJDK)
	{
		bool flag = false;
		List<AMOPPCKGGOC> list = LKPKEOCIFAI.JKCFPCCKEND.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			if (IEIBFCDKJDK == list.get_Item(i).IHCHOJFOAAJ)
			{
				flag = true;
				break;
			}
		}
		if (!flag || EDCBMGDOMME == null)
		{
			return true;
		}
		RepeatedField<uint> repeatedField = EDCBMGDOMME.JJJJFNFNCAI;
		for (int j = 0; j < repeatedField.Count; j++)
		{
			if (IEIBFCDKJDK == repeatedField[j])
			{
				return true;
			}
		}
		return false;
	}

	public void BCHDBKOLLHC(ushort HLFBECJGMPA, uint ILNHDCLEADE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EOCPIKCMEJB eOCPIKCMEJB = new EOCPIKCMEJB();
		eOCPIKCMEJB.KOIMMNKCGEE = HLFBECJGMPA;
		eOCPIKCMEJB.DLNMMODBIIJ = ILNHDCLEADE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eOCPIKCMEJB, JJKNCOLEFOO);
	}

	public bool PLCOCACAEEC()
	{
		JDENBPILABA jDENBPILABA = EEACBDHKFNO();
		if (jDENBPILABA == null)
		{
			return false;
		}
		FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(jDENBPILABA.PHFCPKNENHD);
		int count = dataById.PFDFBLLGMIF.Count;
		if (dataById.INDMMDHLCMO && KHKMMMPFIJG() >= (count - 1) * 4)
		{
			return true;
		}
		return false;
	}

	public string FHFPGGDDHCE()
	{
		return NJLJGIPKOMP.GALPPFGJDPA(OAHFAAMNMIG().MGILIJKDDPP());
	}

	public void JCLPDDOCEBG(KIKCLDAPMJK KAFAHOEACOA, uint MEPHPNNKMMM, uint ILNHDCLEADE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (NFGGEHOEKBI())
		{
			LPPEMIPOJIL lPPEMIPOJIL = new LPPEMIPOJIL();
			lPPEMIPOJIL.OFCHBADIANN = ((KAFAHOEACOA == KIKCLDAPMJK.Normal) ? MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB : MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final);
			if (KAFAHOEACOA == KIKCLDAPMJK.CustomBoss)
			{
				lPPEMIPOJIL.EAGMCKIKIIG = MEPHPNNKMMM;
			}
			lPPEMIPOJIL.DFFIODIDPOD = ILNHDCLEADE;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lPPEMIPOJIL, JJKNCOLEFOO);
		}
	}

	public void ILPANFNFHNB(uint PAPNJOHELJJ, uint GGLEPCBJPLK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<KMGAMKPNMOB>.Instance.OCMLNBLEIBA.MPCNKJNKGOL(0L);
		EFMIJDEJDJJ eFMIJDEJDJJ = new EFMIJDEJDJJ();
		eFMIJDEJDJJ.GICFPAGICGE = PAPNJOHELJJ;
		eFMIJDEJDJJ.DLNMMODBIIJ = GGLEPCBJPLK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eFMIJDEJDJJ, JJKNCOLEFOO);
	}

	public bool HPCAGCJFPHN(uint HLFBECJGMPA)
	{
		if (HLFBECJGMPA == 0)
		{
			return true;
		}
		uint num = MEIONPDFAGJ(HLFBECJGMPA);
		if (num == 0)
		{
			return false;
		}
		foreach (AFCKECHJEKA item in HOMJKCMHFCE.ABBDJGLAEJA(HLFBECJGMPA))
		{
			if (num < item.IHCHOJFOAAJ)
			{
				return false;
			}
		}
		return true;
	}

	public string MKDPGONENBK(string NDLPGCBHKBJ)
	{
		if (CJMKOOAOHJF == 0)
		{
			if (NDLPGCBHKBJ == "Img_SimCombatTutorialEntrance_")
			{
				return "Img_SimCombatTutorialReward_None";
			}
			return NDLPGCBHKBJ + "None";
		}
		return "Img_SimCombatTutorialEntrance_" + CJMKOOAOHJF.ToString("D2");
	}

	public void EAECDGDMKOE(EEPBPFMOIBO DCAPJGFNDFA)
	{
		uint key = LKPKEOCIFAI.EOBCIONHJNF.GetDataById(DCAPJGFNDFA.LIIDPALFCAF).DDEBGGPJONC;
		if (HCHGLJGKCNC.ContainsKey(key))
		{
			HCHGLJGKCNC.set_Item(key, DCAPJGFNDFA.LIIDPALFCAF);
		}
		else
		{
			HCHGLJGKCNC.Add(key, DCAPJGFNDFA.LIIDPALFCAF);
		}
	}

	public void GADEFDKIHJC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JAOMKJKFMLL dKMPBDOFJNA = new JAOMKJKFMLL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void IHAJKGHCJOL(uint OFJABDAKEHP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NFEMCDNPGLI nFEMCDNPGLI = new NFEMCDNPGLI();
		nFEMCDNPGLI.BJHIGAPDGBP = OFJABDAKEHP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nFEMCDNPGLI, JJKNCOLEFOO);
	}

	public void FAHOLNGGCCN(uint EMOAEIIAJCD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OHGKKHIJOOL oHGKKHIJOOL = new OHGKKHIJOOL();
		oHGKKHIJOOL.PHFCPKNENHD = EMOAEIIAJCD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oHGKKHIJOOL, JJKNCOLEFOO);
	}

	public uint GEHJNAJNBKI(uint JBNLGMDCFFI, uint NAJIIMOICOE)
	{
		if (!ILDFBPDAHIM.ContainsKey(JBNLGMDCFFI))
		{
			MLNEMAIHFAK(JBNLGMDCFFI);
		}
		if (!ILDFBPDAHIM.ContainsKey(JBNLGMDCFFI))
		{
			return 0u;
		}
		for (int i = 0; i < ILDFBPDAHIM.get_Item(JBNLGMDCFFI).Count; i++)
		{
			JOPIFKDFMPK jOPIFKDFMPK = ILDFBPDAHIM.get_Item(JBNLGMDCFFI).get_Item(i);
			if (NAJIIMOICOE == jOPIFKDFMPK.BJHIGAPDGBP)
			{
				if (i == ILDFBPDAHIM.get_Item(JBNLGMDCFFI).Count - 1)
				{
					return 0u;
				}
				return ILDFBPDAHIM.get_Item(JBNLGMDCFFI).get_Item(i + 1).BJHIGAPDGBP;
			}
		}
		return 0u;
	}

	public bool JDPIGONHDLL(uint OFJABDAKEHP)
	{
		return AMPJANBPBHF.Contains(OFJABDAKEHP);
	}

	private int ANKLLDLFKJB(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		if (!PCIKJIPJHFM(4u))
		{
			return 0;
		}
		return 1;
	}

	public void NIMDFBCIMCL(AMMFKDGCHEP OBEPKIONOOC)
	{
		IBHBCNOMGNM.set_Item((EAOCDGOHLLM)OBEPKIONOOC.NLCEOGLCJCH, OBEPKIONOOC.AANNPDJKDCL.ToList());
		NBBOMHNPHCL.set_Item((EAOCDGOHLLM)OBEPKIONOOC.NLCEOGLCJCH, (MKMCNLGKGJO)null);
		foreach (MKMCNLGKGJO item in OBEPKIONOOC.AANNPDJKDCL)
		{
			if (item.BJHIGAPDGBP == OBEPKIONOOC.BJHIGAPDGBP)
			{
				NBBOMHNPHCL.set_Item((EAOCDGOHLLM)OBEPKIONOOC.NLCEOGLCJCH, item);
				break;
			}
		}
	}

	public JDENBPILABA EEACBDHKFNO()
	{
		JDENBPILABA result = null;
		if (IIAIANNHIIN != null)
		{
			ICollection<JDENBPILABA> values = IIAIANNHIIN.Values;
			if (values != null && values.Count > 0)
			{
				result = IIAIANNHIIN.Values.First();
			}
		}
		return result;
	}

	public List<CPCBPKGPFOG> PCELCPBGECJ(uint PAPJDGEPNMB)
	{
		List<CPCBPKGPFOG> list = new List<CPCBPKGPFOG>();
		foreach (uint item in LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(PAPJDGEPNMB).FBCOBKDKNDG)
		{
			list.Add(LKPKEOCIFAI.NLLBDMOIFII.GetDataById(item));
		}
		list.Sort((CPCBPKGPFOG x, CPCBPKGPFOG y) => -x.JBLOGINNHDA.CompareTo(y.JBLOGINNHDA));
		return list;
	}

	private unsafe void KLMIFDAJCCO(CANAGLEKBPJ FJIJPJEHALB)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(195001), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(195002L).NHIJNFCHPLL), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, (object o) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void CKFCIGJEAEF(uint JIIPEPEMJPO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (NFGGEHOEKBI())
		{
			Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklyChallenge, JIIPEPEMJPO, JJKNCOLEFOO);
		}
	}

	public void AODFLFCAIBL(KIKCLDAPMJK KAFAHOEACOA, uint MEPHPNNKMMM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (NFGGEHOEKBI())
		{
			NFPMPHAHDDC nFPMPHAHDDC = new NFPMPHAHDDC();
			nFPMPHAHDDC.OFCHBADIANN = ((KAFAHOEACOA == KIKCLDAPMJK.Normal) ? MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB : MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final);
			if (KAFAHOEACOA == KIKCLDAPMJK.CustomBoss)
			{
				nFPMPHAHDDC.EAGMCKIKIIG = MEPHPNNKMMM;
			}
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nFPMPHAHDDC, JJKNCOLEFOO);
		}
	}

	public bool EBNAILBEKPO()
	{
		foreach (AJOLHIHCOCD item in LJNIHFKKHOL)
		{
			if (item.NCJGGAEGIEC && !item.EDLALKJILIH)
			{
				return true;
			}
		}
		return false;
	}

	public int DCEIMEGLODA(uint PAPJDGEPNMB, out int AKDGLKNCPEE, out int CKOJMDAONBB)
	{
		AKDGLKNCPEE = 0;
		CKOJMDAONBB = 0;
		int num = 0;
		List<IFJCCKIFPHC> list = EDAEPNMJCCI(PAPJDGEPNMB);
		if (list == null)
		{
			return num;
		}
		CKOJMDAONBB = list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).DCNCKLOKFJM != PNJFNFMIEAA.NotComplete)
			{
				num++;
			}
			if (list.get_Item(i).CEBFNMDHFAA)
			{
				AKDGLKNCPEE++;
			}
		}
		return num;
	}

	[Obsolete("Old Version Tutorial")]
	private void KAJIGHEDOIK(NJHNKCOABOB FJIJPJEHALB)
	{
		BDFHLEFNKMA = FJIJPJEHALB.AIKNNEHDGEG.AFMEPJCNMBN;
		DOIDNBFDGMO = FJIJPJEHALB.AIKNNEHDGEG.OOGENGEINNM;
		IAFJGBFIAOH = FJIJPJEHALB.AIKNNEHDGEG.KCHOIAEHLHO;
	}

	public int LKKCGHJFOKJ()
	{
		if (PLCOCACAEEC())
		{
			using IEnumerator<KeyValuePair<uint, JDENBPILABA>> enumerator = IIAIANNHIIN.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return (int)enumerator.Current.Value.MDDPNHHJHFK;
			}
		}
		return 0;
	}

	public void MBPJPLAACAL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IPOFNCEHKBI dKMPBDOFJNA = new IPOFNCEHKBI();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public List<OBNDPEFMLBD> PDDFAEPPAPA(uint IEIBFCDKJDK)
	{
		if (GHBCHFKCNHB.Count == 0)
		{
			AHIDMKJMJKG();
		}
		if (!GHBCHFKCNHB.ContainsKey(IEIBFCDKJDK))
		{
			LoggerHelper.Error($"尝试查找没有的simTypeId类型: {IEIBFCDKJDK}");
			return null;
		}
		return GHBCHFKCNHB.get_Item(IEIBFCDKJDK);
	}

	public uint IEIIONMPAGP()
	{
		uint num = 0u;
		if (IIAIANNHIIN != null)
		{
			foreach (KeyValuePair<uint, JDENBPILABA> item in IIAIANNHIIN)
			{
				if (!item.Value.IKHGOMOBBNC)
				{
					num++;
					break;
				}
			}
		}
		return num;
	}

	public void EKFANMIICBM(MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB PKLHLHFFCLD, uint FOMNMGMFCOC, uint PAPNJOHELJJ, uint AKNBEFCHJDP, bool HAEDHHEFILE = false)
	{
		StageOther stageOther = new StageOther();
		HNIHFNKKCHA hNIHFNKKCHA = new HNIHFNKKCHA();
		hNIHFNKKCHA.BJHIGAPDGBP = FOMNMGMFCOC;
		hNIHFNKKCHA.OFCHBADIANN = PKLHLHFFCLD;
		hNIHFNKKCHA.EAGMCKIKIIG = AKNBEFCHJDP;
		stageOther.Weekly = hNIHFNKKCHA;
		Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(PAPNJOHELJJ, HAEDHHEFILE, stageOther);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Chapters", JEBNLEOGJJD);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Chapters/StoryBattleStage", NNOOGCJADGK);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Chapters/SimResourceStageIndex", ANKLLDLFKJB);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Chapters/SimulateBattle", GFNMAMPJFEA);
		DNMBGNEOJPI();
	}

	public bool MDEMDFINAHI()
	{
		return NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionWeeklyCycle);
	}

	public uint JOKDPJBMPHC()
	{
		return OAHFAAMNMIG().EHAOFAOLLKH();
	}

	public MKMCNLGKGJO AHJKCLKLJCJ(EAOCDGOHLLM NAKOJHMLEDK)
	{
		if (!NBBOMHNPHCL.ContainsKey(NAKOJHMLEDK))
		{
			return null;
		}
		return NBBOMHNPHCL.get_Item(NAKOJHMLEDK);
	}

	public List<JOPIFKDFMPK> MLNEMAIHFAK(uint KHGIFNELEKF)
	{
		List<JOPIFKDFMPK> list = new List<JOPIFKDFMPK>();
		GIGHHLGHCEA dataById = LKPKEOCIFAI.PLDIPLFPECF.GetDataById(KHGIFNELEKF);
		List<uint> list2 = new List<uint>();
		foreach (uint item2 in dataById.PGBJFHGOOLP)
		{
			if (LKPKEOCIFAI.KBEKMLKIMEA.GetDataById(item2).CLNNKKGPLNE == 0)
			{
				list2.Add(item2);
				break;
			}
		}
		int num = 0;
		while (list2.Count < dataById.PGBJFHGOOLP.Count)
		{
			if (num >= list2.Count)
			{
				return list;
			}
			list2.Add(DOCPJFECHPB.get_Item(list2.get_Item(num)));
			num++;
		}
		foreach (uint item3 in list2)
		{
			JOPIFKDFMPK item = new JOPIFKDFMPK(LKPKEOCIFAI.KBEKMLKIMEA.GetDataById(item3));
			list.Add(item);
		}
		ILDFBPDAHIM.set_Item(KHGIFNELEKF, list);
		return list;
	}

	public int OPNOALGLBCO()
	{
		List<JOPIFKDFMPK> list = new List<JOPIFKDFMPK>();
		foreach (FAEHAADGHNP item in LKPKEOCIFAI.JGEBGIIMNHD.GetList())
		{
			List<DDGLJAGIPOG> list2 = Singleton<KILGDGPEMBF>.Instance.DIFIJAHBGON(item.IHCHOJFOAAJ);
			for (int i = 0; i < list2.Count; i++)
			{
				foreach (JOPIFKDFMPK item2 in list2.get_Item(i).AEALDJOMLFG())
				{
					if (item2.ANCLLGMIGPE)
					{
						list.Add(item2);
					}
				}
			}
		}
		return list.Count;
	}

	public bool GLHDCCACIMI(uint JDHFDOCGBMJ)
	{
		List<IFJCCKIFPHC> list = EDAEPNMJCCI(JDHFDOCGBMJ);
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			IFJCCKIFPHC iFJCCKIFPHC = list.get_Item(i);
			if (iFJCCKIFPHC.PNPKGJGDIMB && !iFJCCKIFPHC.CEBFNMDHFAA)
			{
				return true;
			}
		}
		return false;
	}

	public bool PDGBNAGGECM()
	{
		return false;
	}

	public uint MEIONPDFAGJ(uint FKCONNJNMAI)
	{
		uint value = 0u;
		HCHGLJGKCNC.TryGetValue(FKCONNJNMAI, out value);
		return value;
	}

	public int IGIFFFCLGGO()
	{
		return OAHFAAMNMIG().ALHOEGLGBIO;
	}

	public bool ANIMFDKLFLF()
	{
		if (NAOPGHGDBLK())
		{
			return true;
		}
		foreach (AJOLHIHCOCD item in LJNIHFKKHOL)
		{
			if (item.EMAFBBDHPEB())
			{
				return true;
			}
			if (!item.FNLGCMJABCJ)
			{
				continue;
			}
			foreach (DDGLJAGIPOG item2 in DIFIJAHBGON(item.BJHIGAPDGBP))
			{
				if (item2.FGKFLEPAMKK())
				{
					return true;
				}
			}
		}
		foreach (KeyValuePair<uint, AJOLHIHCOCD> item3 in JHCIOGGJBOA)
		{
			if (GOGKCJDDHJB(item3.Key) && item3.Value.NCJGGAEGIEC && !item3.Value.EDLALKJILIH)
			{
				return true;
			}
		}
		foreach (KeyValuePair<uint, List<DDGLJAGIPOG>> item4 in IAHKKECJKKL)
		{
			if (!GOGKCJDDHJB(item4.Key))
			{
				continue;
			}
			foreach (DDGLJAGIPOG item5 in item4.Value)
			{
				uint num = item5.JKBFIAPPDKF.CDDHKLFMIPN;
				List<uint> list = item5.HADNAMMMMMK();
				if (num != 0 && num <= list.Count && !item5.EDLALKJILIH)
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<uint> FMCCLCADCJA(uint FKCONNJNMAI)
	{
		List<uint> value = null;
		IIJINCCFKNK.TryGetValue(FKCONNJNMAI, out value);
		return value;
	}

	public void PEBEHADOMOH(uint EMOAEIIAJCD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BIFFOBEGILM bIFFOBEGILM = new BIFFOBEGILM();
		bIFFOBEGILM.PHFCPKNENHD = EMOAEIIAJCD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bIFFOBEGILM, JJKNCOLEFOO);
	}

	private int GFNMAMPJFEA(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		if (!LGKGBIEGBOA())
		{
			return 0;
		}
		return 1;
	}

	public int MILPBPMDAIB(uint MMKGADMBFAA, uint AFDKIKMNAHL, uint GEGHENLENEF)
	{
		if (IIAIANNHIIN.TryGetValue(AFDKIKMNAHL, out var value))
		{
			LOMLPPMLFJB dataById = LKPKEOCIFAI.FBLJGIGHLOF.GetDataById(MMKGADMBFAA);
			int num = GMNKIEGONGM(AFDKIKMNAHL);
			int count = dataById.CJMOHNKPPKA.Count;
			bool flag = GEGHENLENEF <= count;
			uint num2 = dataById.CJMOHNKPPKA[(int)(GEGHENLENEF - 1)];
			if ((num >= num2) & flag)
			{
				RepeatedField<uint> repeatedField = value.PLDIIMJJKNK;
				if (repeatedField != null)
				{
					if (repeatedField.Contains(num2))
					{
						return 2;
					}
					return 1;
				}
				return 1;
			}
			return 0;
		}
		return 0;
	}

	private void DADNHEINPDG(LKKEDIHHLCP IALCNEAMIKK)
	{
		BEJILJJLIDI.Clear();
		FBGADLCOCNN.Clear();
		JEAIAILEHOH.Clear();
		for (int i = 0; i < IALCNEAMIKK.GNFCOGGNDKE.Count; i++)
		{
			BEJILJJLIDI.Add(IALCNEAMIKK.GNFCOGGNDKE[i]);
			FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(IALCNEAMIKK.GNFCOGGNDKE[i].PHFCPKNENHD);
			if (dataById != null && dataById.NIGNAOPNOIE == 1)
			{
				JEAIAILEHOH.Add(IALCNEAMIKK.GNFCOGGNDKE[i]);
			}
			else
			{
				FBGADLCOCNN.Add(IALCNEAMIKK.GNFCOGGNDKE[i]);
			}
		}
	}

	public void FPJJPPBMFGD(FPMEMJGMAJF JJKNCOLEFOO = null, uint OAENJCJJELG = 0u)
	{
		ABEIDJPOAKO aBEIDJPOAKO = new ABEIDJPOAKO();
		if (OAENJCJJELG == 0)
		{
			aBEIDJPOAKO.PFINJNBFBFG = IBNPHOPHKLC.KNPGPGKIGOM.BJHIGAPDGBP;
		}
		else
		{
			aBEIDJPOAKO.PFINJNBFBFG = OAENJCJJELG;
		}
		aBEIDJPOAKO.DLEKOMJHMGP = 0u;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aBEIDJPOAKO, JJKNCOLEFOO);
	}

	public Sprite KLAOCLPABEI()
	{
		return APCFNMEIDEM.JDOODAFMHIC(NAOFBGGNHAD());
	}

	public uint JAJBJDOKMDC()
	{
		return OBKJIACIHBE;
	}

	public uint NFOPBPGIPPJ(uint JDIOPLGDMBD)
	{
		uint result = 0u;
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(JDIOPLGDMBD);
		if (dataById != null)
		{
			result = dataById.CBLHHMLLKCE;
		}
		return result;
	}

	public uint CIPFMKBDCLF()
	{
		if (IBNPHOPHKLC == null || IBNPHOPHKLC.ONOJMFBFPFL == null || IBNPHOPHKLC.ONOJMFBFPFL.BCOPOLNMIFO == null)
		{
			return 0u;
		}
		using (IEnumerator<KeyValuePair<uint, uint>> enumerator = IBNPHOPHKLC.ONOJMFBFPFL.BCOPOLNMIFO.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.Key;
			}
		}
		return 0u;
	}

	public void LAKGANELMGM(FPMEMJGMAJF JJKNCOLEFOO = null, uint OAENJCJJELG = 0u)
	{
		FPOLBOHKMKI fPOLBOHKMKI = new FPOLBOHKMKI();
		if (OAENJCJJELG == 0)
		{
			fPOLBOHKMKI.PFINJNBFBFG = IBNPHOPHKLC.KNPGPGKIGOM.BJHIGAPDGBP;
		}
		else
		{
			fPOLBOHKMKI.PFINJNBFBFG = OAENJCJJELG;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fPOLBOHKMKI, JJKNCOLEFOO);
	}

	public int MNEMNDAEAIN()
	{
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(NAOFBGGNHAD(), 0L);
	}

	public void BAEEPFFPDJG(PAIGPGJDIHE DCAPJGFNDFA)
	{
		MPFNIIIBKHI = DCAPJGFNDFA.GNFCOGGNDKE;
		IIAIANNHIIN = MPFNIIIBKHI.LJBOEJAMFPH;
		if (IIAIANNHIIN == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, JDENBPILABA> item in IIAIANNHIIN)
		{
			if (item.Value.BFNMHCFDELN == AEJILDMIJJK.FinishTwo)
			{
				JHBPOFNNHEK(item.Key);
			}
		}
	}

	public void JFMIHOBFDJO(HDLFCIHAHMJ FHCONGBFCAK)
	{
		if (FHCONGBFCAK.MDOEPDEILIN != null)
		{
			BLEKKLAMJNE.JIMPPIBOEHI(FHCONGBFCAK.MDOEPDEILIN);
			OGHDIAHNLPL.Dequeue().JIMPPIBOEHI(FHCONGBFCAK.MDOEPDEILIN);
		}
	}

	public void LCLACADAFAJ(KIKCLDAPMJK KAFAHOEACOA, uint MEPHPNNKMMM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (NFGGEHOEKBI())
		{
			NLMOJPFONCB nLMOJPFONCB = new NLMOJPFONCB();
			nLMOJPFONCB.OFCHBADIANN = ((KAFAHOEACOA == KIKCLDAPMJK.Normal) ? MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB : MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final);
			nLMOJPFONCB.EAGMCKIKIIG = MEPHPNNKMMM;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nLMOJPFONCB, JJKNCOLEFOO);
		}
	}

	public void ELIPKBOEGBO(MJEFAGEGNDM HLEAMBIIOOP)
	{
		if (HLEAMBIIOOP.GNDLPDGPEAF.Count > 0)
		{
			IBNPHOPHKLC.JAFEFLKDDDK(HLEAMBIIOOP);
		}
	}

	public void CLIMKFBIOFM(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FHDCFOLLMIA dKMPBDOFJNA = new FHDCFOLLMIA();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool FIHBBJAHPIM()
	{
		if (EDCBMGDOMME == null)
		{
			return false;
		}
		MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(24L);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.AKJFLNJEBCF != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF))
		{
			return false;
		}
		if (IBNPHOPHKLC == null || IBNPHOPHKLC.ONOJMFBFPFL == null || IBNPHOPHKLC.IJDMPPPNHAP == null)
		{
			return false;
		}
		if (!IBNPHOPHKLC.NFGGEHOEKBI())
		{
			return false;
		}
		if (IBNPHOPHKLC.HOMGLMGCJGP())
		{
			return true;
		}
		if (IBNPHOPHKLC.HOMAFKDAAOJ())
		{
			return true;
		}
		return false;
	}

	public string EMABPNIMCMC(string NDLPGCBHKBJ)
	{
		if (NGAMFJNPIPD == 0)
		{
			if (NDLPGCBHKBJ == "Img_SimCombatTutorialEntrance_")
			{
				return "Img_SimCombatTutorialReward_None";
			}
			return NDLPGCBHKBJ + "None";
		}
		return NDLPGCBHKBJ + NGAMFJNPIPD.ToString("D2");
	}

	private void IONLHHEAEPI(IJBPCAIOFBO FJIJPJEHALB)
	{
		if (FJIJPJEHALB.KAFGDGPOAGL != null && FJIJPJEHALB.KAFGDGPOAGL.CPFILCALLPE != null)
		{
			MENKJHKDAGA = FJIJPJEHALB.KAFGDGPOAGL.CPFILCALLPE.PAGECEJFOIE;
		}
		else
		{
			MENKJHKDAGA = 0u;
		}
	}

	public int BJFDKDPGIEL()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private void FBEGIIIIDLD(DOHKIJLODGD FJIJPJEHALB)
	{
		if (!NDIGAGFMLEC.Contains(FJIJPJEHALB.HLGOBEKGCCA))
		{
			NDIGAGFMLEC.Add(FJIJPJEHALB.HLGOBEKGCCA);
		}
	}

	public void FMEEHEEGIHF(AJANIEJBLOM DCAPJGFNDFA)
	{
		IIAIANNHIIN = DCAPJGFNDFA.LJBOEJAMFPH;
		Singleton<MessageSystemEx>.Instance.SendMessage(1800u, null);
	}

	public bool EPFDPEIEDBM()
	{
		bool result = false;
		if (IIAIANNHIIN != null && IIAIANNHIIN.Values.Count > 0)
		{
			result = IIAIANNHIIN.Values.First().IKHGOMOBBNC;
		}
		else
		{
			LoggerHelper.Error("没有扩编战相关信息！！！！！！！！！！！");
		}
		return result;
	}

	public bool NJCBELOIEMK(uint OIHAJBBEDBJ)
	{
		foreach (FAEHAADGHNP item in LKPKEOCIFAI.JGEBGIIMNHD.GetList())
		{
			foreach (DDGLJAGIPOG item2 in DIFIJAHBGON(item.IHCHOJFOAAJ))
			{
				foreach (JOPIFKDFMPK item3 in item2.EPNOAJKPMFH)
				{
					if (item3.JKBFIAPPDKF.FPGCDAAIPMG != 0 && OIHAJBBEDBJ == item3.JKBFIAPPDKF.BJHIGAPDGBP && item3.ANCLLGMIGPE)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void MBHAOEBBMOE()
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_sim_battle_tutorial", 1);
	}

	public void DACBMJGCAPK()
	{
		JELBJONPGEB();
	}

	public Sprite HJEEMICGFFO()
	{
		return APCFNMEIDEM.AHPLGKIEBKA("SimCombatWeekly", OAHFAAMNMIG().IJDMPPPNHAP.LBIOJBOFFIC);
	}

	public void MBEGAFIGPKD(ADCPLGJOENN DCAPJGFNDFA)
	{
		if (!IIJINCCFKNK.ContainsKey(DCAPJGFNDFA.HLGOBEKGCCA))
		{
			IIJINCCFKNK.Add(DCAPJGFNDFA.HLGOBEKGCCA, new List<uint>());
		}
		if (!IIJINCCFKNK.ContainsKey(DCAPJGFNDFA.HLGOBEKGCCA))
		{
			return;
		}
		foreach (uint item in DCAPJGFNDFA.FNBBNBMIJLN)
		{
			if (!IIJINCCFKNK.get_Item(DCAPJGFNDFA.HLGOBEKGCCA).Contains(item))
			{
				IIJINCCFKNK.get_Item(DCAPJGFNDFA.HLGOBEKGCCA).Add(item);
			}
		}
	}

	public void HMIDFHLNMPG(uint EBOECFBDJOD)
	{
		PPMEDKKEMKC = EBOECFBDJOD;
	}

	public int ACLPLDLDCEM(uint FKCONNJNMAI)
	{
		int result = 0;
		if (DFDLGHHOFLP.TryGetValue(FKCONNJNMAI, out var value))
		{
			result = (int)value;
		}
		return result;
	}

	public void LOABOHKNLCK(GNBDGLMGCGE DCAPJGFNDFA)
	{
		if (MBIGOJAEHGA.ContainsKey(DCAPJGFNDFA.GICFPAGICGE))
		{
			MBIGOJAEHGA.set_Item(DCAPJGFNDFA.GICFPAGICGE, DCAPJGFNDFA.DLNMMODBIIJ);
		}
		else
		{
			MBIGOJAEHGA.Add(DCAPJGFNDFA.GICFPAGICGE, DCAPJGFNDFA.DLNMMODBIIJ);
		}
		OJMFDCDMILN.Clear();
		foreach (CIPNJNHFNCC.AALEKPINFDK.DFDIKPNIIPF item in DCAPJGFNDFA.OJAKCAPLHAF.OJAKCAPLHAF.DGBHBMJONMJ)
		{
			if (OJMFDCDMILN.ContainsKey(item.PGCIBMAGMCI))
			{
				OJMFDCDMILN.get_Item(item.PGCIBMAGMCI).AddRange(item.HKHNLAKKMGC);
			}
			else
			{
				OJMFDCDMILN.Add(item.PGCIBMAGMCI, item.HKHNLAKKMGC);
			}
		}
		KPCMPBNGIAI += DCAPJGFNDFA.DLNMMODBIIJ;
	}

	public bool IMICCJEIDII(uint BOOGEHJAJCE)
	{
		MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(BOOGEHJAJCE);
		if (dataById == null)
		{
			return false;
		}
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF);
		string key = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ResourcesStage" + dataById.IHCHOJFOAAJ;
		if (flag)
		{
			return PlayerPrefs.GetInt(key, 0) != 1;
		}
		return false;
	}

	private int JEBNLEOGJJD(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		if (OFODEDLMNFH())
		{
			return 1;
		}
		int num = NNOOGCJADGK(CHLOOJCBMLD);
		if (num > 0)
		{
			return num;
		}
		int num2 = ANKLLDLFKJB(CHLOOJCBMLD);
		if (num2 > 0)
		{
			return num2;
		}
		int num3 = GFNMAMPJFEA(CHLOOJCBMLD);
		if (num3 <= 0)
		{
			return 0;
		}
		return num3;
	}

	public int KEMCBHIADKE()
	{
		JDENBPILABA jDENBPILABA = EEACBDHKFNO();
		if (jDENBPILABA == null)
		{
			return 40;
		}
		FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(jDENBPILABA.PHFCPKNENHD);
		if (dataById == null)
		{
			return 40;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < dataById.IKAOMALKKKF.Count; i++)
		{
			AGBKCNCFBLL dataById2 = LKPKEOCIFAI.BGDNBADELOB.GetDataById(dataById.IKAOMALKKKF[i]);
			if (dataById2 == null)
			{
				continue;
			}
			int num3 = 0;
			for (int j = 0; j < dataById2.OBADNIKPGMD.Count; j++)
			{
				JCCMMKKEOCC dataById3 = LKPKEOCIFAI.DFOKJLDEGBM.GetDataById(dataById2.OBADNIKPGMD[j]);
				if (dataById3 != null && num3 < dataById3.CBLHHMLLKCE)
				{
					num3 = (int)dataById3.CBLHHMLLKCE;
				}
			}
			num2 += num3;
		}
		if (dataById.OEJCLMEEFIP != 0 && num2 > (int)dataById.OEJCLMEEFIP)
		{
			num2 = (int)dataById.OEJCLMEEFIP;
		}
		num += num2;
		for (int k = 0; k < dataById.FBAPPMJNHPI.Count; k++)
		{
			AGBKCNCFBLL dataById4 = LKPKEOCIFAI.BGDNBADELOB.GetDataById(dataById.FBAPPMJNHPI[k]);
			if (dataById4 == null)
			{
				continue;
			}
			int num4 = 0;
			for (int l = 0; l < dataById4.OBADNIKPGMD.Count; l++)
			{
				JCCMMKKEOCC dataById5 = LKPKEOCIFAI.DFOKJLDEGBM.GetDataById(dataById4.OBADNIKPGMD[l]);
				if (dataById5 != null && num4 < dataById5.CBLHHMLLKCE)
				{
					num4 = (int)dataById5.CBLHHMLLKCE;
				}
			}
			num += num4;
		}
		return num;
	}

	public LOMLPPMLFJB BAKENJCBIMI(uint AFDKIKMNAHL)
	{
		LOMLPPMLFJB result = null;
		if (IIAIANNHIIN != null && IIAIANNHIIN.TryGetValue(AFDKIKMNAHL, out var value))
		{
			uint num = value.EGMICGKCMMH;
			_ = value.JDKOBKHPMNP;
			if (num != 0)
			{
				RepeatedField<uint> repeatedField = LKPKEOCIFAI.OLOCHPFLEGH.GetDataById(num)?.BJHIGAPDGBP;
				if (repeatedField != null)
				{
					uint num2 = repeatedField[0];
					result = LKPKEOCIFAI.FBLJGIGHLOF.GetDataById(num2);
				}
			}
			else
			{
				result = LKPKEOCIFAI.FBLJGIGHLOF.GetDataById(2L);
			}
		}
		return result;
	}

	public Tuple<long, long, int> CCOEOCFABEM()
	{
		IDOKMKAAFBL iDOKMKAAFBL = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<IDOKMKAAFBL>();
		PLDNADKNAIA.Clear();
		iDOKMKAAFBL.CIJKMGCPJOM(ref PLDNADKNAIA);
		long num = 0L;
		long num2 = 0L;
		foreach (AMPKFGEEPJM pLDNADKNAIum in PLDNADKNAIA)
		{
			if (pLDNADKNAIum.HLMBOHLBBIN())
			{
				num += pLDNADKNAIum.LKCPDBKPLDG(PGGJOLMPBDN.Damage);
				num2 += pLDNADKNAIum.LKCPDBKPLDG(PGGJOLMPBDN.BeDamage);
			}
		}
		int item = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.MFHPALHOEEK.EJJHKBHIGPH;
		return new Tuple<long, long, int>(num, num2, item);
	}

	public void DOFFMCOGLEO(AMMFKDGCHEP OBEPKIONOOC)
	{
		NIMDFBCIMCL(OBEPKIONOOC);
		if (OBEPKIONOOC.NLCEOGLCJCH == 1 && IBNPHOPHKLC != null)
		{
			IBNPHOPHKLC.DGHOOJPNBPD();
		}
		else if (OBEPKIONOOC.NLCEOGLCJCH == 2)
		{
			Singleton<IPEDFCLPJCD>.Instance.GHGILLEHCGO();
		}
		else if (OBEPKIONOOC.NLCEOGLCJCH == 12)
		{
			Singleton<HNKJJLDNLFI>.Instance.BFDDLMIANIM = (int)OBEPKIONOOC.BJHIGAPDGBP;
		}
		CBHMHAPILKD = null;
		foreach (MKMCNLGKGJO item in OBEPKIONOOC.AANNPDJKDCL)
		{
			if (item.BJHIGAPDGBP == OBEPKIONOOC.BJHIGAPDGBP)
			{
				CBHMHAPILKD = item;
				break;
			}
		}
	}

	public bool IGEOKNILOCF(OBNDPEFMLBD DMLAAAJAFLL)
	{
		bool flag = LLOMPMPKCEL(DMLAAAJAFLL);
		bool flag2 = CKGDAKEKHOD(DMLAAAJAFLL);
		return flag & flag2;
	}

	public void LKLNFMCJFAH(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HMMDBHIFDKG dKMPBDOFJNA = new HMMDBHIFDKG();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void EPDAPDMKJAD(KIKCLDAPMJK KAFAHOEACOA, uint MEPHPNNKMMM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EPDAPDMKJAD((KAFAHOEACOA == KIKCLDAPMJK.Normal) ? MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB : MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final, MEPHPNNKMMM, JJKNCOLEFOO);
	}

	public int GMNKIEGONGM(uint AFDKIKMNAHL)
	{
		int num = 0;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(AFDKIKMNAHL)?.PFDFBLLGMIF;
		if (repeatedField != null)
		{
			int count = repeatedField.Count;
			for (int i = 0; i < count; i++)
			{
				uint num2 = repeatedField[i];
				IILCJCLDEJN dataById = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(num2);
				if (dataById != null)
				{
					uint iHCHOJFOAAJ = dataById.FGFDEEDIBAO;
					OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(iHCHOJFOAAJ, NOFFPLPFIDD: false);
					if (oJKLJBHFLLF != null)
					{
						num += Singleton<ANLAMDLLMCM>.Instance.DICEOAAEAID((int)oJKLJBHFLLF.ILCLKEOEEBF);
					}
				}
			}
		}
		return num;
	}

	public AJOLHIHCOCD CNOGNNHKPJG(uint OFJABDAKEHP)
	{
		if (LJNIHFKKHOL.Count == 0)
		{
			LoggerHelper.Error("GetSimBattleTeachingSectionById error sectionDataList is null");
			return null;
		}
		StcTableDataMap<FAEHAADGHNP> stcTableDataMap = LKPKEOCIFAI.JGEBGIIMNHD;
		if (stcTableDataMap.GetDataById(OFJABDAKEHP).BJHIGAPDGBP == 0)
		{
			LoggerHelper.Error($"GetSimBattleTeachingSectionById error sectionId:{OFJABDAKEHP}");
			return null;
		}
		if (!JHCIOGGJBOA.ContainsKey(OFJABDAKEHP))
		{
			FAEHAADGHNP dataById = stcTableDataMap.GetDataById(OFJABDAKEHP);
			AJOLHIHCOCD aJOLHIHCOCD = new AJOLHIHCOCD(dataById);
			JHCIOGGJBOA[dataById.IHCHOJFOAAJ] = aJOLHIHCOCD;
			LJNIHFKKHOL.Add(aJOLHIHCOCD);
		}
		return JHCIOGGJBOA[OFJABDAKEHP];
	}

	public int KDLHEGJGMFH()
	{
		return (int)OAHFAAMNMIG().ONOJMFBFPFL.BNMOFKOHMOO;
	}

	public bool HLPAGGGLMJJ(uint JBNLGMDCFFI)
	{
		return NDIGAGFMLEC.Contains(JBNLGMDCFFI);
	}

	public bool NAOPGHGDBLK()
	{
		int num = HNPDKPBBNJF.PKJPHFKJKFG(IPJEBGDPLAL.TutorialStage);
		FAOEEJDPKPM dataById = LKPKEOCIFAI.DOMKPKGMFMO.GetDataById(num);
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF))
		{
			return false;
		}
		if (GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_sim_battle_tutorial") == 0)
		{
			return true;
		}
		return false;
	}

	public void HEGLLDLNPMH(DKNDJMLHJBB NKFDNGBPHHO)
	{
		OBKJIACIHBE = NKFDNGBPHHO.GNFCOGGNDKE.JILCHALKDEI;
	}

	private void LFOGDDGJOHD(JCMOCJFAELF FJIJPJEHALB)
	{
		if (NGAMFJNPIPD != FJIJPJEHALB.PCEEDOAOMNP)
		{
			CJMKOOAOHJF = NGAMFJNPIPD;
			NGAMFJNPIPD = FJIJPJEHALB.PCEEDOAOMNP;
			PAEKNCFDEKI = false;
		}
	}

	public bool CKGDAKEKHOD(OBNDPEFMLBD DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			LoggerHelper.Error("SimCombatResourceData is null!");
			return false;
		}
		return Singleton<AccountNetCmdHandler>.Instance.GetLevel() >= DMLAAAJAFLL.LBMALCOBPLO;
	}

	public bool CMFEMJGEAOH(uint IHCHOJFOAAJ)
	{
		return DOIDNBFDGMO.Contains(IHCHOJFOAAJ);
	}

	private void JBLLPJCGEFN(KHDJNGCPBPB FJIJPJEHALB)
	{
		IBNPHOPHKLC.DDNJGLMIDJG(FJIJPJEHALB.OFCHBADIANN, FJIJPJEHALB.EAGMCKIKIIG);
	}

	private void DFJFEFHMEHM(DIKGPMFLBJO FJIJPJEHALB)
	{
		if (FJIJPJEHALB.AIKNNEHDGEG != null)
		{
			NGAMFJNPIPD = FJIJPJEHALB.AIKNNEHDGEG.PCEEDOAOMNP;
			CJMKOOAOHJF = FJIJPJEHALB.AIKNNEHDGEG.PCEEDOAOMNP;
			AMPJANBPBHF = new List<uint>(FJIJPJEHALB.AIKNNEHDGEG.GBLGPAJPDBB);
			NDIGAGFMLEC = new List<uint>(FJIJPJEHALB.AIKNNEHDGEG.ELPPIMDKJFL);
			GMNPEGMNAKN();
		}
	}

	public int DPNHHMCGAOC()
	{
		JDENBPILABA jDENBPILABA = Singleton<KILGDGPEMBF>.Instance.EEACBDHKFNO();
		uint num = 0u;
		if (jDENBPILABA != null)
		{
			num = jDENBPILABA.PFINJNBFBFG;
		}
		int result = 0;
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num, ignoreEmpty: true);
		if (dataById != null)
		{
			result = (int)dataById.DPNEGCDHJHI;
		}
		return result;
	}

	public void GEHCBBICKLB(ushort HLFBECJGMPA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HGPIIANFHCL hGPIIANFHCL = new HGPIIANFHCL();
		hGPIIANFHCL.LIIDPALFCAF = HLFBECJGMPA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hGPIIANFHCL, JJKNCOLEFOO);
	}

	public void BLDNIILBLEA(DBDNABMHFIF DCAPJGFNDFA)
	{
		if (IIAIANNHIIN.TryGetValue(DCAPJGFNDFA.PHFCPKNENHD, out var value))
		{
			value.PLDIIMJJKNK.Add(DCAPJGFNDFA.PLDIIMJJKNK);
		}
		else
		{
			LoggerHelper.Error("怎么会没找到对应的id呢?是不是时间过了");
		}
	}
}
