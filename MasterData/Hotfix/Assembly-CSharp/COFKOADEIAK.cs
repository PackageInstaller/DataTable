using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BehaviorDesigner.Runtime;
using CommonFrameWork;
using GF2.Battle.Meta;
using GF2.BattleRecorder;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using ProtoCsmsg;
using ProtoObject;

public abstract class COFKOADEIAK : PNAGHNJEFEM
{
	[CompilerGenerated]
	private sealed class MABJBFHMPFF
	{
		public StageBattle currentStage;

		public StageOther stageOther;

		public MABJBFHMPFF()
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

		internal void HHKCEBMOJEO(FPKJNKJODNN battleCore)
		{
			battleCore.BFDANJGANNM(currentStage, stageOther);
		}
	}

	[CompilerGenerated]
	private sealed class MMAKLFAHJBI
	{
		public StageBattle stageCamps;

		public MMAKLFAHJBI()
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

		internal void EECIDGEJPNK(IABCJINPGJE s)
		{
			s.BLFPGCKKFLE(stageCamps, null);
		}
	}

	[CompilerGenerated]
	private sealed class EGPIODKEKFD
	{
		public StageBattle stageCamps;

		public StageOther stageOther;

		public EGPIODKEKFD()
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

		internal void DMDLHMCBADN(IABCJINPGJE s)
		{
			s.BLFPGCKKFLE(stageCamps, stageOther);
		}
	}

	[CompilerGenerated]
	private sealed class JBNCAIKILOP
	{
		public long roleId;

		public int roundIndex;

		public uint stageIdx;

		public JBNCAIKILOP()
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

		internal void MDDGDDLEGMI(IABCJINPGJE core)
		{
			core.NCHAOPMPIGE().MAOLDPLIAMO(core, roleId, roundIndex, stageIdx);
		}
	}

	private StageBattle CBBKHMNDFMP;

	[CompilerGenerated]
	private IABCJINPGJE EDLMHLPFOBK__BackingField;

	[CompilerGenerated]
	private IABCJINPGJE MBKOMLJLLHP__BackingField;

	[CompilerGenerated]
	private PCIINAAEJCL FNCKIBBPIHO__BackingField;

	protected MLGCBFDMNPA FDEGJDMPMEF;

	private bool MPBCJPIFAJF;

	private bool FGAGOGPKFIB;

	private bool PFJEBILCKKO;

	private GHFHPHDBMKO GKPBDEBBNMF;

	[CompilerGenerated]
	private readonly HNOIJIAPLAD IINPENFLJCH__BackingField;

	public StageBattle GKBKHEAFBFG => CBBKHMNDFMP;

	public IABCJINPGJE AKKOFPMMLNN
	{
		[CompilerGenerated]
		get
		{
			return EDLMHLPFOBK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EDLMHLPFOBK__BackingField = value;
		}
	}

	public IABCJINPGJE OFOEFOBAIOB
	{
		[CompilerGenerated]
		get
		{
			return MBKOMLJLLHP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MBKOMLJLLHP__BackingField = value;
		}
	}

	public PCIINAAEJCL PCFIINPLMKD
	{
		[CompilerGenerated]
		get
		{
			return FNCKIBBPIHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FNCKIBBPIHO__BackingField = value;
		}
	}

	public HKFGGMJDPKD EEJDOMEICDN => AKKOFPMMLNN.EEJDOMEICDN;

	public int PNMJLDNDKMG => FDEGJDMPMEF.MFHPALHOEEK.PNMJLDNDKMG;

	public long IEPCHPLIGJL => CBBKHMNDFMP.Id;

	protected HNOIJIAPLAD JPAPDACHEFJ
	{
		[CompilerGenerated]
		get
		{
			return IINPENFLJCH__BackingField;
		}
	}

