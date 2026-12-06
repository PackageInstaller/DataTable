using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;

public class BNCAOIBMLMO : global::IDMLPJNFGGC<BNCAOIBMLMO>
{
	public struct JIEGCODFJCK
	{
		public uint GLMHFKJLMDP;

		public List<uint> JBMMCODIEGF;
	}

	[CompilerGenerated]
	private sealed class GPIKIAEHOMJ
	{
		public RepeatedField<uint> completedIds;

		public Func<uint, bool> _003C_003E9__1;

		public GPIKIAEHOMJ()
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

		internal bool FBCGPABLHDK(uint _id)
		{
			return completedIds.Contains(_id);
		}
	}

	private MapField<uint, CLKILLAOIBE> HGGOKMHCPGA = new MapField<uint, CLKILLAOIBE>();

	public uint PNFGEJOBMDL;

	public const string FPFLAALCLCN = "Amo3D_{0}_FirstUnlockTask_{1}";

	public const string LIDEOBANFOC = "Amo3D_FirstDaily_{0}";

	private bool BKIEFPDBBOL;

	public uint EHOAAJOFOMF;

	public uint LOONMFJGDJG;

	private bool CCFPDJBKFBM;

	[CompilerGenerated]
	private INFPEFNEJMB CCADLJPBGIC__BackingField;

	[CompilerGenerated]
	private AOCNCHBALPK MIAOMNJFKKH__BackingField;

	[CompilerGenerated]
	private Dictionary<uint, KGMCKCGNLHH> OKMGGCPDLBH__BackingField = new Dictionary<uint, KGMCKCGNLHH>();

	[CompilerGenerated]
	private List<KGMCKCGNLHH> CIJNOLOFGLF__BackingField = new List<KGMCKCGNLHH>();

	[CompilerGenerated]
	private List<uint> GNOEACEGDDC__BackingField = new List<uint>();

	[CompilerGenerated]
	private List<uint> BMIPEIKBGFB__BackingField = new List<uint>();

	[CompilerGenerated]
	private List<uint> HPAIHGNPIGO__BackingField = new List<uint>();

	[CompilerGenerated]
	private List<uint> ELPIPEHFKBC__BackingField = new List<uint>();

	[CompilerGenerated]
	private Dictionary<uint, BGJNMJNAADG> HJLGLINOEOA__BackingField = new Dictionary<uint, BGJNMJNAADG>();

	private bool NGHGIDGGNJP;

	public const string FHKIEGBIDIF = "Amo3DItemNew_{0}";

	public const string JMJEFCKLOLE = "Amo3DItemLeftTabClicked";

	public bool CPJGDLIENFE => CCFPDJBKFBM;

	public INFPEFNEJMB JGDDGEHGAFD
	{
		[CompilerGenerated]
		get
		{
			return CCADLJPBGIC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CCADLJPBGIC__BackingField = value;
		}
	}

	public AOCNCHBALPK AOAENLOMIHA
	{
		[CompilerGenerated]
		get
		{
			return MIAOMNJFKKH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MIAOMNJFKKH__BackingField = value;
		}
	}

	public Dictionary<uint, KGMCKCGNLHH> OHJFAPEJMAJ
	{
		[CompilerGenerated]
		get
		{
			return OKMGGCPDLBH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OKMGGCPDLBH__BackingField = value;
		}
	}

	public List<KGMCKCGNLHH> KCMKCHNBNOJ
	{
		[CompilerGenerated]
		get
		{
			return CIJNOLOFGLF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CIJNOLOFGLF__BackingField = value;
		}
	}

	public List<uint> JJHLDJAOBEJ
	{
		[CompilerGenerated]
		get
		{
			return GNOEACEGDDC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNOEACEGDDC__BackingField = value;
		}
	}

	public List<uint> OHEBLLNOIKM
	{
		[CompilerGenerated]
		get
		{
			return BMIPEIKBGFB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BMIPEIKBGFB__BackingField = value;
		}
	}

	public List<uint> FGBMOCJPJBP
	{
		[CompilerGenerated]
		get
		{
			return HPAIHGNPIGO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HPAIHGNPIGO__BackingField = value;
		}
	}

	public List<uint> MDNKBACHGFO
	{
		[CompilerGenerated]
		get
		{
			return ELPIPEHFKBC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ELPIPEHFKBC__BackingField = value;
		}
	}

	public Dictionary<uint, BGJNMJNAADG> JFGKBJCHKBP
	{
		[CompilerGenerated]
		get
		{
			return HJLGLINOEOA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HJLGLINOEOA__BackingField = value;
		}
	}

	public void GLNEEEGKLBG()
	{
		PGCDLFJOLEL.JLMFMPLFJFL("Amo3DItemLeftTabClicked", 0, null);
	}

	public void PNAIMMKAJPN(uint JDOAEINPJFL, uint JBMMCODIEGF, uint LCOENBNFJBE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BCNIPBIHNAJ bCNIPBIHNAJ = new BCNIPBIHNAJ();
		bCNIPBIHNAJ.KPHCPDGPJBC = JDOAEINPJFL;
		bCNIPBIHNAJ.OMKFJOMLLLP = JBMMCODIEGF;
		bCNIPBIHNAJ.OMLLHNECHED = LCOENBNFJBE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bCNIPBIHNAJ, JJKNCOLEFOO);
	}

	public static uint NCALNEMIPMI(uint JDOAEINPJFL, uint JBMMCODIEGF)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.GMIOIHFKOLO(JDOAEINPJFL, JBMMCODIEGF))
		{
			return 0u;
		}
		return 1u;
	}

	public bool FECCAJJNBMA(uint BBADBPKMNDA)
	{
		if (HGGOKMHCPGA.TryGetValue(BBADBPKMNDA, out var value))
		{
			return value.JEGNIPDNBCJ;
		}
		return false;
	}

	private void PPNBBKEFDOB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			return;
		}
		GAIGLBELALP gAIGLBELALP = (GAIGLBELALP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (CPJGDLIENFE)
		{
			if (JFGKBJCHKBP.ContainsKey(gAIGLBELALP.HGDCIDANMCL))
			{
				JFGKBJCHKBP.set_Item(gAIGLBELALP.HGDCIDANMCL, gAIGLBELALP.FEFNOHGFJBP);
			}
			else
			{
				JFGKBJCHKBP.Add(gAIGLBELALP.HGDCIDANMCL, gAIGLBELALP.FEFNOHGFJBP);
			}
			PNMGBEFBAED();
		}
	}

	public override void COOBIHKCEOJ(uint BBADBPKMNDA)
	{
		NAGNNJFAFMO(BBADBPKMNDA);
	}

	public void JPOHDJOGJFO(uint HLOPDBPOJAI, uint JBMMCODIEGF, RepeatedField<uint> EMIPAMGGOOG)
	{
		if (JGDDGEHGAFD == null)
		{
			JGDDGEHGAFD = new INFPEFNEJMB(HLOPDBPOJAI, CCFPDJBKFBM: true);
			EEGPHNGGAKA(JBMMCODIEGF, EMIPAMGGOOG);
		}
	}

	private void HHCIADLPDPD(uint LCOENBNFJBE)
	{
		LoggerHelper.Info($"[AmoPartyMission] [NetCmdActivityAmo3DData] TryCompleteMissionNode node: {LCOENBNFJBE}.");
		if (!LNHDPBHNPAB())
		{
			LoggerHelper.Info("[AmoPartyMission] [NetCmdActivityAmo3DData] 派对活动已结束");
			return;
		}
		if (!OHJFAPEJMAJ.ContainsKey(LCOENBNFJBE))
		{
			LoggerHelper.Error($"[AmoPartyMission] [NetCmdActivityAmo3DData] TryCompleteMissionNode do not ContainsKey node: {LCOENBNFJBE}");
			return;
		}
		KGMCKCGNLHH kGMCKCGNLHH = OHJFAPEJMAJ.get_Item(LCOENBNFJBE);
		if (kGMCKCGNLHH.ANCLLGMIGPE())
		{
			LoggerHelper.Info($"[AmoPartyMission] [NetCmdActivityAmo3DData] TryCompleteMissionNode node: {LCOENBNFJBE} already completed");
		}
		else if (kGMCKCGNLHH.OEIILKPCOBO())
		{
			LoggerHelper.Info($"[AmoPartyMission] [NetCmdActivityAmo3DData] TryCompleteMissionNode Success node: {LCOENBNFJBE}.");
			kGMCKCGNLHH.GGMPJJACEKC();
			if (kGMCKCGNLHH.HGIDIBJHFPF == 1)
			{
				JJHLDJAOBEJ.Add(kGMCKCGNLHH.OMLLHNECHED);
				return;
			}
			JJHLDJAOBEJ.Add(kGMCKCGNLHH.OMLLHNECHED);
			OINBMJIMCCK();
			bool flag = true;
			foreach (KGMCKCGNLHH item in KCMKCHNBNOJ)
			{
				if (item.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.InProgress)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				KCMKCHNBNOJ.Clear();
			}
			if (!kGMCKCGNLHH.FKOJLNCAIDB())
			{
				IBPILFIILPL();
				if (kGMCKCGNLHH.JBEKNFMMCIM)
				{
					LoggerHelper.Info($"[AmoPartyMission] [NetCmdActivityAmo3DData] TryCompleteMissionNode node: {LCOENBNFJBE} is last node.");
					EEGNDNEDFHL(kGMCKCGNLHH.HLONONMPEDJ);
				}
			}
		}
		else
		{
			LoggerHelper.Info($"[AmoPartyMission] [NetCmdActivityAmo3DData] TryCompleteMissionNode Failed node: {LCOENBNFJBE}.");
		}
	}

	public override void PDMONGPIPCG()
	{
	}

	public void BDJMGINDLPF(uint DMFEFNAJIPD, uint PMGFDGHFHLB)
	{
		foreach (KGMCKCGNLHH item in KCMKCHNBNOJ)
		{
			item.ADBIPOAJEPO();
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.CNAPAGAHBPO();
		JNGGKPGKAOG();
		JLGJHKCHNGK(DMFEFNAJIPD, PMGFDGHFHLB);
		NEMNPOGCGCO(DMFEFNAJIPD, PMGFDGHFHLB);
	}

	public bool PJPOHFGEMJK(int IHCHOJFOAAJ)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("Amo3DItemNew_{0}", 0, IHCHOJFOAAJ) == 0;
	}

	public void NAGNNJFAFMO(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MBICMAIGLON dKMPBDOFJNA = new MBICMAIGLON
		{
			KPHCPDGPJBC = BBADBPKMNDA
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool DBPHNOBGOEE(uint JDOAEINPJFL, uint JBMMCODIEGF)
	{
		MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(JDOAEINPJFL);
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(JDOAEINPJFL);
		if (aBODIJCIPCF == null || dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.NEFEJDJNENA.Length; i++)
		{
			uint num = dataById.NEFEJDJNENA[i];
			DPMDPKJJOIC dataById2 = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(num);
			if (dataById2 != null && dataById2.IHCHOJFOAAJ == JBMMCODIEGF)
			{
				if (aBODIJCIPCF.INGKKACELNO + dataById2.EAFGFACGJOP * 86400 > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
				{
					return false;
				}
				if (dataById2.FAKLGFMHKMI != 0 && !OFKEPFDBLNP(JDOAEINPJFL, dataById2.FAKLGFMHKMI))
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public bool OFKEPFDBLNP(uint BBADBPKMNDA, uint JBMMCODIEGF)
	{
		if (HGGOKMHCPGA.TryGetValue(BBADBPKMNDA, out var value) && value.NNADLFBHGGB.TryGetValue(JBMMCODIEGF, out var value2))
		{
			DPMDPKJJOIC dataById = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(JBMMCODIEGF);
			if (dataById == null)
			{
				return false;
			}
			OMCLJJJOAIM dataById2 = LKPKEOCIFAI.FCFGMNMKBNK.GetDataById(dataById.BBANDAPNOLB);
			if (dataById2 == null || dataById2.OMLLHNECHED.Count == 0)
			{
				return false;
			}
			return value2.MCLEDFNPEPE.Count == dataById2.OMLLHNECHED.Count;
		}
		return false;
	}

	public void HBHBEKIIKLE(uint PPJOKDJIJAJ, RepeatedField<uint> EMIPAMGGOOG)
	{
		OMCLJJJOAIM dataById = LKPKEOCIFAI.FCFGMNMKBNK.GetDataById(PPJOKDJIJAJ);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.OMLLHNECHED)
		{
			if (!OHJFAPEJMAJ.ContainsKey(item))
			{
				KGMCKCGNLHH kGMCKCGNLHH = new KGMCKCGNLHH(item, CCFPDJBKFBM: true);
				OHJFAPEJMAJ.set_Item(item, kGMCKCGNLHH);
				if (AOAENLOMIHA != null)
				{
					AOAENLOMIHA.NGNHMPOIACE(kGMCKCGNLHH);
				}
				if (EMIPAMGGOOG.Contains(item))
				{
					JJHLDJAOBEJ.Add(item);
					kGMCKCGNLHH.JOKCNLLPJHK(KGMCKCGNLHH.LJHICHKABBF.Completed);
				}
			}
		}
		foreach (KGMCKCGNLHH value in OHJFAPEJMAJ.Values)
		{
			foreach (uint item2 in value.ANOIKEDAKMM)
			{
				if (OHJFAPEJMAJ.ContainsKey(item2))
				{
					KGMCKCGNLHH kGMCKCGNLHH2 = OHJFAPEJMAJ.get_Item(item2);
					if (!kGMCKCGNLHH2.JMHKANMJGPN.Contains(value.OMLLHNECHED))
					{
						kGMCKCGNLHH2.JMHKANMJGPN.Add(value.OMLLHNECHED);
					}
				}
			}
		}
		if (EMIPAMGGOOG.Length > 0)
		{
			AOAENLOMIHA.LLCOFDPGIFE(AOCNCHBALPK.NNJBNKIHJJB.InProgress, JJHLDJAOBEJ);
		}
	}

	public void NFEHCPAOIDP()
	{
		if (JGDDGEHGAFD == null)
		{
			LoggerHelper.Error("[AmoPartyMission] [NetCmdActivityAmo3DData] StartAmoPartyMissionData AmoPartyMissionData == null.");
			return;
		}
		if (AOAENLOMIHA == null)
		{
			LoggerHelper.Error("[AmoPartyMission] [NetCmdActivityAmo3DData] StartAmoPartyMissionData AmoPartySection == null." + $" partyId: {JGDDGEHGAFD.MJBLFKOOPJB}.");
			return;
		}
		LoggerHelper.Info("[AmoPartyMission] [NetCmdActivityAmo3DData] StartAmoPartyMissionData " + $"partyId: {JGDDGEHGAFD.MJBLFKOOPJB}. " + $"section: {AOAENLOMIHA.HLONONMPEDJ}.");
		if (AOAENLOMIHA.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Locked)
		{
			AOAENLOMIHA.LFFPMHHJEAF();
		}
		IBPILFIILPL();
		if (LobbyHelper.CPNLJKGNMAK() && JJHLDJAOBEJ.Count >= AOAENLOMIHA.NCMEIHFIDKA.Count)
		{
			LoggerHelper.Info("[AmoPartyMission] [NetCmdActivityAmo3DData] StartAmoPartyMissionData " + $"partyId: {JGDDGEHGAFD.MJBLFKOOPJB}. " + $"section: {AOAENLOMIHA.HLONONMPEDJ}.");
		}
	}

	public override void PLHFJANIKPL()
	{
	}

	public RepeatedField<uint> CIGHBDBBBLI(uint DMFEFNAJIPD, uint PMGFDGHFHLB)
	{
		RepeatedField<uint> result = new RepeatedField<uint>();
		if (HGGOKMHCPGA.TryGetValue(DMFEFNAJIPD, out var value) && value.NNADLFBHGGB.TryGetValue(PMGFDGHFHLB, out var value2) && value2.MCLEDFNPEPE != null)
		{
			result = value2.MCLEDFNPEPE;
		}
		return result;
	}

	public List<IPBKBCBBFKC> GIAHOINLKBA(uint DMFEFNAJIPD, uint PMGFDGHFHLB)
	{
		GPIKIAEHOMJ CS_0024_003C_003E8__locals2 = new GPIKIAEHOMJ();
		CS_0024_003C_003E8__locals2.completedIds = CIGHBDBBBLI(DMFEFNAJIPD, PMGFDGHFHLB);
		DPMDPKJJOIC dataById = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(PMGFDGHFHLB);
		OMCLJJJOAIM dataById2 = LKPKEOCIFAI.FCFGMNMKBNK.GetDataById(dataById.BPNFFFEEKIF);
		List<IPBKBCBBFKC> list = new List<IPBKBCBBFKC>();
		foreach (uint item in dataById2.OMLLHNECHED)
		{
			IPBKBCBBFKC dataById3 = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(item);
			if (!dataById3.HKJNMIBOJOJ.All((uint _id) => CS_0024_003C_003E8__locals2.completedIds.Contains(_id)))
			{
				list.Add(dataById3);
			}
		}
		((IEnumerable<IPBKBCBBFKC>)list).OrderBy((Func<IPBKBCBBFKC, uint>)((IPBKBCBBFKC v) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}));
		return list;
	}

	public void NEMNPOGCGCO(uint JDOAEINPJFL, uint JBMMCODIEGF)
	{
		CCFPDJBKFBM = true;
		JLGJHKCHNGK(JDOAEINPJFL, JBMMCODIEGF);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			JPOHDJOGJFO(JDOAEINPJFL, JBMMCODIEGF, CIGHBDBBBLI(JDOAEINPJFL, JBMMCODIEGF));
			NFEHCPAOIDP();
			if (BKIEFPDBBOL)
			{
				BKIEFPDBBOL = false;
				PNMGBEFBAED();
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyStartEntrance, null, null);
		}
	}

	public (bool, long) FCECHNHOKHL(uint JDOAEINPJFL, uint GLMHFKJLMDP)
	{
		MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(JDOAEINPJFL);
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(JDOAEINPJFL);
		if (aBODIJCIPCF == null || dataById == null)
		{
			return (false, 2147483647L);
		}
		long num = 2147483647L;
		long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dataById.NEFEJDJNENA.Length; i++)
		{
			uint num3 = dataById.NEFEJDJNENA[i];
			DPMDPKJJOIC dataById2 = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(num3);
			if (dataById2 == null || dataById2.OMPKIALFHKL != GLMHFKJLMDP)
			{
				continue;
			}
			long num4 = aBODIJCIPCF.INGKKACELNO + dataById2.EAFGFACGJOP * 86400;
			if (num4 <= num2)
			{
				if (dataById2.FAKLGFMHKMI != 0 && !OFKEPFDBLNP(JDOAEINPJFL, dataById2.FAKLGFMHKMI))
				{
					return (false, 0L);
				}
				return (true, 0L);
			}
			long num5 = num4 - num2;
			num = ((num > num5) ? num5 : num);
		}
		return (false, num);
	}

	public void NFDAIFGDNPE(uint BBADBPKMNDA, uint JBMMCODIEGF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LAKBEALDHNE dKMPBDOFJNA = new LAKBEALDHNE
		{
			KPHCPDGPJBC = BBADBPKMNDA,
			FLMLDDAHJPH = JBMMCODIEGF
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void JLGJHKCHNGK(uint JDOAEINPJFL, uint JBMMCODIEGF)
	{
		EHOAAJOFOMF = JDOAEINPJFL;
		LOONMFJGDJG = JBMMCODIEGF;
	}

	public void JNGGKPGKAOG()
	{
		EHOAAJOFOMF = 0u;
		LOONMFJGDJG = 0u;
		CCFPDJBKFBM = false;
		JGDDGEHGAFD = null;
		AOAENLOMIHA = null;
		OHJFAPEJMAJ.Clear();
		KCMKCHNBNOJ.Clear();
		JJHLDJAOBEJ.Clear();
	}

	public List<JIEGCODFJCK> DEOCNKNCNCF(uint BBADBPKMNDA)
	{
		List<JIEGCODFJCK> list = new List<JIEGCODFJCK>();
		Dictionary<uint, JIEGCODFJCK> dictionary = new Dictionary<uint, JIEGCODFJCK>();
		MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(BBADBPKMNDA);
		if (dataById == null || dataById.HLCMLKBLLOM == null)
		{
			return list;
		}
		for (int i = 0; i < dataById.HLCMLKBLLOM.Length; i++)
		{
			DPMDPKJJOIC dataById2 = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(dataById.HLCMLKBLLOM[i]);
			if (dataById2 != null && dataById2.KOPEKKOAHAD != 0)
			{
				if (!dictionary.ContainsKey(dataById2.KOPEKKOAHAD))
				{
					dictionary.Add(dataById2.KOPEKKOAHAD, new JIEGCODFJCK
					{
						GLMHFKJLMDP = dataById2.KOPEKKOAHAD,
						JBMMCODIEGF = new List<uint>()
					});
				}
				dictionary.get_Item(dataById2.KOPEKKOAHAD).JBMMCODIEGF.Add(dataById2.IHCHOJFOAAJ);
			}
		}
		list.AddRange(dictionary.Values);
		return list;
	}

	public uint BHKHFJEJCFF(uint BBADBPKMNDA)
	{
		if (KKEACBCCELD(BBADBPKMNDA))
		{
			return 0u;
		}
		if (!MDGEEMMPGKH(BBADBPKMNDA))
		{
			return 0u;
		}
		if (FECCAJJNBMA(BBADBPKMNDA))
		{
			return 0u;
		}
		return 1u;
	}

	public void BAJOBFGNBNE()
	{
		OHEBLLNOIKM.Clear();
		FGBMOCJPJBP.Clear();
		MDNKBACHGFO.Clear();
		JFGKBJCHKBP.Clear();
	}

	public bool JKMPGGLFHNO()
	{
		if (!PGCDLFJOLEL.LJKDKLIKALA("Amo3DItemLeftTabClicked"))
		{
			OFKKIJKFKDA dataById = LKPKEOCIFAI.EGFIDGNJPGB.GetDataById(134L);
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				uint iHCHOJFOAAJ = dataById.BJHIGAPDGBP[i];
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) != 0 && PJPOHFGEMJK((int)iHCHOJFOAAJ))
				{
					return true;
				}
			}
			return false;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE("Amo3DItemLeftTabClicked", 0, null) != 0;
	}

	public void EEGPHNGGAKA(uint JBMMCODIEGF, RepeatedField<uint> EMIPAMGGOOG)
	{
		AOCNCHBALPK aOCNCHBALPK = new AOCNCHBALPK(JBMMCODIEGF, JGDDGEHGAFD.MJBLFKOOPJB, CCFPDJBKFBM: true);
		aOCNCHBALPK.LLCOFDPGIFE(AOCNCHBALPK.NNJBNKIHJJB.Locked, new List<uint>(EMIPAMGGOOG));
		AOAENLOMIHA = aOCNCHBALPK;
		JGDDGEHGAFD.NFIHCIFAGCA(aOCNCHBALPK);
		HBHBEKIIKLE(aOCNCHBALPK.BBANDAPNOLB, EMIPAMGGOOG);
	}

	public List<uint> DCPFMBOIGPG(uint BBADBPKMNDA, uint JBMMCODIEGF)
	{
		List<uint> list = new List<uint>();
		DPMDPKJJOIC dataById = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(JBMMCODIEGF);
		if (dataById == null)
		{
			return list;
		}
		OMCLJJJOAIM dataById2 = LKPKEOCIFAI.FCFGMNMKBNK.GetDataById(dataById.BBANDAPNOLB);
		if (dataById2 == null || dataById2.OMLLHNECHED.Count == 0)
		{
			return list;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		for (int i = 0; i < dataById2.OMLLHNECHED.Count; i++)
		{
			uint num = dataById2.OMLLHNECHED[i];
			IPBKBCBBFKC dataById3 = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(num);
			if (dataById3 == null)
			{
				continue;
			}
			foreach (uint item in dataById3.NKJHPHCGMPI)
			{
				hashSet.Add(item);
			}
		}
		for (int j = 0; j < dataById2.OMLLHNECHED.Count; j++)
		{
			uint num2 = dataById2.OMLLHNECHED[j];
			if (!hashSet.Contains(num2))
			{
				IPBKBCBBFKC dataById4 = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(num2);
				if (dataById4 != null && dataById4.HGIDIBJHFPF != 1)
				{
					list.Add(num2);
				}
			}
		}
		return list;
	}

	public void IIOGIDFHFBO(IFFIAFIDBOE IHIJNGMLPPK)
	{
		if (!HGGOKMHCPGA.TryGetValue(IHIJNGMLPPK.KPHCPDGPJBC, out var value))
		{
			return;
		}
		if (!value.NNADLFBHGGB.ContainsKey(IHIJNGMLPPK.OMKFJOMLLLP))
		{
			value.NNADLFBHGGB.Add(IHIJNGMLPPK.OMKFJOMLLLP, new CLKILLAOIBE.KGIDCJNCHLF.DFGHONMCELP());
		}
		CLKILLAOIBE.KGIDCJNCHLF.DFGHONMCELP dFGHONMCELP = value.NNADLFBHGGB[IHIJNGMLPPK.OMKFJOMLLLP];
		if (!dFGHONMCELP.MCLEDFNPEPE.Contains(IHIJNGMLPPK.OMLLHNECHED))
		{
			dFGHONMCELP.MCLEDFNPEPE.Add(IHIJNGMLPPK.OMLLHNECHED);
		}
		DPMDPKJJOIC dataById = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(IHIJNGMLPPK.OMKFJOMLLLP);
		MAALHDENBAG dataById2 = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(IHIJNGMLPPK.KPHCPDGPJBC);
		if (dataById2 == null || dataById == null)
		{
			return;
		}
		uint num = dataById.OMPKIALFHKL;
		bool flag = true;
		for (int i = 0; i < dataById2.NEFEJDJNENA.Count; i++)
		{
			uint num2 = dataById2.NEFEJDJNENA[i];
			DPMDPKJJOIC dataById3 = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(num2);
			if (dataById3 != null && dataById3.OMPKIALFHKL == num && !OFKEPFDBLNP(IHIJNGMLPPK.KPHCPDGPJBC, num2))
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		for (int j = 0; j < dataById2.NEFEJDJNENA.Count; j++)
		{
			uint jBMMCODIEGF = dataById2.NEFEJDJNENA[j];
			if (!OFKEPFDBLNP(IHIJNGMLPPK.KPHCPDGPJBC, jBMMCODIEGF))
			{
				PEBJKPHGALN(IHIJNGMLPPK.KPHCPDGPJBC, jBMMCODIEGF);
				break;
			}
		}
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		uint num = DKIAACCOHMC(BBADBPKMNDA);
		uint num2 = DONFJPMJKBD(BBADBPKMNDA);
		uint num3 = BHKHFJEJCFF(BBADBPKMNDA);
		uint num4 = KCAKHCIHKCB(BBADBPKMNDA);
		return num + num2 + num3 + num4;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.NEFEJDJNENA.Count; i++)
		{
			uint jBMMCODIEGF = dataById.NEFEJDJNENA[i];
			if (!PFGLEFBBEPG(BBADBPKMNDA, jBMMCODIEGF))
			{
				return false;
			}
		}
		return FECCAJJNBMA(BBADBPKMNDA);
	}

	public bool LNHDPBHNPAB()
	{
		if (NGHGIDGGNJP)
		{
			return false;
		}
		bool flag = Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(EHOAAJOFOMF);
		if (!flag)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
			string title = HOMJKCMHFCE.OEFJKLGKDEC(810073);
			string content = HOMJKCMHFCE.OEFJKLGKDEC(802715);
			NGHGIDGGNJP = true;
			MessageBox.ShowMidBtn(title, content, (object BPHHALPPCME) =>
			{
				LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
				NGHGIDGGNJP = false;
			});
		}
		return flag;
	}

	public void FEFLJEABDBA(uint JDOAEINPJFL)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Activity))
		{
			string text = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.Activity);
			if (!string.IsNullOrEmpty(text))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
		}
		else
		{
			PPHGMHJPLOG lCHDHKPOFMB = new PPHGMHJPLOG
			{
				BBADBPKMNDA = JDOAEINPJFL
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAmoWishLiushihPanel, lCHDHKPOFMB);
		}
	}

	public void ILLMBGIFEFF(JCJPMFMHHCM IHIJNGMLPPK)
	{
		if (HGGOKMHCPGA.ContainsKey(IHIJNGMLPPK.KPHCPDGPJBC))
		{
			HGGOKMHCPGA[IHIJNGMLPPK.KPHCPDGPJBC] = IHIJNGMLPPK.HNLOGEDNCEG;
		}
		else
		{
			HGGOKMHCPGA.Add(IHIJNGMLPPK.KPHCPDGPJBC, IHIJNGMLPPK.HNLOGEDNCEG);
		}
	}

	public bool MDGEEMMPGKH(uint BBADBPKMNDA)
	{
		MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.NEFEJDJNENA.Count; i++)
		{
			if (!OFKEPFDBLNP(BBADBPKMNDA, dataById.NEFEJDJNENA[i]))
			{
				return false;
			}
		}
		return true;
	}

	public uint JLLNCGGCFDM(uint JDOAEINPJFL, uint JBMMCODIEGF)
	{
		if (KKEACBCCELD(JDOAEINPJFL))
		{
			return 0u;
		}
		if (OFKEPFDBLNP(JDOAEINPJFL, JBMMCODIEGF))
		{
			return 1u;
		}
		return NCALNEMIPMI(JDOAEINPJFL, JBMMCODIEGF);
	}

	private void PKEOFDKMMBD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK != null && IHIJNGMLPPK.PGLIFEADPLM != null)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO((uint)IHIJNGMLPPK.PGLIFEADPLM);
			if (oIJFLKHENML != null && (long)oIJFLKHENML.NLCEOGLCJCH == 134)
			{
				PGCDLFJOLEL.JLMFMPLFJFL("Amo3DItemLeftTabClicked", 1, null);
			}
		}
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JCJPMFMHHCM>(AFKDMDMGOAJ.MsgScActivityThreeDimensionsAmoGetInfo, ILLMBGIFEFF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<APOBGOECFJG>(AFKDMDMGOAJ.MsgScActivityThreeDimensionsAmoGetReward, GIDBAFKHDJM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MKGFDENFFLB>(AFKDMDMGOAJ.MsgScActivityThreeDimensionsAmoGetSpecialReward, FKPKBECFAAD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IFFIAFIDBOE>(AFKDMDMGOAJ.MsgScActivityThreeDimensionsAmoNodeCommit, IIOGIDFHFBO);
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DFinalEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyNodeBattleEnd, LHKGICMEMMO);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyInteractItemFadeInEnd, LCMEKANJMEB);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.ChangeAnimaDoor, PPNBBKEFDOB);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, PKEOFDKMMBD);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyInteractPhotoComplete, JEDJGIFPADJ);
	}

	private void JEDJGIFPADJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info("[NetCmdActivityAmo3DData] [OnAvg3DEnd] OnLobbyPartyPhotoEnd！！");
		if (DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			uint lCOENBNFJBE = (DKMPBDOFJNA.NGKDJOAJPGD as HDJNJNKEFCE)?.OMLLHNECHED ?? 0;
			if (CPJGDLIENFE)
			{
				Singleton<ELCLECKEIGP>.Instance.LBLPAHDFGHO(lCOENBNFJBE);
				PNMGBEFBAED();
			}
		}
	}

	public static void PEBJKPHGALN(uint JDOAEINPJFL, uint JBMMCODIEGF)
	{
		Singleton<AGGGDPHMFMI>.Instance.KJPBDPFOAFN(JDOAEINPJFL, JBMMCODIEGF);
	}

	public static void IKMONEIPCDP(uint JDOAEINPJFL, uint JBMMCODIEGF)
	{
		Singleton<AGGGDPHMFMI>.Instance.KLAKDJGJFOE(JDOAEINPJFL, JBMMCODIEGF);
	}

	private void OINBMJIMCCK()
	{
		LoggerHelper.Info("[AmoPartyMission] [Node] CompleteAllOptionalNode");
		bool flag = true;
		foreach (KGMCKCGNLHH item in KCMKCHNBNOJ.ToList())
		{
			if (item.HGIDIBJHFPF == 0 && !item.ANCLLGMIGPE())
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (KGMCKCGNLHH item2 in KCMKCHNBNOJ.ToList())
		{
			if (item2.HGIDIBJHFPF == 1 && !item2.ANCLLGMIGPE())
			{
				item2.GGMPJJACEKC(JBALBELFHBF: true);
				JJHLDJAOBEJ.Add(item2.OMLLHNECHED);
				AADILEOKBAK aADILEOKBAK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.OMOJADDIPLE(item2.OMLLHNECHED);
				if (aADILEOKBAK != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(aADILEOKBAK.BBGNPLHACDB);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.AMMFEFKLEGD(aADILEOKBAK);
				}
			}
		}
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void PNMGBEFBAED()
	{
		LoggerHelper.Info("[AmoPartyMission] [Node] RefreshNodeCompletedStatus");
		foreach (KGMCKCGNLHH item in KCMKCHNBNOJ.ToList())
		{
			if (!item.ANCLLGMIGPE())
			{
				HHCIADLPDPD(item.OMLLHNECHED);
			}
		}
	}

	public bool CMAFFHBPGBL(uint BBADBPKMNDA, uint JBMMCODIEGF, uint HNPMAKOFEGO)
	{
		if (HGGOKMHCPGA.TryGetValue(BBADBPKMNDA, out var value) && value.NNADLFBHGGB.TryGetValue(JBMMCODIEGF, out var value2))
		{
			return value2.MCLEDFNPEPE.Contains(HNPMAKOFEGO);
		}
		return false;
	}

	public List<uint> EIKPOGEDEBH(uint BBADBPKMNDA, uint JBMMCODIEGF)
	{
		List<uint> list = new List<uint>();
		DPMDPKJJOIC dataById = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(JBMMCODIEGF);
		if (dataById == null)
		{
			return list;
		}
		OMCLJJJOAIM dataById2 = LKPKEOCIFAI.FCFGMNMKBNK.GetDataById(dataById.BBANDAPNOLB);
		if (dataById2 == null || dataById2.OMLLHNECHED.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < dataById2.OMLLHNECHED.Count; i++)
		{
			uint num = dataById2.OMLLHNECHED[i];
			IPBKBCBBFKC dataById3 = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(num);
			if (dataById3 == null || dataById3.HGIDIBJHFPF != 1)
			{
				continue;
			}
			bool flag = true;
			if (dataById3.NKJHPHCGMPI != null)
			{
				foreach (uint item in dataById3.NKJHPHCGMPI)
				{
					if (!CMAFFHBPGBL(BBADBPKMNDA, JBMMCODIEGF, item))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				list.Add(num);
			}
		}
		return list;
	}

	private void LHKGICMEMMO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OFHIIGJNAPD oFHIIGJNAPD = (OFHIIGJNAPD)DKMPBDOFJNA.NGKDJOAJPGD;
		if (oFHIIGJNAPD != null && oFHIIGJNAPD.AKKIOHAPEMJ == EGAHAJMOIEO.Win)
		{
			if (CPJGDLIENFE && !FGBMOCJPJBP.Contains(oFHIIGJNAPD.GICFPAGICGE))
			{
				FGBMOCJPJBP.Add(oFHIIGJNAPD.GICFPAGICGE);
			}
			BKIEFPDBBOL = true;
		}
	}

	public uint DONFJPMJKBD(uint BBADBPKMNDA)
	{
		if (KKEACBCCELD(BBADBPKMNDA))
		{
			return 0u;
		}
		MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0u;
		}
		for (int i = 0; i < dataById.NEFEJDJNENA.Count; i++)
		{
			uint jBMMCODIEGF = dataById.NEFEJDJNENA[i];
			if (OFKEPFDBLNP(BBADBPKMNDA, jBMMCODIEGF) && !PFGLEFBBEPG(BBADBPKMNDA, jBMMCODIEGF))
			{
				return 1u;
			}
		}
		return 0u;
	}

	public static void HKENFKGKKMM(uint JDOAEINPJFL)
	{
		Singleton<AGGGDPHMFMI>.Instance.FINJEMAGMDD(JDOAEINPJFL, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	private void LGCCABJJNCP(KGMCKCGNLHH NMHIDLMLBHE)
	{
		LoggerHelper.Info($"[AmoPartyMission] [NetCmdActivityAmo3DData] StartMissionNode node: {NMHIDLMLBHE.OMLLHNECHED}.");
		if (NMHIDLMLBHE.NFPHIGDBHBG || NMHIDLMLBHE.KALMNFALCDB(JJHLDJAOBEJ))
		{
			LoggerHelper.Info($"[AmoPartyMission] [NetCmdActivityAmo3DData] StartMissionNode Success node: {NMHIDLMLBHE.OMLLHNECHED}.");
			NMHIDLMLBHE.JFNPINMPGEB();
			KCMKCHNBNOJ.Add(NMHIDLMLBHE);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyChangeNodeId, null, NMHIDLMLBHE.OMLLHNECHED);
		}
		else
		{
			LoggerHelper.Info($"[AmoPartyMission] [NetCmdActivityAmo3DData] StartMissionNode Failed node: {NMHIDLMLBHE.OMLLHNECHED}.");
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyRefresh, null, null);
	}

	public void GIDBAFKHDJM(APOBGOECFJG IHIJNGMLPPK)
	{
		if (HGGOKMHCPGA.TryGetValue(IHIJNGMLPPK.KPHCPDGPJBC, out var value))
		{
			if (!value.NNADLFBHGGB.ContainsKey(IHIJNGMLPPK.FLMLDDAHJPH))
			{
				value.NNADLFBHGGB.Add(IHIJNGMLPPK.FLMLDDAHJPH, new CLKILLAOIBE.KGIDCJNCHLF.DFGHONMCELP());
			}
			value.NNADLFBHGGB[IHIJNGMLPPK.FLMLDDAHJPH].NLDIEBOKMDP = true;
		}
	}

	public void MOBPNPICGAM(int IHCHOJFOAAJ)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("Amo3DItemNew_{0}", 1, IHCHOJFOAAJ);
	}

	private void LCMEKANJMEB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info("[NetCmdActivityAmo3DData] [OnAvg3DEnd] OnLobbyPartyInteract！！");
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			return;
		}
		uint item = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (CPJGDLIENFE)
		{
			if (!MDNKBACHGFO.Contains(item))
			{
				MDNKBACHGFO.Add(item);
			}
			PNMGBEFBAED();
		}
	}

	public uint KCAKHCIHKCB(uint BBADBPKMNDA)
	{
		if (KKEACBCCELD(BBADBPKMNDA))
		{
			return 0u;
		}
		MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(BBADBPKMNDA);
		if (dataById == null || dataById.NEFEJDJNENA == null)
		{
			return 0u;
		}
		uint oNMNBCGFDLA = AINODHPHFEH(BBADBPKMNDA);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		int num2 = DKPKAKAEJLO.EIJPPNMLCKK((int)oNMNBCGFDLA, 5, 0);
		if (num < num2)
		{
			return 0u;
		}
		for (int i = 0; i < dataById.NEFEJDJNENA.Length; i++)
		{
			uint num3 = dataById.NEFEJDJNENA[i];
			if (LKPKEOCIFAI.OKJEICMMHNM.GetDataById(num3) != null && !OFKEPFDBLNP(BBADBPKMNDA, num3))
			{
				return 1u;
			}
		}
		return 0u;
	}

	public override void HIEEPMPIBJD()
	{
		JNGGKPGKAOG();
		BAJOBFGNBNE();
	}

	public void KGGDPALPJMM(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GDKGHEBJAJH dKMPBDOFJNA = new GDKGHEBJAJH
		{
			KPHCPDGPJBC = BBADBPKMNDA
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public uint DKIAACCOHMC(uint BBADBPKMNDA)
	{
		if (KKEACBCCELD(BBADBPKMNDA))
		{
			return 0u;
		}
		MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(BBADBPKMNDA);
		if (dataById == null || dataById.NEFEJDJNENA == null)
		{
			return 0u;
		}
		for (int i = 0; i < dataById.NEFEJDJNENA.Length; i++)
		{
			uint num = dataById.NEFEJDJNENA[i];
			DPMDPKJJOIC dataById2 = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(num);
			if (dataById2 != null && DBPHNOBGOEE(BBADBPKMNDA, num) && JLLNCGGCFDM(BBADBPKMNDA, dataById2.BBANDAPNOLB) == 0)
			{
				return 1u;
			}
		}
		return 0u;
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.AmoWish3D;
	}

	public List<uint> LHIFDGOJCGF(uint BBADBPKMNDA, uint JBMMCODIEGF)
	{
		List<uint> list = new List<uint>();
		DPMDPKJJOIC dataById = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(JBMMCODIEGF);
		if (dataById == null)
		{
			return list;
		}
		OMCLJJJOAIM dataById2 = LKPKEOCIFAI.FCFGMNMKBNK.GetDataById(dataById.BBANDAPNOLB);
		if (dataById2 == null || dataById2.OMLLHNECHED.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < dataById2.OMLLHNECHED.Count; i++)
		{
			uint num = dataById2.OMLLHNECHED[i];
			if (CMAFFHBPGBL(BBADBPKMNDA, JBMMCODIEGF, num))
			{
				continue;
			}
			IPBKBCBBFKC dataById3 = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(num);
			if (dataById3 == null)
			{
				continue;
			}
			bool flag = true;
			foreach (uint item in dataById3.NKJHPHCGMPI)
			{
				if (!CMAFFHBPGBL(BBADBPKMNDA, JBMMCODIEGF, item))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(num);
			}
		}
		return list;
	}

	public void NCDNLDKIKLG(uint LCOENBNFJBE)
	{
		KGMCKCGNLHH kGMCKCGNLHH = OHJFAPEJMAJ.get_Item(LCOENBNFJBE);
		IBPILFIILPL();
		if (kGMCKCGNLHH.JBEKNFMMCIM)
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteMissionNode node: {LCOENBNFJBE} is last node.");
			EEGNDNEDFHL(kGMCKCGNLHH.HLONONMPEDJ);
		}
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/Amo3D";
	}

	public override void FCJANODCMOJ()
	{
	}

	public void IBPILFIILPL()
	{
		LoggerHelper.Info("[AmoPartyMission] [NetCmdActivityAmo3DData] UpdateAvailableMissionNodes.");
		if (!LNHDPBHNPAB())
		{
			LoggerHelper.Info("[AmoPartyMission] [NetCmdActivityAmo3DData] 派对活动已结束");
			return;
		}
		bool flag = true;
		foreach (KGMCKCGNLHH value in AOAENLOMIHA.NCMEIHFIDKA.Values)
		{
			if (value.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.NotAvailable)
			{
				LGCCABJJNCP(value);
				if (value.NFPHIGDBHBG || value.KALMNFALCDB(JJHLDJAOBEJ))
				{
					flag = false;
				}
			}
		}
		foreach (KGMCKCGNLHH value2 in AOAENLOMIHA.NCMEIHFIDKA.Values)
		{
			if (value2.PFHPKCEANMK != KGMCKCGNLHH.LJHICHKABBF.Completed)
			{
				continue;
			}
			bool flag2 = false;
			foreach (uint item in value2.JMHKANMJGPN)
			{
				if (OHJFAPEJMAJ.get_Item(item).PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.NotAvailable)
				{
					flag2 = true;
					break;
				}
			}
			if (flag2 && !KCMKCHNBNOJ.Contains(value2))
			{
				KCMKCHNBNOJ.Add(value2);
			}
		}
		KCMKCHNBNOJ = ((IEnumerable<KGMCKCGNLHH>)KCMKCHNBNOJ).OrderBy((Func<KGMCKCGNLHH, uint>)((KGMCKCGNLHH d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (sbyte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xCB*/;
		})).ToList();
		if (flag)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyNodeUpdate, null, null);
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JCJPMFMHHCM>(AFKDMDMGOAJ.MsgScActivityThreeDimensionsAmoGetInfo, ILLMBGIFEFF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<APOBGOECFJG>(AFKDMDMGOAJ.MsgScActivityThreeDimensionsAmoGetReward, GIDBAFKHDJM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MKGFDENFFLB>(AFKDMDMGOAJ.MsgScActivityThreeDimensionsAmoGetSpecialReward, FKPKBECFAAD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IFFIAFIDBOE>(AFKDMDMGOAJ.MsgScActivityThreeDimensionsAmoNodeCommit, IIOGIDFHFBO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DFinalEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyNodeBattleEnd, LHKGICMEMMO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyInteractItemFadeInEnd, LCMEKANJMEB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.ChangeAnimaDoor, PPNBBKEFDOB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, PKEOFDKMMBD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyInteractPhotoComplete, JEDJGIFPADJ);
	}

	public void EEGNDNEDFHL(uint OFJABDAKEHP)
	{
		LoggerHelper.Info($"[AmoPartyMission] [NetCmdActivityAmo3DData] CompleteMissionSection section: {OFJABDAKEHP}.");
		if (AOAENLOMIHA.ALDEGNPEDKB())
		{
			LoggerHelper.Info($"[AmoPartyMission] [NetCmdActivityAmo3DData] CompleteMissionSection Success section: {OFJABDAKEHP}.");
			AOAENLOMIHA.BECIBPDDHNL();
		}
		else
		{
			LoggerHelper.Info($"[AmoPartyMission] [NetCmdActivityAmo3DData] CompleteMissionSection Failed section: {OFJABDAKEHP}.");
		}
	}

	[CompilerGenerated]
	private void CMGLINHONEK(object BPHHALPPCME)
	{
		LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
		Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
		NGHGIDGGNJP = false;
	}

	public void FKPKBECFAAD(MKGFDENFFLB IHIJNGMLPPK)
	{
		if (HGGOKMHCPGA.TryGetValue(IHIJNGMLPPK.KPHCPDGPJBC, out var value))
		{
			value.JEGNIPDNBCJ = true;
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/Amo3D");
		}
	}

	public static uint AINODHPHFEH(uint JDOAEINPJFL)
	{
		return (uint)Singleton<AGGGDPHMFMI>.Instance.MAKEIPNKBHG(JDOAEINPJFL);
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INLAKKOIMAP iNLAKKOIMAP = (INLAKKOIMAP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (iNLAKKOIMAP == null)
		{
			return;
		}
		List<uint> nPLONMCKDBL = iNLAKKOIMAP.NPLONMCKDBL;
		LoggerHelper.Info("[NetCmdActivityAmo3DData] [OnAvg3DEnd]");
		if (!CPJGDLIENFE)
		{
			return;
		}
		foreach (uint item in nPLONMCKDBL)
		{
			LoggerHelper.Info($"[NetCmdActivityAmo3DData] [OnAvg3DEnd] id = {item}");
			if (!OHEBLLNOIKM.Contains(item))
			{
				OHEBLLNOIKM.Add(item);
			}
		}
		PNMGBEFBAED();
	}

	public bool PFGLEFBBEPG(uint BBADBPKMNDA, uint JBMMCODIEGF)
	{
		if (HGGOKMHCPGA.TryGetValue(BBADBPKMNDA, out var value) && value.NNADLFBHGGB.TryGetValue(JBMMCODIEGF, out var value2))
		{
			return value2.NLDIEBOKMDP;
		}
		return false;
	}
}