	public void ALJNFJJCIKM(IABCJINPGJE AGHDGOOHMNC, IABCJINPGJE DHMDENIAGGF)
	{
		AKKOFPMMLNN = AGHDGOOHMNC;
		OFOEFOBAIOB = DHMDENIAGGF;
		PCFIINPLMKD = new PCIINAAEJCL();
		PCFIINPLMKD.LPGHBBNLIFA();
		AKKOFPMMLNN.EAALKIIMEHK(PCFIINPLMKD);
		OFOEFOBAIOB.EAALKIIMEHK(PCFIINPLMKD);
		List<INNEPKDCCGK> list = global::CBJBMMNFNCJ<List<INNEPKDCCGK>>.BPNNBLKPKGL();
		AKKOFPMMLNN.DODLONLADIJ(list);
		PLPMIMIMGCB = AKKOFPMMLNN.PLPMIMIMGCB;
		PEMKBPECDED = AKKOFPMMLNN.PEMKBPECDED;
		FGAGOGPKFIB = AKKOFPMMLNN.EEJDOMEICDN.PHBHGKIKIIE;
		PFJEBILCKKO = DHMDENIAGGF.EEJDOMEICDN.PHBHGKIKIIE;
		JCDKNNOHGKM();
		AHIHNDPHAFC aHIHNDPHAFC = new AHIHNDPHAFC();
		JMIJKFHFCBK((GHGIAPGPBJC)new OPGJCNLGGEB());
		JINMJKMEGOE aEBBHGHLLHC = new JINMJKMEGOE();
		JMIJKFHFCBK((MOCCCNLKKBG)aEBBHGHLLHC);
		JMIJKFHFCBK((HFHPGDOKJOH)new IMFGLECIBDG());
		PGCKHEFGPEJ aEBBHGHLLHC2 = new PGCKHEFGPEJ();
		JMIJKFHFCBK((FFLOGEICGNF)aEBBHGHLLHC2);
		JMIJKFHFCBK((KGKGCEPHPHG)Singleton<MessageSystemEx>.Instance);
		JMIJKFHFCBK((MNOMHFOANOC)new AEKFDAIFJHP());
		bool jNFINIOCLBP = IFONOONFFFM.DHJHGPKPPKI();
		bool bJJFDDDKEHA = IFONOONFFFM.HCFFOKPHEBK;
		JMIJKFHFCBK((AKPKMLFLGDP)new ANMEIBEEJDC(jNFINIOCLBP, KGFKKLBNIMH: false, bJJFDDDKEHA));
		PHOLBPNDNGM aEBBHGHLLHC3 = new PHOLBPNDNGM();
		JMIJKFHFCBK((MCKPPIFHLGM)aEBBHGHLLHC3);
		JMIJKFHFCBK((BGNNJEKBEJL)aEBBHGHLLHC3);
		OIALCHEEDKB aEBBHGHLLHC4 = new OIALCHEEDKB();
		JMIJKFHFCBK((JPIBEPHOMCD)aEBBHGHLLHC4);
		JMIJKFHFCBK((FHFLFCAJMLJ)aEBBHGHLLHC4);
		JMIJKFHFCBK((LFAFLFANGFO)Singleton<AHNCODGNMBN>.Instance);
		JMIJKFHFCBK((OILMPPCEINN)new JBGLABAJHFF());
		JMIJKFHFCBK((HGNAHHMJPDP)aHIHNDPHAFC);
		NAGCHEHLIDE aEBBHGHLLHC5 = new NAGCHEHLIDE();
		JMIJKFHFCBK((GEOBAEMHBHB)aEBBHGHLLHC5);
		JMIJKFHFCBK((HCEJBJJELAC)aEBBHGHLLHC5);
		JMIJKFHFCBK((HAGJPJOODBL)aEBBHGHLLHC2);
		JMIJKFHFCBK((INIMCNGNCDE)new HMBJEEKNGFN());
		JMIJKFHFCBK((KENJABJFHOG)new EOCNHCBHJFJ());
		JMIJKFHFCBK((IHNKINEJEML)new OKBCGOIIBOO());
		JMIJKFHFCBK((JGLBEOGJFKB)new KPBGHGMJFCA());
		JMIJKFHFCBK((KKCAELNJEMB)new CMGEOIOBIIK());
		JMIJKFHFCBK((EDBPHBJNEAE)Singleton<HPBJMNKEBKL>.Instance);
		JMIJKFHFCBK((HJFAAFEIBBF)Singleton<LGDPLODHGED>.Instance);
		JMIJKFHFCBK((FEEKJJBMDBC)Singleton<GAMPPIIAPLC>.Instance);
		JMIJKFHFCBK((EAMEBHHDPGF)Singleton<LCKEFILLOCC>.Instance);
		JMIJKFHFCBK((APMNFFDLMAA)new BHCIFJGAFDJ());
		JMIJKFHFCBK((IDOKMKAAFBL)new CAIMEJGPFAM());
		JMIJKFHFCBK((EJEDGMIKFKB)new GHAJHNNGLCL());
		JMIJKFHFCBK((BFHJEDBHODL)new NOIAMIPJEEH());
		JMIJKFHFCBK((KNNBKLJMOCC)new MNGJFPBBGAF(JPAPDACHEFJ));
		GKPBDEBBNMF = new GHFHPHDBMKO(FFHMEDHDOCG.AFCJHBHEIOE());
		JMIJKFHFCBK((ENDPDEKKAJM)GKPBDEBBNMF);
		AHIHNDPHAFC.KBLADFCAACJ dGHDEHALJAN = new AHIHNDPHAFC.KBLADFCAACJ(aHIHNDPHAFC);
		foreach (INNEPKDCCGK item in list)
		{
			item.NKGFNBPBCGI<ENDPDEKKAJM>().FNNENEGFAPK(GKPBDEBBNMF);
			item.HBNOCGDKPNL<GFEGCDEFGFI, KNKNEEEJJCL>(Singleton<OGNDAJIEOHA>.Instance.BOEAEJOGBBO);
			item.NKGFNBPBCGI<KFNDMCPBANJ>().FNNENEGFAPK(dGHDEHALJAN);
		}
		List<INNEPKDCCGK> list2 = global::CBJBMMNFNCJ<List<INNEPKDCCGK>>.BPNNBLKPKGL();
		OFOEFOBAIOB.DODLONLADIJ(list2);
		foreach (INNEPKDCCGK item2 in list2)
		{
			item2.NKGFNBPBCGI<ENDPDEKKAJM>().FNNENEGFAPK(GKPBDEBBNMF);
		}
		JNIOMFNJBID.EJCOJJOOHFG(list2);
		FDEGJDMPMEF.JEPBKFCLPAE(this);
		BGHOBODBNFM();
		LPGKGJNADLI();
		Singleton<INILNBIPACN>.Instance.LPGHBBNLIFA();
		JNIOMFNJBID.EJCOJJOOHFG(list);
	}

	private void CMODJKABHBO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		(int, uint, int) tuple = ((int, uint, int))DKMPBDOFJNA.PGLIFEADPLM;
		int item = tuple.Item1;
		uint item2 = tuple.Item2;
		int item3 = tuple.Item3;
		NBCOP oBAIPGKGPAH = KMBLEOHDFEL.PBLPJGJAKDN(item, item2, item3);
		LJHIDHACELA(oBAIPGKGPAH);
	}

	public override void GCOIBHGFMOC()
	{
		KDAIKFDJLFG();
		AKKOFPMMLNN?.GCOIBHGFMOC();
		AKKOFPMMLNN = null;
		OFOEFOBAIOB?.GCOIBHGFMOC();
		OFOEFOBAIOB = null;
		PCFIINPLMKD?.GCOIBHGFMOC();
		PCFIINPLMKD = null;
		base.GCOIBHGFMOC();
		ObjectPool.Clear();
		Singleton<INILNBIPACN>.Instance.GCOIBHGFMOC();
		LKPKEOCIFAI.GCOIBHGFMOC();
		BNBKHCKBMIJ.DFDGLBKDCCA();
		FDEGJDMPMEF = null;
	}

	private void LJHIDHACELA(NBCOP OBAIPGKGPAH)
	{
		if (MPBCJPIFAJF)
		{
			GBLIEDKMPIL gBLIEDKMPIL = new GBLIEDKMPIL();
			gBLIEDKMPIL.JHOIKBGPPNG = OBAIPGKGPAH;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gBLIEDKMPIL);
			return;
		}
		JBNCAIKILOP CS_0024_003C_003E8__locals12 = new JBNCAIKILOP();
		AKKOFPMMLNN.NMMPIBKFIDE(OBAIPGKGPAH);
		CS_0024_003C_003E8__locals12.roleId = 0L;
		CS_0024_003C_003E8__locals12.roundIndex = 0;
		bool flag = false;
		CS_0024_003C_003E8__locals12.stageIdx = 0u;
		switch (OBAIPGKGPAH.FieldCase)
		{
		case NBCOP.FieldOneofCase.RoleAction:
		{
			BMELDMHLCHM roleAction = OBAIPGKGPAH.RoleAction;
			CS_0024_003C_003E8__locals12.roleId = roleAction.GGCNAAFDMME;
			CS_0024_003C_003E8__locals12.roundIndex = roleAction.CNLDLBNDOJO;
			CS_0024_003C_003E8__locals12.stageIdx = PCIINAAEJCL.MGDEINPPHAN(roleAction);
			break;
		}
		case NBCOP.FieldOneofCase.AIRoleAction:
		{
			BMELDMHLCHM bMELDMHLCHM = OBAIPGKGPAH.AIRoleAction.PLICGIHDNMN;
			CS_0024_003C_003E8__locals12.roleId = bMELDMHLCHM.GGCNAAFDMME;
			CS_0024_003C_003E8__locals12.roundIndex = bMELDMHLCHM.CNLDLBNDOJO;
			CS_0024_003C_003E8__locals12.stageIdx = PCIINAAEJCL.MGDEINPPHAN(bMELDMHLCHM);
			break;
		}
		case NBCOP.FieldOneofCase.EmbattleRole:
			flag = true;
			break;
		}
		if (!flag)
		{
			AKKOFPMMLNN.OIDGFPIENGH((IABCJINPGJE core) =>
			{
				core.NCHAOPMPIGE().MAOLDPLIAMO(core, CS_0024_003C_003E8__locals12.roleId, CS_0024_003C_003E8__locals12.roundIndex, CS_0024_003C_003E8__locals12.stageIdx);
			});
		}
	}

	private void KAGHDIBKMHF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		StageSide aHALDMLMMJF = (StageSide)DKMPBDOFJNA.PGLIFEADPLM;
		long dEENLIGIHMP = (long)DKMPBDOFJNA.NGKDJOAJPGD;
		NBCOP oBAIPGKGPAH = KMBLEOHDFEL.FCEAAOOMGJA(aHALDMLMMJF, dEENLIGIHMP, DOBBOJEJLLB.NDKFCNEDCMO.LJJIIOBNFFJ.Cast);
		LJHIDHACELA(oBAIPGKGPAH);
	}

	private void LJEONALKMCJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF((long)IHIJNGMLPPK.PGLIFEADPLM);
		uint cIMNGDLELHD = (uint)IHIJNGMLPPK.JOKJKBCBJAG("MovePoint");
		long hHAILJJOAMP = (long)IHIJNGMLPPK.JOKJKBCBJAG("InteractionObjectID");
		uint bJLJMKMDEOH = (uint)IHIJNGMLPPK.JOKJKBCBJAG("interactionSelectGridDirID");
		long hHAILJJOAMP2 = (long)IHIJNGMLPPK.JOKJKBCBJAG("MoveRoleId");
		NBCOP oBAIPGKGPAH = KMBLEOHDFEL.ALEMJELGIIL(hCMEGELGGDA.HPMLIOLJFFH, FDEGJDMPMEF.MFHPALHOEEK.PNMJLDNDKMG, Unique.MEKONCAOKFG(hCMEGELGGDA.GPNEDNDNELJ), Unique.MEKONCAOKFG(hHAILJJOAMP2), hCMEGELGGDA.HCPKAHOHHNO.GPNEDNDNELJ, cIMNGDLELHD, Unique.MEKONCAOKFG(hHAILJJOAMP), AGANOOMNLAG: false, bJLJMKMDEOH);
		LJHIDHACELA(oBAIPGKGPAH);
	}

	private void KDAIKFDJLFG()
	{
		LPODCIIGHID.GGBAEPMBPOH<JPJELBKIKCI>(AFKDMDMGOAJ.MsgScStageOp, MJEPBFKLKAB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(48u, ADIDNKACNCL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(49u, LANNDNOENCN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(50u, LJEONALKMCJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(31u, ONAIONOHBFD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(20u, HIINLNFCNLP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(51u, PEIJFHINABA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(58u, KAGHDIBKMHF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(65u, FEJCFMBBJDD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(54u, IDPLOGINLHJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(89u, AKEKEEOAPNA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(90u, CMODJKABHBO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230007u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230001u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230002u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230003u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230004u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230005u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230006u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230008u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230009u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230010u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230011u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230015u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230016u, KDCOPGLJLBF);
	}

	private void AKPKBIHHIBK(StageBattle MPEOIKCPEKP, List<PHJFDFENHNC> FEOLCCIOMBJ)
	{
		MMAKLFAHJBI CS_0024_003C_003E8__locals2 = new MMAKLFAHJBI();
		CS_0024_003C_003E8__locals2.stageCamps = MPEOIKCPEKP;
		AKKOFPMMLNN.OIDGFPIENGH((IABCJINPGJE s) =>
		{
			s.BLFPGCKKFLE(CS_0024_003C_003E8__locals2.stageCamps, null);
		});
	}

	public void OEGGCDBOKKC(NBCOP OBAIPGKGPAH)
	{
		LJHIDHACELA(OBAIPGKGPAH);
	}

	private void KABDEHFINDB(DKEDLAFMGNI NMPCALAFBBO)
	{
		NDDDLCFHEHL nDDDLCFHEHL = new NDDDLCFHEHL();
		nDDDLCFHEHL.NPDMGKJOMDO();
		NMPCALAFBBO.OPIJBHDDHJM(nDDDLCFHEHL);
		FDEGJDMPMEF.OGNOCCLDFOI(nDDDLCFHEHL);
	}

	private void ONAIONOHBFD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NBCOP oBAIPGKGPAH = KMBLEOHDFEL.NHGJHKCAICK((StageSide)DKMPBDOFJNA.PGLIFEADPLM, 0);
		LJHIDHACELA(oBAIPGKGPAH);
	}

	public override void Start()
	{
		base.Start();
		OMNMBGLKBOL = COEAFFDHKOD.Run;
		AKKOFPMMLNN.OIDGFPIENGH((IABCJINPGJE s) =>
		{
			s.Start();
		});
	}

	private void IDPLOGINLHJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NBCOP oBAIPGKGPAH = KMBLEOHDFEL.JOJBONMNLOD((StageSide)DKMPBDOFJNA.PGLIFEADPLM);
		LJHIDHACELA(oBAIPGKGPAH);
	}

	private NBCOP GGEADEIGKJH(uint LEAMPIAMINK)
	{
		switch (LEAMPIAMINK)
		{
		case 230001u:
			return KMBLEOHDFEL.COMACPJMBLA(OEAAAHNIPEH.IHNAJNBDBGF.PCIJGLKCEOF.KillAllEnemies);
		case 230002u:
			return KMBLEOHDFEL.COMACPJMBLA(OEAAAHNIPEH.IHNAJNBDBGF.PCIJGLKCEOF.KillAllGuns);
		case 230003u:
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
			{
				return null;
			}
			return KMBLEOHDFEL.COMACPJMBLA(OEAAAHNIPEH.IHNAJNBDBGF.PCIJGLKCEOF.BattleWin);
		case 230004u:
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
			{
				return null;
			}
			return KMBLEOHDFEL.COMACPJMBLA(OEAAAHNIPEH.IHNAJNBDBGF.PCIJGLKCEOF.BattleFailed);
		case 230005u:
			return KMBLEOHDFEL.COMACPJMBLA(OEAAAHNIPEH.IHNAJNBDBGF.PCIJGLKCEOF.BattleOver);
		default:
			return null;
		}
	}

	private void PEIJFHINABA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EDJAKPLCBOF hIEJNPHOLBP = EDJAKPLCBOF.StageFailed;
		if (DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			hIEJNPHOLBP = (EDJAKPLCBOF)DKMPBDOFJNA.NGKDJOAJPGD;
		}
		JPKGADFIJAC mLOOJILCKCA = JPKGADFIJAC.None;
		if (DKMPBDOFJNA.PGLIFEADPLM != null)
		{
			mLOOJILCKCA = (JPKGADFIJAC)DKMPBDOFJNA.PGLIFEADPLM;
		}
		NBCOP oBAIPGKGPAH = KMBLEOHDFEL.HGFOOJIMAHP(PLPMIMIMGCB, hIEJNPHOLBP, mLOOJILCKCA);
		LJHIDHACELA(oBAIPGKGPAH);
	}

	private void KDCOPGLJLBF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NBCOP nBCOP = null;
		if (DKMPBDOFJNA.GPNEDNDNELJ != 230006)
		{
			if (DKMPBDOFJNA.GPNEDNDNELJ == 230001 || DKMPBDOFJNA.GPNEDNDNELJ == 230002 || DKMPBDOFJNA.GPNEDNDNELJ == 230003 || DKMPBDOFJNA.GPNEDNDNELJ == 230004 || DKMPBDOFJNA.GPNEDNDNELJ == 230005)
			{
				nBCOP = GGEADEIGKJH(DKMPBDOFJNA.GPNEDNDNELJ);
			}
			else if (DKMPBDOFJNA.GPNEDNDNELJ == 230008)
			{
				bool fFCKJDNJJJE = (bool)DKMPBDOFJNA.PGLIFEADPLM;
				nBCOP = KMBLEOHDFEL.LPABLKHGDDI(PEMKBPECDED, fFCKJDNJJJE);
			}
			else if (DKMPBDOFJNA.GPNEDNDNELJ == 230009)
			{
				nBCOP = KMBLEOHDFEL.BOGPEKOHOBN((uint)DKMPBDOFJNA.NGKDJOAJPGD, (long)DKMPBDOFJNA.PGLIFEADPLM);
			}
			else if (DKMPBDOFJNA.GPNEDNDNELJ == 230007)
			{
				nBCOP = DLAGBNEIMMG(DKMPBDOFJNA);
			}
			else if (DKMPBDOFJNA.GPNEDNDNELJ == 230010)
			{
				StageSide eCPLMNIMDGH = (StageSide)DKMPBDOFJNA.PGLIFEADPLM;
				bool bCLEFIDMNBG = (bool)DKMPBDOFJNA.NGKDJOAJPGD;
				nBCOP = KMBLEOHDFEL.CBMMNANEKJC(eCPLMNIMDGH, bCLEFIDMNBG);
			}
			else if (DKMPBDOFJNA.GPNEDNDNELJ == 230011)
			{
				Tuple<uint, List<long>> tuple = (Tuple<uint, List<long>>)DKMPBDOFJNA.NGKDJOAJPGD;
				nBCOP = KMBLEOHDFEL.JICBKEKGOJI(tuple.Item1, (long)DKMPBDOFJNA.PGLIFEADPLM, tuple.Item2);
			}
			else if (DKMPBDOFJNA.GPNEDNDNELJ == 230015)
			{
				List<int> iMBDBDFDNLH = (List<int>)DKMPBDOFJNA.PGLIFEADPLM;
				AKKOFPMMLNN.EEJDOMEICDN.FPGADNOMKNJ = iMBDBDFDNLH;
			}
			else if (DKMPBDOFJNA.GPNEDNDNELJ == 230016)
			{
				AKKOFPMMLNN.OKKBOMFAHKH(0);
			}
		}
		if (nBCOP != null)
		{
			LJHIDHACELA(nBCOP);
		}
	}

	private string NAGIIAGFIOO()
	{
		string empty = string.Empty;
		string text = "/Config/log4net_combat.config";
		if (!string.IsNullOrEmpty(empty))
		{
			return empty + text;
		}
		return empty;
	}

	private void LANNDNOENCN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF((long)IHIJNGMLPPK.PGLIFEADPLM);
		uint cIMNGDLELHD = (uint)IHIJNGMLPPK.JOKJKBCBJAG("MovePoint");
		NBCOP oBAIPGKGPAH = KMBLEOHDFEL.NECOBGLFCKG(hCMEGELGGDA.HPMLIOLJFFH, FDEGJDMPMEF.MFHPALHOEEK.PNMJLDNDKMG, Unique.MEKONCAOKFG(hCMEGELGGDA.GPNEDNDNELJ), hCMEGELGGDA.HCPKAHOHHNO.GPNEDNDNELJ, cIMNGDLELHD);
		LJHIDHACELA(oBAIPGKGPAH);
	}

	public override void BLFPGCKKFLE(StageBattle MPEOIKCPEKP, StageOther AKBBDBGCBGD)
	{
		EGPIODKEKFD CS_0024_003C_003E8__locals7 = new EGPIODKEKFD();
		CS_0024_003C_003E8__locals7.stageCamps = MPEOIKCPEKP;
		CS_0024_003C_003E8__locals7.stageOther = AKBBDBGCBGD;
		FDEGJDMPMEF.EEJDOMEICDN.HOCFFBHDDPB = CS_0024_003C_003E8__locals7.stageCamps.Camps;
		FDEGJDMPMEF.EEJDOMEICDN.AANJCKHPLBH = CS_0024_003C_003E8__locals7.stageCamps.BattleEnchantments;
		foreach (FCLLMKKDFJD camp in CS_0024_003C_003E8__locals7.stageCamps.Camps)
		{
			DFPALOMGKIL dFPALOMGKIL = camp.ABJMHMEFHOE;
			if (dFPALOMGKIL == DFPALOMGKIL.Player2)
			{
				AKKOFPMMLNN.EEJDOMEICDN.BEEEKLANFOG = (uint)camp.NCIGKMGMEJI;
			}
			if (dFPALOMGKIL != (DFPALOMGKIL)PLPMIMIMGCB)
			{
				continue;
			}
			Dictionary<uint, CAEGLBFAMDG> dictionary = FDEGJDMPMEF.EEJDOMEICDN.GAAKCMENGGG;
			if (dictionary == null)
			{
				dictionary = new Dictionary<uint, CAEGLBFAMDG>();
				FDEGJDMPMEF.EEJDOMEICDN.GAAKCMENGGG = dictionary;
			}
			foreach (FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP item in camp.JMBPCDFFAIA)
			{
				if (item.AFALBEJNOGK?.BPGBGHNBPBI != null)
				{
					dictionary.set_Item(item.AFALBEJNOGK.JKOHLEAJKCF.BJHIGAPDGBP, item.AFALBEJNOGK.BPGBGHNBPBI);
				}
			}
		}
		AKKOFPMMLNN.OIDGFPIENGH((IABCJINPGJE s) =>
		{
			s.BLFPGCKKFLE(CS_0024_003C_003E8__locals7.stageCamps, CS_0024_003C_003E8__locals7.stageOther);
		});
	}

	protected virtual void LPGKGJNADLI()
	{
		OEAKONFIJEA iMJEPJKHLDA = BEELPPBHJAN.HCNACLAIJAB(JPAPDACHEFJ.DABMILPHGHA, JPAPDACHEFJ.KBCKJBBCBNM);
		FDEGJDMPMEF.JINMJKMEGOE.LFHMGCIHJLJ(0, iMJEPJKHLDA);
		RepeatedField<int> repeatedField = JPAPDACHEFJ.FEFGJIJLBMB;
		if (repeatedField != null && repeatedField.Count > 0)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				int num = repeatedField[i];
				OEAKONFIJEA iMJEPJKHLDA2 = BEELPPBHJAN.HCNACLAIJAB(LKPKEOCIFAI.NOOIBMODHPA.GetDataById(num).OHPDDEOOHPN, null);
				FDEGJDMPMEF.JINMJKMEGOE.LFHMGCIHJLJ(i + 1, iMJEPJKHLDA2);
			}
		}
	}

	protected virtual void BGHOBODBNFM()
	{
	}

	private void MJEPBFKLKAB(JPJELBKIKCI MEOJCIHJJNN)
	{
		AKKOFPMMLNN.NMMPIBKFIDE(MEOJCIHJJNN.JHOIKBGPPNG);
	}

	protected virtual void JCDKNNOHGKM()
	{
	}

	public override void BFDANJGANNM(StageBattle LJCJKHOPPEL, StageOther AKBBDBGCBGD)
	{
		MABJBFHMPFF CS_0024_003C_003E8__locals6 = new MABJBFHMPFF();
		CS_0024_003C_003E8__locals6.currentStage = LJCJKHOPPEL;
		CS_0024_003C_003E8__locals6.stageOther = AKBBDBGCBGD;
		CBBKHMNDFMP = CS_0024_003C_003E8__locals6.currentStage;
		JBKAGNAHCPG = CS_0024_003C_003E8__locals6.currentStage.StcStageId;
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		if (CBBKHMNDFMP.UserSides.TryGetValue(uID, out var value))
		{
			PHKCPLAPDCO((StageSide)value);
			AKKOFPMMLNN.PHKCPLAPDCO((StageSide)value);
		}
		else
		{
			value = DFPALOMGKIL.Player1;
			if (CBBKHMNDFMP.UserSides.Count > 0)
			{
				using IEnumerator<KeyValuePair<ulong, DFPALOMGKIL>> enumerator = CBBKHMNDFMP.UserSides.GetEnumerator();
				if (enumerator.MoveNext())
				{
					value = enumerator.Current.Value;
				}
			}
			PHKCPLAPDCO((StageSide)value);
			AKKOFPMMLNN.PHKCPLAPDCO((StageSide)value);
			LoggerHelper.Error($"当前账号({uID})与重连账号({CBBKHMNDFMP.UserSides})不一致, 如果是回放请无视!");
		}
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(CBBKHMNDFMP.StcStageId);
		AKKOFPMMLNN.EEJDOMEICDN.BMOCIMONPJM = oJKLJBHFLLF.IGAHIEELFOG;
		AKKOFPMMLNN.EEJDOMEICDN.FHPPALEPHFO = oJKLJBHFLLF.OHMNDODHFJE;
		OOEIEEAOFGE();
		AKKOFPMMLNN.OIDGFPIENGH((Action<IABCJINPGJE>)((FPKJNKJODNN battleCore) =>
		{
			battleCore.BFDANJGANNM(CS_0024_003C_003E8__locals6.currentStage, CS_0024_003C_003E8__locals6.stageOther);
		}));
		AKKOFPMMLNN.OIDGFPIENGH((IABCJINPGJE s) =>
		{
			s.IJMGEPACICN();
		});
		DELFEKAMLAI();
	}

	private NBCOP DLAGBNEIMMG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NBCOP nBCOP = null;
		long num = (long)IHIJNGMLPPK.PGLIFEADPLM;
		if (num == 90000019)
		{
			return KMBLEOHDFEL.DDLPMCDMNIG(num, 0);
		}
		int eCPLMNIMDGH = (int)IHIJNGMLPPK.NGKDJOAJPGD;
		return KMBLEOHDFEL.DDLPMCDMNIG(num, eCPLMNIMDGH);
	}

	public override void Update()
	{
		base.Update();
		if (FGAGOGPKFIB)
		{
			AKKOFPMMLNN?.Update();
		}
		if (PFJEBILCKKO)
		{
			OFOEFOBAIOB?.Update();
		}
	}

	private void DELFEKAMLAI()
	{
		LPODCIIGHID.LAJFHCIHOJL<JPJELBKIKCI>(AFKDMDMGOAJ.MsgScStageOp, MJEPBFKLKAB);
		MPBCJPIFAJF = false;
		Singleton<MessageSystemEx>.Instance.AddListener(48u, ADIDNKACNCL);
		Singleton<MessageSystemEx>.Instance.AddListener(49u, LANNDNOENCN);
		Singleton<MessageSystemEx>.Instance.AddListener(50u, LJEONALKMCJ);
		Singleton<MessageSystemEx>.Instance.AddListener(31u, ONAIONOHBFD);
		Singleton<MessageSystemEx>.Instance.AddListener(20u, HIINLNFCNLP);
		Singleton<MessageSystemEx>.Instance.AddListener(51u, PEIJFHINABA);
		Singleton<MessageSystemEx>.Instance.AddListener(58u, KAGHDIBKMHF);
		Singleton<MessageSystemEx>.Instance.AddListener(65u, FEJCFMBBJDD);
		Singleton<MessageSystemEx>.Instance.AddListener(54u, IDPLOGINLHJ);
		Singleton<MessageSystemEx>.Instance.AddListener(89u, AKEKEEOAPNA);
		Singleton<MessageSystemEx>.Instance.AddListener(90u, CMODJKABHBO);
		Singleton<MessageSystemEx>.Instance.AddListener(230007u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230001u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230002u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230003u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230004u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230005u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230006u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230008u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230009u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230010u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230011u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230015u, KDCOPGLJLBF);
		Singleton<MessageSystemEx>.Instance.AddListener(230016u, KDCOPGLJLBF);
	}

	private void ADIDNKACNCL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF((long)DKMPBDOFJNA.PGLIFEADPLM);
		uint num = (uint)DKMPBDOFJNA.JOKJKBCBJAG("MovePoint");
		ulong bOEJKPDMCBH = (ulong)DKMPBDOFJNA.JOKJKBCBJAG("SkillID");
		HBLOAPNMMHD hBLOAPNMMHD = (HBLOAPNMMHD)DKMPBDOFJNA.JOKJKBCBJAG("Target");
		uint mCLOGDOBJIH = (uint)DKMPBDOFJNA.JOKJKBCBJAG("TargetGridID");
		long eKOGLCCPAPK = (long)DKMPBDOFJNA.JOKJKBCBJAG("PartId");
		uint num2 = (uint)DKMPBDOFJNA.JOKJKBCBJAG("CastSkillGrid");
		uint num3 = (uint)DKMPBDOFJNA.JOKJKBCBJAG("BodyPartSkillId");
		StageSide aHALDMLMMJF = hCMEGELGGDA.HPMLIOLJFFH;
		AKMOPIFGKBB? iOCJINOCDKO = (AKMOPIFGKBB?)DKMPBDOFJNA.JOKJKBCBJAG("SecondTarget");
		int num4 = (int)DKMPBDOFJNA.JOKJKBCBJAG("SubStageIndex");
		object obj = DKMPBDOFJNA.JOKJKBCBJAG("Slot");
		int lIIAEDJDEMG = -1;
		if (obj != null)
		{
			lIIAEDJDEMG = (int)obj;
		}
		NBCOP oBAIPGKGPAH = KMBLEOHDFEL.BCEFAGDBNFJ(ECNBECNDBEO: FDEGJDMPMEF.MFHPALHOEEK.PNMJLDNDKMG, FDJILAAJAHE: hCMEGELGGDA.GPNEDNDNELJ, LFNKFBAPPOE: hCMEGELGGDA.HCPKAHOHHNO.GPNEDNDNELJ, OGMMFJMFBMM: (uint)num4, PGJOIIHGNCL: new KMBLEOHDFEL.FOAFODPFCAP
		{
			MJIAKNONJHC = ((num2 == 0) ? num : num2),
			BOEJKPDMCBH = (long)bOEJKPDMCBH,
			AKMOPIFGKBB = new AKMOPIFGKBB(hBLOAPNMMHD.GPNEDNDNELJ, hBLOAPNMMHD.NLCEOGLCJCH),
			MCLOGDOBJIH = mCLOGDOBJIH,
			EKOGLCCPAPK = eKOGLCCPAPK,
			KJAJNMHMPOP = num3,
			IOCJINOCDKO = iOCJINOCDKO
		}, PCGBAMBJGJB: (List<KMBLEOHDFEL.FOAFODPFCAP>)DKMPBDOFJNA.JOKJKBCBJAG("SubSkills"), AHALDMLMMJF: aHALDMLMMJF, CIMNGDLELHD: num, LIIAEDJDEMG: lIIAEDJDEMG);
		LJHIDHACELA(oBAIPGKGPAH);
	}

	private void HIINLNFCNLP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NBCOP nBCOP = new NBCOP();
		LGCHCEBBIGL lGCHCEBBIGL = new LGCHCEBBIGL();
		lGCHCEBBIGL.HPMLIOLJFFH = (long)(StageSide)DKMPBDOFJNA.PGLIFEADPLM;
		lGCHCEBBIGL.CHBJNOKBBNG = (bool)DKMPBDOFJNA.NGKDJOAJPGD;
		nBCOP.AutoBattle = lGCHCEBBIGL;
		LJHIDHACELA(nBCOP);
	}

	private void AKEKEEOAPNA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NBCOP oBAIPGKGPAH = KMBLEOHDFEL.IAPODAIIGOM((StageSide)DKMPBDOFJNA.PGLIFEADPLM);
		LJHIDHACELA(oBAIPGKGPAH);
	}

	private void FEJCFMBBJDD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		StageSide aHALDMLMMJF = (StageSide)DKMPBDOFJNA.PGLIFEADPLM;
		long dEENLIGIHMP = (long)DKMPBDOFJNA.NGKDJOAJPGD;
		NBCOP oBAIPGKGPAH = KMBLEOHDFEL.FCEAAOOMGJA(aHALDMLMMJF, dEENLIGIHMP, DOBBOJEJLLB.NDKFCNEDCMO.LJJIIOBNFFJ.Cancel);
		LJHIDHACELA(oBAIPGKGPAH);
	}

	public void BFDANJGANNM(StageBattle MPEOIKCPEKP, List<PHJFDFENHNC> FEOLCCIOMBJ)
	{
		FDEGJDMPMEF.EEJDOMEICDN.HOCFFBHDDPB = MPEOIKCPEKP.Camps;
		FDEGJDMPMEF.EEJDOMEICDN.AANJCKHPLBH = MPEOIKCPEKP.BattleEnchantments;
		foreach (FCLLMKKDFJD camp in MPEOIKCPEKP.Camps)
		{
			if (camp.ABJMHMEFHOE != (DFPALOMGKIL)PLPMIMIMGCB)
			{
				continue;
			}
			Dictionary<uint, CAEGLBFAMDG> dictionary = FDEGJDMPMEF.EEJDOMEICDN.GAAKCMENGGG;
			if (dictionary == null)
			{
				dictionary = new Dictionary<uint, CAEGLBFAMDG>();
				FDEGJDMPMEF.EEJDOMEICDN.GAAKCMENGGG = dictionary;
			}
			foreach (FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP item in camp.JMBPCDFFAIA)
			{
				if (item.AFALBEJNOGK != null && item.AFALBEJNOGK.BPGBGHNBPBI != null)
				{
					dictionary.set_Item(item.AFALBEJNOGK.JKOHLEAJKCF.BJHIGAPDGBP, item.AFALBEJNOGK.BPGBGHNBPBI);
				}
			}
		}
		AKPKBIHHIBK(MPEOIKCPEKP, FEOLCCIOMBJ);
	}

	public COFKOADEIAK(MLGCBFDMNPA FAKKPDMCNJH, HNOIJIAPLAD PLIAKPIMEOB)
		: base(FAKKPDMCNJH, PLIAKPIMEOB)
	{
		FDEGJDMPMEF = FAKKPDMCNJH;
		IINPENFLJCH__BackingField = PLIAKPIMEOB;
	}

	public void FKNAHMKGDBC(int FHHHHHIMABG, object IMBDBDFDNLH, object KIGFCKJIJIA = null)
	{
		switch (FHHHHHIMABG)
		{
		case 24:
			AKKOFPMMLNN.EEJDOMEICDN.MDNOEKHCECD = IMBDBDFDNLH as MLCGJJKBHBC;
			break;
		case 53:
			AKKOFPMMLNN.EEJDOMEICDN.AGNBDIOBOIB = (uint)IMBDBDFDNLH;
			break;
		case 43:
			AKKOFPMMLNN.EEJDOMEICDN.MOBOAONGKPB = (uint)IMBDBDFDNLH;
			break;
		case 44:
			AKKOFPMMLNN.EEJDOMEICDN.LKDMCCOBCAC = (uint)IMBDBDFDNLH;
			break;
		case 70:
			AKKOFPMMLNN.EEJDOMEICDN.HMCBOLNKGCD = (uint)IMBDBDFDNLH;
			break;
		case 72:
			AKKOFPMMLNN.EEJDOMEICDN.NCGJHBNBBIP = (uint)IMBDBDFDNLH;
			AKKOFPMMLNN.EEJDOMEICDN.CKAPKBFAFDH = (uint)KIGFCKJIJIA;
			break;
		}
	}
}
