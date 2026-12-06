using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using Lobby.World.Furniture.EventPlace;
using LogEngine;
using Sirenix.Utilities;
using UI._3DModel.FacilityBarrack;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MLICAFOJDLO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, DNHECEOMGGL
{
	[CompilerGenerated]
	private sealed class NHEGOBLMOIN
	{
		public uint partyId;

		public NHEGOBLMOIN()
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

		internal void CGNGKGJJJAC(int code)
		{
			if (code == -1000001)
			{
				FPDHLLPDCIB.HNDAONHBICF lCHDHKPOFMB = new FPDHLLPDCIB.HNDAONHBICF(partyId);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyRecordPanel, lCHDHKPOFMB);
			}
		}
	}

	[CompilerGenerated]
	private sealed class AMNLLCDCIAG
	{
		public Action callback;

		public Action leaveParty;

		internal void MMAMIJLDJPO(object obj)
		{
			LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
			callback?.Invoke();
		}

		internal void PFNPDBEOFBA(object obj)
		{
			LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
			callback?.Invoke();
		}

		internal void FLMIKKDEOJP(object param)
		{
			LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
			callback?.Invoke();
		}

		internal void MFDJIELJKML(object d)
		{
			LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
			leaveParty?.Invoke();
		}

		public AMNLLCDCIAG()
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
	private sealed class JINKKJEJFAD
	{
		public uint messageId;

		public MLICAFOJDLO _003C_003E4__this;

		internal void CJNGOBFIPKI(object obj)
		{
			_003C_003E4__this.NBCOCONHAGA(messageId);
		}

		public JINKKJEJFAD()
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
	private sealed class AIJGOBAIOGB
	{
		public JJMMCMGCCEC furnitureInteractData;

		internal void FEMAPHBBAEO()
		{
			furnitureInteractData.LFOBCGNGCPB();
		}

		public AIJGOBAIOGB()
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
	private sealed class MMHGLJCPMHD
	{
		public uint storyId;

		public FPMEMJGMAJF _003C_003E9__1;

		public MMHGLJCPMHD()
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

		internal void BCENMHIJHFM()
		{
			Singleton<ELCLECKEIGP>.Instance.DFMKHJFCFJL(storyId, (int errCode) =>
			{
				if (errCode == -1000001)
				{
					Singleton<ELCLECKEIGP>.Instance.KPAFPGKGMCJ(storyId, BABCMDDDGOA: false, FNAMHDNENNE: true);
					Singleton<ELCLECKEIGP>.Instance.PEIEGLCOAMM(storyId);
				}
			});
		}

		internal void PKCJEHACFBP(int errCode)
		{
			if (errCode == -1000001)
			{
				Singleton<ELCLECKEIGP>.Instance.KPAFPGKGMCJ(storyId, BABCMDDDGOA: false, FNAMHDNENNE: true);
				Singleton<ELCLECKEIGP>.Instance.PEIEGLCOAMM(storyId);
			}
		}
	}

	[CompilerGenerated]
	private sealed class AEFAPIMJCOB
	{
		public IHHBMCADHEK currentFurniture;

		public MLICAFOJDLO _003C_003E4__this;

		public AEFAPIMJCOB()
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

		internal void PBNFOPKMHKF()
		{
			if (currentFurniture.DLIJLAAOKHN())
			{
				_003C_003E4__this.IMHBOOEIAIA(HAGLNLAFGNA: false);
				_003C_003E4__this.JCBAKHMCBJD(currentFurniture);
				_003C_003E4__this.EIJGODIFCLC();
			}
		}
	}

	[CompilerGenerated]
	private sealed class LHNPGLGEHDP
	{
		public uint furnitureId;

		public LHNPGLGEHDP()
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

		internal void KKEOKDKPDLJ()
		{
			CJEECKCOALA.GIFIECIOHNA gIFIECIOHNA = new CJEECKCOALA.GIFIECIOHNA
			{
				JFFHGMLMFFD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH,
				HDMALLJCHOM = furnitureId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA);
		}
	}

	private List<OJHNBCCACEI> CAPNNMANKKF = new List<OJHNBCCACEI>();

	private OJHNBCCACEI EDNKPFMDIKB;

	private List<DLNKAJIPDLH> JJNIDFCECDM = new List<DLNKAJIPDLH>();

	private List<KFLMLLBGLCF> AMNJFLPJCII = new List<KFLMLLBGLCF>();

	private List<POHCPEBFHDJ> LDFDNMBIIMG = new List<POHCPEBFHDJ>();

	private AJKNCHEJGEA MIIHFEFFCGO;

	private AJKNCHEJGEA KIOGIDKKPKL;

	private bool OMKELJEMNAK;

	private bool AKKLLGGNBAD;

	private bool GAJNCKLOGEA;

	private AJKNCHEJGEA BKKPPCLKBIP;

	private List<AJKNCHEJGEA> OOKIMJALHCE = new List<AJKNCHEJGEA>();

	private bool EFOMBNMDDLG;

	private AJKNCHEJGEA PCDBOMPJOBJ;

	private bool JFCCBENEIEH;

	private ICFJNIIILKJ MMAFKFHKKBH;

	private LLBCLBBBJPB NGBKIBOCFLL;

	private LLBCLBBBJPB KKNFGEOEINK;

	private List<KPLHLCGJFLJ> KLFNAEABEPB = new List<KPLHLCGJFLJ>();

	private List<KPLHLCGJFLJ> NIIABOMJJCG = new List<KPLHLCGJFLJ>();

	private bool LPACAJIBMIC = true;

	private Vector2 BNAOENLMEBC = new Vector2(-38f, 38f);

	private RectTransform MKOPEMAHGFL;

	private RectTransform AGFNBGHOMGC;

	private string MGIECHFJMIH;

	private Transform BDFEIOIGCHJ;

	private Animator FONBBIIGCCJ;

	private bool KLDIBCLDIBA;

	private bool GJCCMKGJDGM;

	private uint OPOONNKCPOE;

	private bool DKEFCKKFLBB;

	private bool DCMKFGDDBGG;

	private PAJHHBEOKAA DOIOJOLGDHH;

	private PAJHHBEOKAA FOFHCONLOGG;

	private PAJHHBEOKAA NFKADBHBCCN;

	private PAJHHBEOKAA INCPCCLLEEE;

	private PAJHHBEOKAA EJOGFBPHEGK;

	private bool PCMHOEGENNA;

	[CompilerGenerated]
	private bool FDAECKEFGFI__BackingField;

	[CompilerGenerated]
	private bool DMPEJFJEMMA__BackingField;

	private bool GIPIEKABMIK;

	private AJKNCHEJGEA LHELAGCKKPL;

	private static readonly int NMINPBGOKGF = Animator.StringToHash("On");

	private KOOODOBOGBA.GMLPMNKCHCO JNPMGKOGMMO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private GFButton GEJEDEOEBKL;

	private ScrollListChild KPJCAJLBEAK;

	private GFButton LJGCEBPHLFE;

	private Text EBEGPCOONLJ;

	private Image NONOJEAOEBG;

	private GFButton MJJFIFEMOPC;

	private Button KCJKGAOLOFC;

	private RectTransform CFPHHBNEOBM;

	private RectTransform OEMIHHEKCOB;

	private RectTransform NCMCELDPABN;

	private GFButton ALHMGDKMDFE;

	private GFButton KAJGMOMGHJI;

	private ScrollListChild BAFGELPGCFA;

	private GFButton BJFEBPPOMBM;

	private ScrollListChild IGPLIHFEOMN;

	private CanvasGroup LIGMHEAHLOB;

	private Animator KNLOEPNJDIK;

	private RectTransform DDKJEHBNIIB;

	private Text GAPBBEOBNKF;

	private RectTransform HCCCMKBBEIF;

	private GFButton FFMKONOGMHJ;

	private ScrollListChild PILAFPOLNKG;

	private Button NFILIHADBKC;

	private GFButton ABOCKCDHDOM;

	private RectTransform JIPHCHICMJE;

	private ScrollListChild NDCKKCPHKFD;

	private RectTransform LCJBOPKNICI;

	private ScrollListChild EHLOINFHPOP;

	private Button EHHCDDFNJNL;

	private RectTransform IFFKPHHMPPN;

	private Animator ONLIOHFNHKP;

	private GFButton FBHCEEKDOJG;

	private Animator AAHDNDKENNK;

	private Animator ODPCHCCGDIC;

	private Button KFLKAICKMGB;

	private CanvasGroup HLEEKAENBOM;

	private Button CJEIGJMALJM;

	private RectTransform HDNOCBKKKCH;

	private Button AADKJHAMIIB;

	private GFButton PNHKJBMNNOI;

	private RectTransform OKJJCNFHMNC;

	private Animator EAOALKIOCNE;

	private Text ACGNCFKMIPG;

	private Animator FMHLPDMDAON;

	private ScrollListChild LEAEOJDPDPL;

	private ScrollListChild JJACDANCFAM;

	private Button DFJBECNPPLD;

	private RectTransform NDKDJMEBOGA;

	private Button GAOCDPJLMLH;

	private RectTransform PMDGBHKKOAJ;

	private RectTransform HHGGDAPGOML;

	private RectTransform APBJCJJIKGI;

	private HashSet<IHHBMCADHEK> GKAMJPPDEBI = new HashSet<IHHBMCADHEK>();

	private JJMMCMGCCEC MGOAMDMNJND;

	private List<uint> HCHBJKFIALN = new List<uint>();

	private PNHHNAFLGMA EMDFHJKIHHH;

	private JJMMCMGCCEC LLHMDMCLMNB;

	private Queue<AFGEEMHBOHI> GBDCNDPMDFL = new Queue<AFGEEMHBOHI>();

	private Dictionary<IHHBMCADHEK, List<AFGEEMHBOHI>> ADHGJCEGKKC = new Dictionary<IHHBMCADHEK, List<AFGEEMHBOHI>>();

	private List<AFGEEMHBOHI> JIKBFNALBJI = new List<AFGEEMHBOHI>();

	private List<JJMMCMGCCEC> IKELBAHAKOG = new List<JJMMCMGCCEC>();

	private bool BJNKGADJLIC;

	private AFGEEMHBOHI MOPBLKPCMDO;

	private bool HJPIIJONOKL = true;

	public bool HAMLMODPKNK
	{
		[CompilerGenerated]
		get
		{
			return FDAECKEFGFI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FDAECKEFGFI__BackingField = value;
		}
	}

	public bool HCJBONGGNMG
	{
		[CompilerGenerated]
		get
		{
			return DMPEJFJEMMA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DMPEJFJEMMA__BackingField = value;
		}
	}

	public bool CPMKBOONDGJ => EMDFHJKIHHH != null;

	public JJMMCMGCCEC MPFFDDBHMKB
	{
		get
		{
			AEFAPIMJCOB CS_0024_003C_003E8__locals7 = new AEFAPIMJCOB();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.currentFurniture = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.AEAEJFGCDFP;
			LLHMDMCLMNB = new JJMMCMGCCEC(null, "退出交互", () =>
			{
				if (CS_0024_003C_003E8__locals7.currentFurniture.DLIJLAAOKHN())
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.IMHBOOEIAIA(HAGLNLAFGNA: false);
					CS_0024_003C_003E8__locals7._003C_003E4__this.JCBAKHMCBJD(CS_0024_003C_003E8__locals7.currentFurniture);
					CS_0024_003C_003E8__locals7._003C_003E4__this.EIJGODIFCLC();
				}
			}, null);
			return LLHMDMCLMNB;
		}
	}

	public void FAHMGCOBOCN()
	{
		HDFJHJOCJEK(NGADOECMJMP: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NAPGBCPLJIK(DOPNDNCHIAB: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CLJAJIFEIAH(NMBFAHLNFFF: true);
		if (!DNINBMEIOKO())
		{
			EIJGODIFCLC();
		}
	}

	protected override void OIEOBHAPMEJ()
	{
		base.OIEOBHAPMEJ();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.ODNLJCLKNAI == HJFIHDFHLNM.MFGCJEJKJNM.Interacting && !OMKELJEMNAK)
		{
			MMAFKFHKKBH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.KGICGLGGDDJ();
		}
		if (!OMKELJEMNAK && !AKKLLGGNBAD)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
		}
		CGBMGEDJEOK.GIHGGCIHBLK(30142);
		KMKFIOILMNF(HAGLNLAFGNA: false);
	}

	private void BBECAKHIEOI(Action JJKNCOLEFOO, Action LJFLBODMBPE = null, bool DJKBBMOMJNC = false)
	{
		AMNLLCDCIAG CS_0024_003C_003E8__locals6 = new AMNLLCDCIAG();
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals6.leaveParty = LJFLBODMBPE;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.HBBEAFADBMK)
		{
			LoggerHelper.Info($"[IsEnterAsmrAvg] ASMR 播放AVG, 不可以触发ESC!    Frame: {Time.frameCount}");
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party && !DJKBBMOMJNC)
		{
			string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(810073);
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(802047);
			if (Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF)
			{
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(802048);
			}
			MessageBox.DIONNNOHNPO(ANDIBPAPCOP: HOMJKCMHFCE.OEFJKLGKDEC(802049), DJPEMAKFHAK: HOMJKCMHFCE.OEFJKLGKDEC(802016), FAJEJFNLIAM: APCFNMEIDEM.IDCLFCHCJHK("BtnIcon", "Icon_Btn_Confirm"), JOAJDJJFJNL: APCFNMEIDEM.IDCLFCHCJHK("BtnIcon", "Icon_Btn_Back"), FGEANDDHBBM: fGEANDDHBBM, FCMKJABEDAA: fCMKJABEDAA, GJLMBIAACPN: (object param) =>
			{
				LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
				CS_0024_003C_003E8__locals6.callback?.Invoke();
			}, BJCDOJOJFDD: (object d) =>
			{
				LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
				CS_0024_003C_003E8__locals6.leaveParty?.Invoke();
			}, DCMFMMPBBHK: (object data) =>
			{
			});
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(810073), HOMJKCMHFCE.OEFJKLGKDEC(802712), null, (object obj) =>
			{
				LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
				CS_0024_003C_003E8__locals6.callback?.Invoke();
			});
		}
		else
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(810073), HOMJKCMHFCE.OEFJKLGKDEC(810108), null, (object obj) =>
			{
				LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
				CS_0024_003C_003E8__locals6.callback?.Invoke();
			});
		}
	}

	private void PCGDLBAEEFE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
		{
			LoggerHelper.Info("[LobbyTutorial] 事件触发的进行中的引导Group  禁止Npc对话");
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MMPMNJPNLMI(PBGNLEHEPMN: true);
		object obj = DKMPBDOFJNA.PGLIFEADPLM;
		uint num = 0u;
		if (obj is PNHHNAFLGMA)
		{
			EMDFHJKIHHH = obj as PNHHNAFLGMA;
			num = EMDFHJKIHHH.LDIAODDCMCN();
		}
		GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(num);
		Transform head = gPDCPOHFKPD.LLJMDMEOLKJ.GetComponent<ModelBonesGroup>().Head;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HHCMIKJJFEK>(head);
		OMKELJEMNAK = true;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IMMHICLAOND(num);
		if (EMDFHJKIHHH != null)
		{
			GKAMJPPDEBI = new HashSet<IHHBMCADHEK>();
			if (EMDFHJKIHHH != null)
			{
				GKAMJPPDEBI.Add(EMDFHJKIHHH);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HLDPJGJBNNC();
			EIJGODIFCLC(BBABDCGEBPN: false);
			List<JJMMCMGCCEC> iNEHPNBGDFA = new List<JJMMCMGCCEC>(IKELBAHAKOG);
			NINEOJKBKAB(JMIBAFKJDJF: false);
			if (!AVG3DMainSystem.IMEHFOJFKKB.FakeLobbyAVG3DEditor)
			{
				OEDINEKNEDO oEDINEKNEDO = Singleton<ELCLECKEIGP>.Instance.FMIDLLOIGAK(num);
				if (oEDINEKNEDO != null)
				{
					BMHEINLLMAH(oEDINEKNEDO.CMCMCAKGOKJ, gPDCPOHFKPD, iNEHPNBGDFA);
				}
			}
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HHJGFJKAKJM(gPDCPOHFKPD.EJCKGNGCMLF?.Head ?? gPDCPOHFKPD.LLJMDMEOLKJ.transform);
	}

	public void BILJJOLJNMK(KIFAHDCJPML JNDFOMBONDE)
	{
		HDFJHJOCJEK(NGADOECMJMP: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CLJAJIFEIAH(NMBFAHLNFFF: false);
	}

	public void NOHOLNGGCOI(AGHCPJJAOJM JDCNJBCDKIP)
	{
		HDFJHJOCJEK(NGADOECMJMP: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CLJAJIFEIAH(NMBFAHLNFFF: true);
	}

	public void MKOOGANJHHG(KIFAHDCJPML JNDFOMBONDE)
	{
		HDFJHJOCJEK(NGADOECMJMP: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NAPGBCPLJIK(DOPNDNCHIAB: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CLJAJIFEIAH(NMBFAHLNFFF: false);
		DNINBMEIOKO();
	}

	public void ICJJOOLCNCM(bool INFEBKGHJIF)
	{
		HAMLMODPKNK = INFEBKGHJIF;
		JMLBCEOHGOI();
	}

	private void MNFKIEJMOLH(AFGEEMHBOHI ILBHDFODPJI, JJMMCMGCCEC EPJAHAECLPO)
	{
		ILBHDFODPJI.PKBKGFGNFBL(EPJAHAECLPO, this);
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF item in Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).DBALCHDINCE().Reverse())
		{
			if (item.LLODOHKONNJ.NHKPCEKHMKG == 40000)
			{
				break;
			}
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(item.LLODOHKONNJ.NHKPCEKHMKG);
		}
	}

	private void IHNOMCDGFCN(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyFurnitureShop))
		{
			Singleton<OILGONAIODM>.Instance.FPENJGLDMPE();
		}
	}

	private void HFLOGOBDNFA(HashSet<IHHBMCADHEK> CDJEKNIIILO)
	{
		if (HBOAABNJMAE())
		{
			return;
		}
		IKELBAHAKOG.Clear();
		HCHBJKFIALN.Clear();
		foreach (IHHBMCADHEK item in CDJEKNIIILO)
		{
			if (item is EventTriggerPlace eventTriggerPlace && eventTriggerPlace.lobbyEventData.EventAlivetype == NHKMFJNKABH.Auto)
			{
				eventTriggerPlace.lobbyEventData.ICMNGAMEHMG();
				continue;
			}
			uint num = item.ECPJNEDJIEA();
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(num);
			uint num2 = item.IJGFCLHOGPL();
			if (num2 != 0 && BNBIEELLEML.BAPPFLKMIFO(LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num2)).IndexOf(914u) > -1)
			{
				IKELBAHAKOG.Add(new JJMMCMGCCEC(item, () =>
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.IHMIGPPBMCB.GPPMKNGPIJC));
				}, 914u));
			}
			if (kOALNCOOKKG != null && !kOALNCOOKKG.FGHPJNKLJLD && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal)
			{
				if (!HCHBJKFIALN.Contains(num) && KOALNCOOKKG.KPDAIDKKHHO(num))
				{
					IKELBAHAKOG.Add(KENNGDEHNGF(num));
					HCHBJKFIALN.Add(num);
				}
			}
			else if (LKPKEOCIFAI.AKFPNKIJMND.GetDataById(num, ignoreEmpty: true) != null)
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
				{
					if (Singleton<KCCEOAPFOEH>.Instance.KPNPBMFEDGA(num))
					{
						IDKOFCCHNCP(item);
					}
				}
				else
				{
					IDKOFCCHNCP(item);
				}
			}
			else
			{
				IDKOFCCHNCP(item);
			}
			if (item is CCPPHOGIHJP cCPPHOGIHJP)
			{
				cCPPHOGIHJP.DIMJCGEOLIH();
			}
		}
		GANICGOMOGN();
	}

	private void PIODAMAGHMJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IKELBAHAKOG.Clear();
		GANICGOMOGN();
	}

	private void JOLMNGADNMA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DNINBMEIOKO();
	}

	private void KPIMKHJEPBD()
	{
		PCDBOMPJOBJ?.OFCHJEBIIKP();
		PCDBOMPJOBJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPNAMLNEDMJ) =>
		{
			HGNMJFIDCHD(!Singleton<BNBBMLJDNKF>.Instance.FKCHJAMOABJ());
		});
	}

	private void JFICDPDLMJE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MMAFKFHKKBH = ICFJNIIILKJ.FreeMove;
	}

	[CompilerGenerated]
	private void LKCIDAPJGNF(object BPNAMLNEDMJ)
	{
		HGNMJFIDCHD(!Singleton<BNBBMLJDNKF>.Instance.FKCHJAMOABJ());
	}

	private void JIENBHIFLOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		if (JNPMGKOGMMO != null && JNPMGKOGMMO.NHKPCEKHMKG == num)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HDOBCHJAKAO>(true);
			JNPMGKOGMMO = null;
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		JFIJHGMFIDH.IMEHFOJFKKB?.GCOIBHGFMOC();
	}

	private void FBIBJMDICPO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.SwitchInteractBtn, JOLMNGADNMA);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.WalkStateChangedEvent, OMILJJENABO);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnNpcDialogInteract, PCGDLBAEEFE);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnClickLobbyInterTutorialGun, AAAMKBBMFPG);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnNpcDialogInteractExit, MCFOLLAFBOM);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnNpcDialogInteractGacha, INAPMCLFGPD);
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnTutorialInter, PIODAMAGHMJ);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.ExitInteractState, PCOBGJAPCKM);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyEventCompleted, AHLKMEHOHBH);
		Singleton<MessageSystemEx>.Instance.AddListener(301081u, KKBJJJIGFGO);
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
		MLMKNPCIAIB(BEPKGMHGKDF.OnEnterGame, LBHEOLGFPHM);
		MLMKNPCIAIB(41323u, DLHBAHIGMHG);
		MLMKNPCIAIB(41309u, MKJHFFLDPML);
		MLMKNPCIAIB(41306u, JDOCBLCNHHN);
		MLMKNPCIAIB(41321u, PFLONAMGJMN);
		MLMKNPCIAIB(41322u, KHLBLAPDKPE);
		MLMKNPCIAIB(BEPKGMHGKDF.OnLobbyTutorialShowTarget, IPFPMHONJKF);
		MLMKNPCIAIB(BEPKGMHGKDF.OnLobbyTutorialShowCommanderTalk, CLFBJLNPGCB);
		MLMKNPCIAIB(BEPKGMHGKDF.OnLobbyShowCommanderSingleTalk, PJEGKJIBCEB);
		MLMKNPCIAIB(1045u, EEPOBLHPDAI);
		MLMKNPCIAIB(BEPKGMHGKDF.OnLobbyRoomChanged, JBELLOILEPB);
		MLMKNPCIAIB(BEPKGMHGKDF.OnLobbyMainPanelBlackBg, LBFPJBBLLAL);
		MLMKNPCIAIB(BEPKGMHGKDF.OnLobbyMainPanelBlockClick, OEPDBHFJABD);
		MLMKNPCIAIB(BEPKGMHGKDF.OnLobbyChangeRoleSex, LBCDPCDFMCC);
		MLMKNPCIAIB(BEPKGMHGKDF.PartyInteractItem, JCGKNAGFPAJ);
		MLMKNPCIAIB(BEPKGMHGKDF.PartyInteractItemEnd, IIODAKFMEBC);
		MLMKNPCIAIB(BEPKGMHGKDF.PartyInteractItemDes, ANOIDOMDDDD);
		MLMKNPCIAIB(BEPKGMHGKDF.PartyRefresh, NENGHJGMEBE);
		MLMKNPCIAIB(BEPKGMHGKDF.ShowOrHideInteractBtn, ALMBBKJPGED);
		MLMKNPCIAIB(BEPKGMHGKDF.IsOnlyDoorCanInteract, GDHHOAAAJJH);
		MLMKNPCIAIB(BEPKGMHGKDF.ShowLobbyMainFadeIn, CLBNALCKJCK);
		MLMKNPCIAIB(BEPKGMHGKDF.OnClickAnimaDoor, MIOGNOODFGL);
		MLMKNPCIAIB(BEPKGMHGKDF.OnClickMayling, BPNAELNNOFH);
		MLMKNPCIAIB(BEPKGMHGKDF.ResetLeaveState, JFICDPDLMJE);
		MLMKNPCIAIB(BEPKGMHGKDF.OnCleanliness_EventStart, HIBKFMHIHCJ);
		MLMKNPCIAIB(BEPKGMHGKDF.OnCleanliness_DailyQuestStart, IEJCMJLJAJM);
		MLMKNPCIAIB(BEPKGMHGKDF.OnCleanliness_CreateItemAfter, INJJMLFMFJH);
		MLMKNPCIAIB(BEPKGMHGKDF.RoomAllDoorLoaded, PFHDCMODIKF);
		MLMKNPCIAIB(BEPKGMHGKDF.OnCleanliness_RemoveCLEventData, DMJIFJHGFNL);
		MLMKNPCIAIB(BEPKGMHGKDF.OnCleanliness_ChangeNodeId, HMBFHAIOEGN);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN += GBMLOPPDCKN;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGDOHCBPJHH += NGDOHCBPJHH;
		UIRedPointWatcher.FNHOIPPPNIL(MKOPEMAHGFL, "Main/LobbyDailyQuest");
		AJIGPJOAAPI();
		UIRedPointWatcher.FNHOIPPPNIL(BDFEIOIGCHJ, "Main/Lobby/LoveUp", (string FHDPDMJOAGI, int CCFNJIAIHMB) =>
		{
			if (CCFNJIAIHMB > 0)
			{
				FONBBIIGCCJ.SetBool("Bool", value: true);
			}
			else
			{
				FONBBIIGCCJ.SetBool("Bool", value: false);
			}
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		PCDBOMPJOBJ?.OFCHJEBIIKP();
		IFOOJHGDAKD();
	}

	private void PCOBGJAPCKM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IHHBMCADHEK iHHBMCADHEK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.AEAEJFGCDFP;
		if (iHHBMCADHEK != null && iHHBMCADHEK.DLIJLAAOKHN())
		{
			IMHBOOEIAIA(HAGLNLAFGNA: false);
			JCBAKHMCBJD(iHHBMCADHEK);
		}
	}

	[CompilerGenerated]
	private void NCLOINGFHLM(string FHDPDMJOAGI, int CCFNJIAIHMB)
	{
		if (CCFNJIAIHMB > 0)
		{
			FONBBIIGCCJ.SetBool("Bool", value: true);
		}
		else
		{
			FONBBIIGCCJ.SetBool("Bool", value: false);
		}
	}

	private void BDBJGFECMEF()
	{
		foreach (DLNKAJIPDLH item in JJNIDFCECDM)
		{
			item.MHEEICBDOEE();
		}
		JJNIDFCECDM.Clear();
	}

	private void INAPMCLFGPD(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void GCHNCONHMEO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ExitInteractState, null, null);
	}

	private void MODICEEOPPK()
	{
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
			IJDBJPJHKLJ();
		}
	}

	private void HKHMHMAIKOK(bool HAGLNLAFGNA)
	{
		KMKFIOILMNF(!HAGLNLAFGNA);
		BJNKGADJLIC = HAGLNLAFGNA;
	}

	[CompilerGenerated]
	private void GIMBBMNOHEJ(object FMDHHEJLPML)
	{
		OKJJCNFHMNC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void BPNAELNNOFH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IKELBAHAKOG.Clear();
		KMKFIOILMNF(HAGLNLAFGNA: false);
	}

	private JJMMCMGCCEC KENNGDEHNGF(uint FCPGFIFHLFO)
	{
		LHNPGLGEHDP CS_0024_003C_003E8__locals3 = new LHNPGLGEHDP();
		CS_0024_003C_003E8__locals3.furnitureId = FCPGFIFHLFO;
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(CS_0024_003C_003E8__locals3.furnitureId);
		string gKLHMFMBJBG = HOMJKCMHFCE.OEFJKLGKDEC(800423, kOALNCOOKKG.OEGPPIBHOMI.FOPCBDDHLAB.EFBNCCHMFCE);
		MGOAMDMNJND = new JJMMCMGCCEC(null, gKLHMFMBJBG, () =>
		{
			CJEECKCOALA.GIFIECIOHNA gIFIECIOHNA = new CJEECKCOALA.GIFIECIOHNA
			{
				JFFHGMLMFFD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH,
				HDMALLJCHOM = CS_0024_003C_003E8__locals3.furnitureId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA);
		}, "Lobby_Inter_Clear");
		return MGOAMDMNJND;
	}

	private void PFHDCMODIKF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EGGKAEJCPHO();
	}

	private void OMILJJENABO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PDOCNHDPILG.DBMKKEFBMDF(((bool)DKMPBDOFJNA.PGLIFEADPLM) ? HOMJKCMHFCE.OEFJKLGKDEC(810002) : HOMJKCMHFCE.OEFJKLGKDEC(810001));
	}

	private void HLEBHMOHAPF(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMap))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMapPanel);
		}
	}

	private void GDHHOAAAJJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KMKFIOILMNF(HAGLNLAFGNA: false);
	}

	private bool HBOAABNJMAE()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.ODNLJCLKNAI == HJFIHDFHLNM.MFGCJEJKJNM.Interacting && EMDFHJKIHHH == null)
		{
			return true;
		}
		return false;
	}

	private void BMHEINLLMAH(uint KANBFHACCCK, GPDCPOHFKPD KKJNOCOJFFI, List<JJMMCMGCCEC> INEHPNBGDFA)
	{
		LoggerHelper.Info($"PlayNpcDialogInteractAVG avgId: {KANBFHACCCK}");
		if (KANBFHACCCK == 0)
		{
			return;
		}
		BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(KANBFHACCCK);
		bIMHIAPDNGO.FOPAOAMGKIC = "";
		bIMHIAPDNGO.CFHGBHAACBC(new List<BIMHIAPDNGO.NKPEAEEOLKI>
		{
			new BIMHIAPDNGO.NKPEAEEOLKI(KKJNOCOJFFI.GHOANJEJADK, KKJNOCOJFFI)
		});
		bIMHIAPDNGO.AOGMLPPEDNC(() =>
		{
		});
		bIMHIAPDNGO.JAGIHOMJNHF(() =>
		{
		});
		List<BIMHIAPDNGO.CGOOJLLCNAG> list = new List<BIMHIAPDNGO.CGOOJLLCNAG>();
		for (int num = 0; num < INEHPNBGDFA.Count; num++)
		{
			AIJGOBAIOGB CS_0024_003C_003E8__locals5 = new AIJGOBAIOGB();
			CS_0024_003C_003E8__locals5.furnitureInteractData = INEHPNBGDFA.get_Item(num);
			list.Add(new BIMHIAPDNGO.CGOOJLLCNAG(CS_0024_003C_003E8__locals5.furnitureInteractData.JCKKEMPFJOB, () =>
			{
				CS_0024_003C_003E8__locals5.furnitureInteractData.LFOBCGNGCPB();
			}, CS_0024_003C_003E8__locals5.furnitureInteractData.CMDEJGAGEPA, (uint)num, "", JGOFOKFGDKI: false, CS_0024_003C_003E8__locals5.furnitureInteractData.HOKPDKBCBCF.BAPDIFPPHLH));
		}
		bIMHIAPDNGO.MANDJJAKHKB(0u, list);
		bIMHIAPDNGO.PGLJAGLMHGK = false;
		bIMHIAPDNGO.KHPCDEPPEFH = false;
		AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
	}

	private bool DNINBMEIOKO()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.ODNLJCLKNAI == HJFIHDFHLNM.MFGCJEJKJNM.Interacting)
		{
			HKHMHMAIKOK(HAGLNLAFGNA: true);
			return false;
		}
		HKHMHMAIKOK(HAGLNLAFGNA: false);
		HashSet<IHHBMCADHEK> hashSet = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FPHNIPLIJBK();
		HashSet<IHHBMCADHEK> hashSet2 = new HashSet<IHHBMCADHEK>(hashSet.Except(GKAMJPPDEBI));
		HashSet<IHHBMCADHEK> hashSet3 = new HashSet<IHHBMCADHEK>(GKAMJPPDEBI.Except(hashSet));
		GKAMJPPDEBI = hashSet;
		if (hashSet2.Count <= 0 && hashSet3.Count <= 0)
		{
			return false;
		}
		HashSet<IHHBMCADHEK>.Enumerator enumerator = GKAMJPPDEBI.GetEnumerator();
		while (enumerator.MoveNext())
		{
			IHHBMCADHEK current = enumerator.Current;
			if (!Singleton<BMBOLPLPHGK>.Instance.GHNBGJIIIKH(current.ECPJNEDJIEA()) && Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(current.ECPJNEDJIEA()))
			{
				GKAMJPPDEBI.Remove(current);
				enumerator = GKAMJPPDEBI.GetEnumerator();
			}
		}
		if (!LLILBLLCHFJ())
		{
			return false;
		}
		HFLOGOBDNFA(GKAMJPPDEBI);
		return true;
	}

	private void HDFJHJOCJEK(bool NGADOECMJMP)
	{
		HCJBONGGNMG = NGADOECMJMP;
		JMLBCEOHGOI();
	}

	private void IIODAKFMEBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info("OnPartyItemInteractExit");
		DLODMMBEMDK(NGADOECMJMP: true);
		MNMOPKHDLME lCHDHKPOFMB = new MNMOPKHDLME(BFEPAPJNADG: true, 0.5f);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HDOBCHJAKAO>(lCHDHKPOFMB);
	}

	private AFGEEMHBOHI POOKMPJLMEB()
	{
		return new AFGEEMHBOHI(KPJCAJLBEAK.GHHMGPGKEBD().transform);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (!GJCCMKGJDGM)
		{
			LHONBKLMPGA();
			GJCCMKGJDGM = true;
		}
	}

	private void GANICGOMOGN()
	{
		IKELBAHAKOG = (from o in (from p in IKELBAHAKOG
				group p by (p.LPKHEECLCMA == 802) ? (p.JCKKEMPFJOB + p.LMCIGHJDKFN.ECPJNEDJIEA()) : p.JCKKEMPFJOB).Select((Func<IGrouping<string, JJMMCMGCCEC>, JJMMCMGCCEC>)((IGrouping<string, JJMMCMGCCEC> g) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}))
			orderby o.DGHHDPMHDAG
			select o).ThenBy((JJMMCMGCCEC o) =>
		{
			GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
			if (null == gameObject)
			{
				return 0f;
			}
			if (o.LMCIGHJDKFN == null)
			{
				return 0f;
			}
			GameObject gameObject2 = o.LMCIGHJDKFN.GCOOLHFBGDC();
			if (gameObject2 == null)
			{
				return 0f;
			}
			float result = 0f;
			if (o.LMCIGHJDKFN is PNHHNAFLGMA || o.LMCIGHJDKFN is CNHPMEBOKJK)
			{
				result = Vector3.Distance(gameObject2.transform.position, gameObject.transform.position);
			}
			else
			{
				uint num6 = o.LMCIGHJDKFN.IJGFCLHOGPL();
				if (num6 != 0)
				{
					KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num6);
					if (dataById == null)
					{
						return 0f;
					}
					Vector3 position = gameObject.transform.position;
					result = Vector3.Distance(gameObject2.transform.TransformPoint(HJFIHDFHLNM.NFDAGKBGOFP(dataById)), position);
				}
			}
			return result;
		}).ToList();
		KMKFIOILMNF(IKELBAHAKOG.Count > 0);
		for (int num = 0; num < JIKBFNALBJI.Count; num++)
		{
			JIKBFNALBJI.get_Item(num).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		foreach (KeyValuePair<IHHBMCADHEK, List<AFGEEMHBOHI>> item in ADHGJCEGKKC)
		{
			item.Value.Clear();
		}
		for (int num2 = 0; num2 < IKELBAHAKOG.Count; num2++)
		{
			AFGEEMHBOHI aFGEEMHBOHI = null;
			if (num2 >= JIKBFNALBJI.Count)
			{
				aFGEEMHBOHI = POOKMPJLMEB();
				JIKBFNALBJI.Add(aFGEEMHBOHI);
			}
			else
			{
				aFGEEMHBOHI = JIKBFNALBJI.get_Item(num2);
			}
			MNFKIEJMOLH(aFGEEMHBOHI, IKELBAHAKOG.get_Item(num2));
			if (IKELBAHAKOG.get_Item(num2).LMCIGHJDKFN != null)
			{
				if (!ADHGJCEGKKC.TryGetValue(IKELBAHAKOG.get_Item(num2).LMCIGHJDKFN, out var value))
				{
					value = new List<AFGEEMHBOHI>();
					ADHGJCEGKKC.Add(IKELBAHAKOG.get_Item(num2).LMCIGHJDKFN, value);
				}
				value.Add(aFGEEMHBOHI);
			}
			aFGEEMHBOHI.AGHHMENBCAK(IDJOLHPECMD: true);
			aFGEEMHBOHI.EJAECFLOJOO(IDJOLHPECMD: false);
		}
		if (IKELBAHAKOG.Count <= 0)
		{
			return;
		}
		int num3 = 0;
		if (MOPBLKPCMDO != null)
		{
			int num4 = IKELBAHAKOG.IndexOf(MOPBLKPCMDO.PMGHOCCIKBP);
			if (num4 > -1)
			{
				num3 = num4;
			}
		}
		for (int num5 = 0; num5 < IKELBAHAKOG.Count; num5++)
		{
			JIKBFNALBJI.get_Item(num5).OCJHPGDFPFE(num5 == num3);
		}
		LKCIHIEPDBD(JIKBFNALBJI.get_Item(num3));
	}

	private void DLHBAHIGMHG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
		if (mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 40000)
		{
			EOCELAPJNCM();
		}
	}

	private void DHNHIIDKHEN(uint FGGOFDJBDKM)
	{
		Animator component = MJJFIFEMOPC.GetComponent<Animator>();
		if (component != null)
		{
			bool flag = Singleton<ELCLECKEIGP>.Instance.LFAAEDIHGDG(FGGOFDJBDKM);
			bool flag2 = Singleton<ELCLECKEIGP>.Instance.IKGEFCKIADF(FGGOFDJBDKM);
			bool flag3 = Singleton<ELCLECKEIGP>.Instance.ICBIBALHGNM(FGGOFDJBDKM);
			bool flag4 = Singleton<ELCLECKEIGP>.Instance.AGDDNCFCCJO(FGGOFDJBDKM);
			bool flag5 = Singleton<ELCLECKEIGP>.Instance.HJKDEAHPGOO(FGGOFDJBDKM);
			GAJNCKLOGEA = !flag5 || (!flag && !flag2 && !flag3 && !flag4);
			component.SetBool("Bool", GAJNCKLOGEA);
		}
	}

	private bool JAABMMLOEDL()
	{
		if (JFCCBENEIEH)
		{
			MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(810073), HOMJKCMHFCE.OEFJKLGKDEC(810160), (object BPNAMLNEDMJ) =>
			{
				JFCCBENEIEH = false;
				LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
			}, isForceShow: true);
		}
		return JFCCBENEIEH;
	}

	public int HIAEGBGMBNN()
	{
		return IKELBAHAKOG.Count;
	}

	private void EIJGODIFCLC(bool BBABDCGEBPN = true)
	{
		if (HBOAABNJMAE() || !LLILBLLCHFJ())
		{
			return;
		}
		bool flag = EMDFHJKIHHH != null;
		HashSet<IHHBMCADHEK> hashSet = new HashSet<IHHBMCADHEK>();
		if (flag)
		{
			if (EMDFHJKIHHH != null)
			{
				hashSet.Add(EMDFHJKIHHH);
			}
		}
		else
		{
			hashSet.AddRange(GKAMJPPDEBI);
		}
		bool flag2 = false;
		List<JJMMCMGCCEC> list = new List<JJMMCMGCCEC>();
		foreach (IHHBMCADHEK item in hashSet)
		{
			uint num = item.ECPJNEDJIEA();
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(num);
			if (flag)
			{
				if (EMDFHJKIHHH != null)
				{
					list.AddRange(EMDFHJKIHHH.NHBBBPEOBAJ());
				}
				flag2 = true;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GEKHIFHGFFC(NMBFAHLNFFF: false);
			}
			else if (kOALNCOOKKG != null && kOALNCOOKKG.FGHPJNKLJLD)
			{
				list.AddRange(item.NLDHIFCKILC());
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GEKHIFHGFFC(NMBFAHLNFFF: true);
			}
			if (kOALNCOOKKG != null)
			{
				if (kOALNCOOKKG.FGHPJNKLJLD)
				{
					if (HCHBJKFIALN.Contains(item.ECPJNEDJIEA()))
					{
						HCHBJKFIALN.Remove(item.ECPJNEDJIEA());
					}
				}
				else if (!HCHBJKFIALN.Contains(num) && KOALNCOOKKG.KPDAIDKKHHO(num))
				{
					list.Add(KENNGDEHNGF(num));
					HCHBJKFIALN.Add(num);
				}
			}
			if (flag2)
			{
				break;
			}
		}
		IKELBAHAKOG = list;
		if (BBABDCGEBPN)
		{
			GANICGOMOGN();
		}
		else
		{
			KMKFIOILMNF(HAGLNLAFGNA: false);
		}
	}

	private void MIOGNOODFGL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IKELBAHAKOG.Clear();
		KMKFIOILMNF(HAGLNLAFGNA: false);
	}

	private void PJEGKJIBCEB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.PGLIFEADPLM;
		string[] cEKANOJKCOD = DKMPBDOFJNA.NGKDJOAJPGD as string[];
		if (num > 0)
		{
			NBCOCONHAGA((uint)num, cEKANOJKCOD);
		}
	}

	private void MFNNAKKODCF()
	{
		OEMIHHEKCOB.KJKHOEOBEPE(JLDANEKNAAH: false);
		EBEGPCOONLJ.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + $"{Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL:D2}";
		if (Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL >= Singleton<KCCEOAPFOEH>.Instance.MBMKNNBPBHF)
		{
			NONOJEAOEBG.fillAmount = 1f;
			return;
		}
		float fillAmount = Singleton<KCCEOAPFOEH>.Instance.FLFMMJELAOK();
		NONOJEAOEBG.fillAmount = fillAmount;
	}

	private AFGEEMHBOHI KJBDOPNANLG()
	{
		if (GBDCNDPMDFL.Count <= 0)
		{
			return POOKMPJLMEB();
		}
		AFGEEMHBOHI aFGEEMHBOHI = GBDCNDPMDFL.Dequeue();
		aFGEEMHBOHI.LLJMDMEOLKJ.SetActive(value: true);
		aFGEEMHBOHI.LLJMDMEOLKJ.transform.SetSiblingIndex(int.MaxValue);
		return aFGEEMHBOHI;
	}

	private void MKJHFFLDPML(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool lMMBPNLNOLA = true;
		if (DKMPBDOFJNA.PGLIFEADPLM != null && !(bool)DKMPBDOFJNA.PGLIFEADPLM)
		{
			lMMBPNLNOLA = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		}
		HGNMJFIDCHD(lMMBPNLNOLA);
	}

	private void JFHNPLGFAAA()
	{
		MKOPEMAHGFL = KAJGMOMGHJI.transform.Find("Root/Trans_RedPoint") as RectTransform;
		AGFNBGHOMGC = GAOCDPJLMLH.transform.Find("Root/Trans_RedPoint") as RectTransform;
		int num = PlayerPrefs.GetInt(MGIECHFJMIH, 0);
		AGFNBGHOMGC.KJKHOEOBEPE(num == 0);
	}

	private bool HLEIKBBAKFP()
	{
		if (!Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO && Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG != 0)
		{
			IFOOJHGDAKD();
			DKGFBKGAMBF.PMOJKNFGDMF lCHDHKPOFMB = new DKGFBKGAMBF.PMOJKNFGDMF();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLvUpDialog, lCHDHKPOFMB);
			return true;
		}
		return false;
	}

	private void ALMBBKJPGED(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (bool.TryParse(DKMPBDOFJNA.NGKDJOAJPGD.ToString(), out var result))
		{
			HJPIIJONOKL = result;
		}
		else
		{
			HJPIIJONOKL = true;
		}
	}

	private void KHLBLAPDKPE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HGNMJFIDCHD(LMMBPNLNOLA: false);
	}

	public void HGNMJFIDCHD(bool LMMBPNLNOLA = true)
	{
		if (AVG3DMainSystem.IMEHFOJFKKB.AAFAIEOHGEC())
		{
			return;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
		if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != 40000)
		{
			if (LMMBPNLNOLA)
			{
				BMNGKBPFDNP();
			}
		}
		else
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.OEBMDCNMAAH())
			{
				return;
			}
			if (Singleton<BNBBMLJDNKF>.Instance.EECPPKBPHHN() || Singleton<EEDEOLNDCFF>.Instance.JPMILICIOEE() || Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG != 0)
			{
				if (!EOCELAPJNCM())
				{
					BMNGKBPFDNP();
				}
			}
			else
			{
				BMNGKBPFDNP();
			}
		}
	}

	private void MDFGMGEEJBN(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyCamera))
		{
			OOKFJGMHLJB.NIJFPKFILIB nIJFPKFILIB = new OOKFJGMHLJB.NIJFPKFILIB(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO);
			nIJFPKFILIB.DGPCEFJHGBL = JGOFFJBHLNJ.KANKMOKFEMF.Settings;
			nIJFPKFILIB.FKFCBLDGDBG = OOKFJGMHLJB.BLCCFHPAEGE.EEHDMHBCHJB.Others;
			nIJFPKFILIB.LOCPAEIAEGL = DNPKFIHHJJF.LobbySetting;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoPanel, nIJFPKFILIB);
		}
	}

	public void COPMNFEMLDG()
	{
	}

	public void NINEOJKBKAB(bool JMIBAFKJDJF)
	{
		if (JMIBAFKJDJF)
		{
			IKELBAHAKOG.Clear();
			KMKFIOILMNF(HAGLNLAFGNA: false);
			KLDIBCLDIBA = true;
		}
		else
		{
			IKELBAHAKOG.Clear();
			KMKFIOILMNF(HAGLNLAFGNA: false);
		}
	}

	private void HIBKFMHIHCJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	[CompilerGenerated]
	private void PCLHBFCLBCD(object BPNAMLNEDMJ)
	{
		JFCCBENEIEH = false;
		LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
		Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
	}

	private void NGDOHCBPJHH(uint AFLCEBKJOLG)
	{
		IHHBMCADHEK iHHBMCADHEK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.AEAEJFGCDFP;
		if (iHHBMCADHEK != null && iHHBMCADHEK.DLIJLAAOKHN())
		{
			bool flag = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NFPCBJLKFBL;
			IMHBOOEIAIA(HAGLNLAFGNA: false);
			JCBAKHMCBJD(iHHBMCADHEK);
			if (!flag)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
			}
		}
	}

	private void MCFOLLAFBOM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (KODADNOCELN)DKMPBDOFJNA.PGLIFEADPLM;
		EMDFHJKIHHH = null;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FPAHJNMANEB();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MMPMNJPNLMI(PBGNLEHEPMN: false);
		if (OMKELJEMNAK)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HDOBCHJAKAO>();
			OMKELJEMNAK = false;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IMMHICLAOND(0u, DJNBBCOAHGC: false);
	}

	private void EIBNDHKJDOM(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMaylingConfig))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMeilingSettingDialog);
		}
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		BBECAKHIEOI(() =>
		{
			Singleton<KOOODOBOGBA>.Instance.OALFCOELJJL();
		}, null, DJKBBMOMJNC: true);
	}

	private void IEJCMJLJAJM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EGGKAEJCPHO();
	}

	private void LBCDPCDFMCC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JFCCBENEIEH = true;
	}

	private void KKBJJJIGFGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH().LLODOHKONNJ.NHKPCEKHMKG == 40000)
		{
			KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.PGLIFEADPLM;
			if (gMLPMNKCHCO.NHKPCEKHMKG != 52 && gMLPMNKCHCO.NHKPCEKHMKG != 20 && (KOOODOBOGBA.OFPKOLFGBEM)DKMPBDOFJNA.NGKDJOAJPGD == KOOODOBOGBA.OFPKOLFGBEM.SystemInfo)
			{
				JNPMGKOGMMO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.PGLIFEADPLM;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>(null, OLNCIOJLKNH: true);
			}
		}
	}

	private void GOGANFGBJAL(bool HAGLNLAFGNA)
	{
		ONLIOHFNHKP.SetBool("Bool", HAGLNLAFGNA);
		Animator component = IFFKPHHMPPN.GetComponent<Animator>();
		if (!PCMHOEGENNA)
		{
			PCMHOEGENNA = true;
			IFFKPHHMPPN.KJKHOEOBEPE(JLDANEKNAAH: true);
			for (int i = 0; i < IFFKPHHMPPN.childCount; i++)
			{
				PCKeyComponent componentInChildren = IFFKPHHMPPN.GetChild(i).GetComponentInChildren<PCKeyComponent>(includeInactive: true);
				if (!(componentInChildren != null))
				{
					continue;
				}
				switch (IFFKPHHMPPN.GetChild(i).name)
				{
				case "Btn_Meiling":
					if (DOIOJOLGDHH == null)
					{
						if (componentInChildren.transform.childCount <= 0)
						{
							DOIOJOLGDHH = new PAJHHBEOKAA(componentInChildren.GPJCOMGOKNB().transform);
						}
						else
						{
							DOIOJOLGDHH = new PAJHHBEOKAA(componentInChildren.transform.Find("PCKey_Content"));
						}
					}
					DOIOJOLGDHH.NHAONKJBFNO("X");
					break;
				case "Btn_Look":
				{
					if (FOFHCONLOGG == null)
					{
						if (componentInChildren.transform.childCount <= 0)
						{
							FOFHCONLOGG = new PAJHHBEOKAA(componentInChildren.GPJCOMGOKNB().transform);
						}
						else
						{
							FOFHCONLOGG = new PAJHHBEOKAA(componentInChildren.transform.Find("PCKey_Content"));
						}
					}
					Sprite sprite = APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse2.png");
					if (sprite != null)
					{
						FOFHCONLOGG.HACMGHNIMIE(sprite);
					}
					else
					{
						FOFHCONLOGG.NHAONKJBFNO("MouseR");
					}
					break;
				}
				case "Btn_Photo":
					if (NFKADBHBCCN == null)
					{
						if (componentInChildren.transform.childCount <= 0)
						{
							NFKADBHBCCN = new PAJHHBEOKAA(componentInChildren.GPJCOMGOKNB().transform);
						}
						else
						{
							NFKADBHBCCN = new PAJHHBEOKAA(componentInChildren.transform.Find("PCKey_Content"));
						}
					}
					NFKADBHBCCN.NHAONKJBFNO("C");
					break;
				case "Btn_Visual":
					if (INCPCCLLEEE == null)
					{
						if (componentInChildren.transform.childCount <= 0)
						{
							INCPCCLLEEE = new PAJHHBEOKAA(componentInChildren.GPJCOMGOKNB().transform);
						}
						else
						{
							INCPCCLLEEE = new PAJHHBEOKAA(componentInChildren.transform.Find("PCKey_Content"));
						}
					}
					INCPCCLLEEE.NHAONKJBFNO("V");
					break;
				case "Btn_Set":
					if (EJOGFBPHEGK == null)
					{
						if (componentInChildren.transform.childCount <= 0)
						{
							EJOGFBPHEGK = new PAJHHBEOKAA(componentInChildren.GPJCOMGOKNB().transform);
						}
						else
						{
							EJOGFBPHEGK = new PAJHHBEOKAA(componentInChildren.transform.Find("PCKey_Content"));
						}
					}
					EJOGFBPHEGK.NHAONKJBFNO("E");
					break;
				}
			}
		}
		component.SetTrigger(HAGLNLAFGNA ? "FadeIn" : "FadeOut");
		KFLKAICKMGB.interactable = HAGLNLAFGNA;
		KCJKGAOLOFC.interactable = HAGLNLAFGNA;
		EHHCDDFNJNL.interactable = HAGLNLAFGNA;
		CJEIGJMALJM.interactable = HAGLNLAFGNA && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMaylingConfig);
	}

	private void OEPDBHFJABD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((uint)DKMPBDOFJNA.PGLIFEADPLM != 0)
		{
			HLEEKAENBOM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			HLEEKAENBOM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void PDKHEPDCPKG(GameObject PJIBLJBPEAO)
	{
		/*Error: starg 230 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_000c: Stack underflow*/;
		/*Error near IL_000c: Unknown opcode: 0xFB*/;
	}

	private void AAAMKBBMFPG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IKELBAHAKOG.Clear();
		KMKFIOILMNF(HAGLNLAFGNA: false);
	}

	private void AJIGPJOAAPI()
	{
		bool jLDANEKNAAH = Singleton<KCCEOAPFOEH>.Instance.JDJONHKPFIB() > 0;
		HCCCMKBBEIF.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void LHONBKLMPGA()
	{
		CPABNECANMF(KeyCode.F6, GEJEDEOEBKL, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		new JLAOALIBKFD(GEJEDEOEBKL.transform.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("F6");
		CPABNECANMF(KeyCode.F5, ALHMGDKMDFE, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		new JLAOALIBKFD(ALHMGDKMDFE.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("F5");
		CPABNECANMF(KeyCode.F4, MJJFIFEMOPC, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		new JLAOALIBKFD(MJJFIFEMOPC.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("F4");
		CPABNECANMF(KeyCode.F3, BJFEBPPOMBM, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		new JLAOALIBKFD(BJFEBPPOMBM.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("F3");
		CPABNECANMF(KeyCode.F2, KAJGMOMGHJI, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		new JLAOALIBKFD(KAJGMOMGHJI.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("F2");
		CPABNECANMF(KeyCode.F1, LJGCEBPHLFE, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		new JLAOALIBKFD(LJGCEBPHLFE.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("F1");
		CPABNECANMF(KeyCode.M, NFILIHADBKC, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		new JLAOALIBKFD(NFILIHADBKC.transform.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("M");
		CPABNECANMF(KeyCode.V, KCJKGAOLOFC, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		CPABNECANMF(KeyCode.Tab, ABOCKCDHDOM, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		new JLAOALIBKFD(ABOCKCDHDOM.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("Tab");
		CPABNECANMF(KeyCode.Mouse1, KFLKAICKMGB, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		CPABNECANMF(KeyCode.E, EHHCDDFNJNL, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		CPABNECANMF(KeyCode.Escape, NLHEFBAELJH, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		new JLAOALIBKFD(NLHEFBAELJH.transform.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("Esc");
		CPABNECANMF(KeyCode.B, FBHCEEKDOJG, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		new JLAOALIBKFD(FBHCEEKDOJG.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("B");
		CPABNECANMF(KeyCode.X, CJEIGJMALJM, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		CPABNECANMF(KeyCode.P, AADKJHAMIIB, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		CPABNECANMF(KeyCode.C, GAOCDPJLMLH, JAHJKNABLFO: true, ADJFHOJCFBL: true);
		new JLAOALIBKFD(AADKJHAMIIB.transform.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("P");
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			CPABNECANMF(KeyCode.F7, DFJBECNPPLD, JAHJKNABLFO: true, ADJFHOJCFBL: true);
			new JLAOALIBKFD(DFJBECNPPLD.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("F7");
		}
		else
		{
			CPABNECANMF(KeyCode.F7, PNHKJBMNNOI, JAHJKNABLFO: true, ADJFHOJCFBL: true);
			new JLAOALIBKFD(PNHKJBMNNOI.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("F7");
		}
	}

	private void BOCLBCCDOOE(GameObject PJIBLJBPEAO)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
		{
			LoggerHelper.Info("[LobbyTutorial] 引导中不可触发 打开专注模式 切换视角打开其他UI");
		}
		else if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyCamera))
		{
			AKKLLGGNBAD = true;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<BBJEENELNNB>();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLookPanel);
		}
	}

	private void KJJANOMECAF()
	{
		foreach (KeyValuePair<IHHBMCADHEK, List<AFGEEMHBOHI>> item in ADHGJCEGKKC)
		{
			foreach (AFGEEMHBOHI item2 in item.Value)
			{
				item2.IBLJMNJEKBL();
			}
		}
	}

	private void FGALNLELGBP(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyGunControl))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyChrReplaceDialog);
		}
	}

	private void IMAJGIOCHCO()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.BLEHEJLPIHE();
	}

	private void JCBAKHMCBJD(IHHBMCADHEK DBNHFHANGLP)
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		IHHBMCADHEK iHHBMCADHEK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.AEAEJFGCDFP;
		if (iHHBMCADHEK != null && null != gameObject)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.BLPDIPMOJAA(iHHBMCADHEK);
		}
	}

	private void HMBFHAIOEGN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JBFLOMLIABM();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JMIMJLGFKGJ();
	}

	public static bool PJADAMNDNEP()
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
		if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 73958)
		{
			return true;
		}
		return false;
	}

	private void NENGHJGMEBE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FEKAKBMOINC();
	}

	private void LFLOKFMOHOK(GameObject PJIBLJBPEAO)
	{
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyDrink);
		bool flag2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailiyMeal);
		if (flag | flag2)
		{
			IFOOJHGDAKD();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyBuffDialog);
		}
	}

	private void IMHBOOEIAIA(bool HAGLNLAFGNA)
	{
		IHHBMCADHEK iHHBMCADHEK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.AEAEJFGCDFP;
		if (iHHBMCADHEK != null)
		{
			HAGLNLAFGNA &= iHHBMCADHEK.DLIJLAAOKHN();
		}
	}

	private void IJDBJPJHKLJ()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.SwitchInteractBtn, JOLMNGADNMA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.WalkStateChangedEvent, OMILJJENABO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnNpcDialogInteract, PCGDLBAEEFE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnClickLobbyInterTutorialGun, AAAMKBBMFPG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnNpcDialogInteractExit, MCFOLLAFBOM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnNpcDialogInteractGacha, INAPMCLFGPD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnTutorialInter, PIODAMAGHMJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.ExitInteractState, PCOBGJAPCKM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyEventCompleted, AHLKMEHOHBH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301081u, KKBJJJIGFGO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, JIENBHIFLOE);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN -= GBMLOPPDCKN;
	}

	private void JBELLOILEPB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DHNHIIDKHEN((uint)DKMPBDOFJNA.PGLIFEADPLM);
		EGGKAEJCPHO();
	}

	private void PCPANOLKFGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(GEJEDEOEBKL).onClick = IHNOMCDGFCN;
		MHCKECCEIAH.DCCGIKDBLPO(LJGCEBPHLFE).onClick = NHLPLFMINNF;
		MHCKECCEIAH.DCCGIKDBLPO(MJJFIFEMOPC).onClick = OBAHLFNGEPA;
		MHCKECCEIAH.DCCGIKDBLPO(KCJKGAOLOFC).onClick = DGANLOFOOGN;
		MHCKECCEIAH.DCCGIKDBLPO(ALHMGDKMDFE).onClick = PIIBGFACKPO;
		MHCKECCEIAH.DCCGIKDBLPO(KAJGMOMGHJI).onClick = ODHNKBBKLDO;
		MHCKECCEIAH.DCCGIKDBLPO(BJFEBPPOMBM).onClick = NPINKNGNHGO;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = NHLPLFMINNF;
		MHCKECCEIAH.DCCGIKDBLPO(NFILIHADBKC).onClick = HLEBHMOHAPF;
		MHCKECCEIAH.DCCGIKDBLPO(EHHCDDFNJNL).onClick = MDFGMGEEJBN;
		MHCKECCEIAH.DCCGIKDBLPO(CJEIGJMALJM).onClick = EIBNDHKJDOM;
		MHCKECCEIAH.DCCGIKDBLPO(ABOCKCDHDOM).onClick = MHLBNNHMPOG;
		MHCKECCEIAH.DCCGIKDBLPO(FBHCEEKDOJG).onClick = LFLOKFMOHOK;
		MHCKECCEIAH.DCCGIKDBLPO(KFLKAICKMGB).onClick = BOCLBCCDOOE;
		MHCKECCEIAH.DCCGIKDBLPO(AADKJHAMIIB).onClick = FGALNLELGBP;
		MHCKECCEIAH.DCCGIKDBLPO(PNHKJBMNNOI).onClick = PDKHEPDCPKG;
		MHCKECCEIAH.DCCGIKDBLPO(DFJBECNPPLD).onClick = PPPODDKFIIB;
		MHCKECCEIAH.DCCGIKDBLPO(GAOCDPJLMLH).onClick = IJONPJNFLHF;
	}

	private void IDKOFCCHNCP(IHHBMCADHEK KLEKEKBHFIK)
	{
		List<JJMMCMGCCEC> list = KLEKEKBHFIK.NLDHIFCKILC();
		if (list != null)
		{
			IKELBAHAKOG.AddRange(list);
		}
	}

	private void NHLPLFMINNF(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyBuild))
		{
			if (LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH).FDKMFJFIDEI == 109 && !Singleton<KCCEOAPFOEH>.Instance.FAJHABCJMKC())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(806018));
				return;
			}
			CJEECKCOALA.GIFIECIOHNA gIFIECIOHNA = new CJEECKCOALA.GIFIECIOHNA
			{
				JFFHGMLMFFD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA);
		}
	}

	private void LGCGOHIIKDJ(string IHIJNGMLPPK)
	{
		LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: true);
		uint num = 1u;
		for (int i = 0; i < num; i++)
		{
			POHCPEBFHDJ pOHCPEBFHDJ = null;
			if (LDFDNMBIIMG.Count > i)
			{
				pOHCPEBFHDJ = LDFDNMBIIMG.get_Item(i);
			}
			else
			{
				pOHCPEBFHDJ = new POHCPEBFHDJ(EHLOINFHPOP.GHHMGPGKEBD());
				LDFDNMBIIMG.Add(pOHCPEBFHDJ);
			}
			pOHCPEBFHDJ.AGHHMENBCAK(IDJOLHPECMD: true);
			pOHCPEBFHDJ.LLGBNPIKDCH(IHIJNGMLPPK, 2f);
		}
	}

	private void EGGKAEJCPHO()
	{
		if (Singleton<BKEHAFOPMIA>.Instance.MOJJDDMMIGE == null || Singleton<BKEHAFOPMIA>.Instance.MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.None)
		{
			return;
		}
		for (int i = 0; i < 1; i++)
		{
			if (i >= NIIABOMJJCG.Count)
			{
				NIIABOMJJCG.Add(new KPLHLCGJFLJ(JJACDANCFAM.GHHMGPGKEBD()));
			}
			NIIABOMJJCG.get_Item(i).ICMLCNPFLAB(DDKJEHBNIIB);
		}
	}

	private void BGALKPCONFO()
	{
		if (!(PNHKJBMNNOI == null) && PNHKJBMNNOI.transform.parent.gameObject.activeSelf && EBPOFLJGDIC.gameObject.activeSelf && FMHLPDMDAON.GetBool("Bool") != DCMKFGDDBGG)
		{
			FMHLPDMDAON.SetBool("Bool", DCMKFGDDBGG);
		}
	}

	private void MHLBNNHMPOG(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyCamera))
		{
			EFOMBNMDDLG = !EFOMBNMDDLG;
			GOGANFGBJAL(EFOMBNMDDLG);
		}
	}

	private void PNNIJFFHNNF()
	{
		AAHDNDKENNK.SetBool(NMINPBGOKGF, Singleton<ELCLECKEIGP>.Instance.NBOAJFHLBBF != 0);
		ODPCHCCGDIC.SetBool(NMINPBGOKGF, Singleton<ELCLECKEIGP>.Instance.HHMJCBCMMBI != 0 || Singleton<ELCLECKEIGP>.Instance.JDBFFIOCHAC);
	}

	private void ODHNKBBKLDO(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyMisshion))
		{
			IFOOJHGDAKD();
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802059));
			}
			else
			{
				Singleton<BNBBMLJDNKF>.Instance.HDNKEOHMGAC();
			}
		}
	}

	private void BMNGKBPFDNP()
	{
		KJJANOMECAF();
		Singleton<BNBBMLJDNKF>.Instance.ELOOLOGOIKK();
	}

	private void DMCBAEJEDLP(AFGEEMHBOHI ILBHDFODPJI)
	{
		ILBHDFODPJI.AGHHMENBCAK(IDJOLHPECMD: false);
		if (ILBHDFODPJI == MOPBLKPCMDO)
		{
			LKCIHIEPDBD(null);
		}
	}

	private void GBMLOPPDCKN(uint FGGOFDJBDKM, bool NMKBPEICFOB)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal)
		{
			if (LPACAJIBMIC)
			{
				Singleton<BKEHAFOPMIA>.Instance.KHELBGLBGMD();
				LPACAJIBMIC = false;
			}
			JBFLOMLIABM();
		}
	}

	private void IPFPMHONJKF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is RepeatedField<uint> { Count: >0 } repeatedField)
		{
			HJPDBGHNJNE(repeatedField[0]);
		}
	}

	public void NOKDFJKNCLN()
	{
		if ((bool)LJGCEBPHLFE && (bool)LJGCEBPHLFE.transform && LJGCEBPHLFE.transform.parent != null)
		{
			bool jLDANEKNAAH = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyBuild);
			LJGCEBPHLFE.transform.parent.KJKHOEOBEPE(jLDANEKNAAH);
		}
		if ((bool)BJFEBPPOMBM && (bool)BJFEBPPOMBM.transform && BJFEBPPOMBM.transform.parent != null)
		{
			bool jLDANEKNAAH2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyGunEdit);
			BJFEBPPOMBM.transform.parent.KJKHOEOBEPE(jLDANEKNAAH2);
		}
		if ((bool)KAJGMOMGHJI && (bool)KAJGMOMGHJI.transform && KAJGMOMGHJI.transform.parent != null)
		{
			bool jLDANEKNAAH3 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyMisshion);
			KAJGMOMGHJI.transform.parent.KJKHOEOBEPE(jLDANEKNAAH3);
		}
		if ((bool)MJJFIFEMOPC && (bool)MJJFIFEMOPC.transform && MJJFIFEMOPC.transform.parent != null)
		{
			bool jLDANEKNAAH4 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyFurnitureAllEdit);
			MJJFIFEMOPC.transform.parent.KJKHOEOBEPE(jLDANEKNAAH4);
		}
		if ((bool)GEJEDEOEBKL && GEJEDEOEBKL.transform != null)
		{
			bool jLDANEKNAAH5 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyFurnitureShop);
			GEJEDEOEBKL.transform.KJKHOEOBEPE(jLDANEKNAAH5);
		}
		if ((bool)ALHMGDKMDFE && (bool)ALHMGDKMDFE.transform && ALHMGDKMDFE.transform.parent != null)
		{
			bool jLDANEKNAAH6 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyGacha);
			ALHMGDKMDFE.transform.parent.KJKHOEOBEPE(jLDANEKNAAH6);
		}
		if ((bool)NFILIHADBKC && (bool)NFILIHADBKC.transform && NFILIHADBKC.transform.parent != null)
		{
			bool jLDANEKNAAH7 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMap);
			NFILIHADBKC.transform.parent.KJKHOEOBEPE(jLDANEKNAAH7);
		}
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyDrink);
		bool flag2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailiyMeal);
		bool flag3 = flag | flag2;
		if ((bool)FBHCEEKDOJG && (bool)FBHCEEKDOJG.transform && FBHCEEKDOJG.transform.parent != null)
		{
			FBHCEEKDOJG.transform.parent.KJKHOEOBEPE(flag3);
			if (flag3)
			{
				AAHDNDKENNK.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyDrink));
				ODPCHCCGDIC.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailiyMeal));
			}
		}
		Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyEvent);
		Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyWelcome);
		if ((bool)ABOCKCDHDOM && (bool)ABOCKCDHDOM.transform && ABOCKCDHDOM.transform.parent != null)
		{
			bool jLDANEKNAAH8 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyCamera);
			ABOCKCDHDOM.transform.parent.KJKHOEOBEPE(jLDANEKNAAH8);
			KFLKAICKMGB.transform.parent.KJKHOEOBEPE(jLDANEKNAAH8);
			KCJKGAOLOFC.transform.parent.KJKHOEOBEPE(jLDANEKNAAH8);
			EHHCDDFNJNL.transform.parent.KJKHOEOBEPE(jLDANEKNAAH8);
			GAOCDPJLMLH.transform.parent.KJKHOEOBEPE(jLDANEKNAAH8);
		}
		if ((bool)AADKJHAMIIB && (bool)AADKJHAMIIB.transform && AADKJHAMIIB.transform.parent != null)
		{
			bool jLDANEKNAAH9 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyGunControl);
			AADKJHAMIIB.transform.parent.KJKHOEOBEPE(jLDANEKNAAH9);
		}
	}

	private bool EOCELAPJNCM()
	{
		BDBJGFECMEF();
		RepeatedField<PGCEMCDNEJI> repeatedField = Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ();
		if (repeatedField.Count > 0)
		{
			List<CPCHHGOFGPK.DFADGOHHMJC> list = Singleton<BNBBMLJDNKF>.Instance.CEKCHDFLCKG(repeatedField);
			for (int i = 0; i < list.Count; i++)
			{
				DLNKAJIPDLH dLNKAJIPDLH = null;
				if (JJNIDFCECDM.Count > i)
				{
					dLNKAJIPDLH = JJNIDFCECDM.get_Item(i);
				}
				else
				{
					dLNKAJIPDLH = new DLNKAJIPDLH(PILAFPOLNKG.GHHMGPGKEBD());
					JJNIDFCECDM.Add(dLNKAJIPDLH);
				}
				CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC = list.get_Item(i);
				dLNKAJIPDLH.OEFDOBHINHI(dFADGOHHMJC.FFHELMIJJNE.HFECNFHCGGM, (int)dFADGOHHMJC.FFHELMIJJNE.MBDABOECGJH);
				Singleton<BNBBMLJDNKF>.Instance.HDJNFOGOACB(dFADGOHHMJC.FFHELMIJJNE.HFECNFHCGGM);
			}
			Singleton<EEDEOLNDCFF>.Instance.MMCEIBJPFNN();
		}
		return HLEIKBBAKFP();
	}

	private void KMKFIOILMNF(bool HAGLNLAFGNA)
	{
		CFPHHBNEOBM.gameObject.JMHGAPHAOEO(HAGLNLAFGNA && IKELBAHAKOG.Count > 0 && HJPIIJONOKL);
	}

	private void MOPKKGODBMM()
	{
		if (HLEEKAENBOM != null && HLEEKAENBOM.gameObject != null)
		{
			_ = HLEEKAENBOM.gameObject.activeSelf;
		}
	}

	private void DKNHMNDEFHH(bool GNNMPHMIFFF)
	{
		if (MOPBLKPCMDO == null || JIKBFNALBJI == null)
		{
			return;
		}
		int num = JIKBFNALBJI.IndexOf(MOPBLKPCMDO);
		if (num != -1)
		{
			AFGEEMHBOHI aFGEEMHBOHI = null;
			if (GNNMPHMIFFF)
			{
				aFGEEMHBOHI = ((num + 1 < JIKBFNALBJI.Count) ? JIKBFNALBJI.get_Item(num + 1) : JIKBFNALBJI.get_Item(0));
			}
			else
			{
				aFGEEMHBOHI = ((num - 1 >= 0) ? JIKBFNALBJI.get_Item(num - 1) : JIKBFNALBJI.get_Item(JIKBFNALBJI.Count - 1));
			}
			LKCIHIEPDBD(aFGEEMHBOHI);
			if (aFGEEMHBOHI != null)
			{
				Singleton<NNHAJKKJGGJ>.Instance.MAOKHGLOKKB(aFGEEMHBOHI.LLJMDMEOLKJ, CFPHHBNEOBM.gameObject);
			}
		}
	}

	private void JMLBCEOHGOI()
	{
		DLODMMBEMDK(HCJBONGGNMG && !HAMLMODPKNK);
	}

	private bool HJPDBGHNJNE(uint FLMFCEBLHHC = 1u)
	{
		JIPHCHICMJE.KJKHOEOBEPE(JLDANEKNAAH: false);
		GLGHPFEPGCH dataById = LKPKEOCIFAI.LADPHHNMFOI.GetDataById(FLMFCEBLHHC);
		if (dataById != null)
		{
			JIPHCHICMJE.KJKHOEOBEPE(dataById.KKPPGNAGBME);
			if (!dataById.KKPPGNAGBME)
			{
				return true;
			}
		}
		uint num = 1u;
		for (int i = 0; i < num; i++)
		{
			KFLMLLBGLCF kFLMLLBGLCF = null;
			if (AMNJFLPJCII.Count > i)
			{
				kFLMLLBGLCF = AMNJFLPJCII.get_Item(i);
			}
			else
			{
				kFLMLLBGLCF = new KFLMLLBGLCF(NDCKKCPHKFD.GHHMGPGKEBD());
				AMNJFLPJCII.Add(kFLMLLBGLCF);
			}
			if (dataById != null)
			{
				kFLMLLBGLCF.AGHHMENBCAK(IDJOLHPECMD: true);
				kFLMLLBGLCF.PKBKGFGNFBL(dataById.ODDCJAOGGFH);
			}
		}
		return true;
	}

	private void JDOCBLCNHHN(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void DAENNFBEPIB()
	{
		if (LIGMHEAHLOB != null)
		{
			LIGMHEAHLOB.alpha = 1f;
		}
		if (DDKJEHBNIIB != null)
		{
			DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void GAAEMAAOEEE(float LNMBPJHDCHD)
	{
		if (!BJNKGADJLIC)
		{
			if (LNMBPJHDCHD > 0f)
			{
				DKNHMNDEFHH(GNNMPHMIFFF: false);
			}
			else if (LNMBPJHDCHD < 0f)
			{
				DKNHMNDEFHH(GNNMPHMIFFF: true);
			}
		}
	}

	private void OBAHLFNGEPA(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyFurnitureAllEdit))
		{
			return;
		}
		if (GAJNCKLOGEA)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(810104));
			return;
		}
		if (Singleton<KCCEOAPFOEH>.Instance.PHDALJGNFPE(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH))
		{
			CEEHLFGIPHO.FOCOBLLLNMG fOCOBLLLNMG = new CEEHLFGIPHO.FOCOBLLLNMG();
			fOCOBLLLNMG.FGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditPanelV2, fOCOBLLLNMG);
			return;
		}
		if (!Singleton<KCCEOAPFOEH>.Instance.FAJHABCJMKC())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(806018));
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(810073), HOMJKCMHFCE.OEFJKLGKDEC(810124), null, (object obj) =>
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: Unknown opcode: 0x24*/;
		});
	}

	private void AHLKMEHOHBH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		uint num2 = Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA();
		if (num2 != 0)
		{
			PGHHLLCJJJH dataById = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(num2);
			if (dataById != null && dataById.MILDAHJLCEO != 0 && dataById.MILDAHJLCEO == num)
			{
				PNHKJBMNNOI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				NGBKIBOCFLL?.AGHHMENBCAK(IDJOLHPECMD: true);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		GEJEDEOEBKL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_StoreBtn");
		KPJCAJLBEAK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_InteractBtnContent");
		LJGCEBPHLFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RoomLvButton");
		EBEGPCOONLJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LobbyLv");
		NONOJEAOEBG = EBPOFLJGDIC.GMBACJEEACH<Image>("mBar_LobbyExp");
		MJJFIFEMOPC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Edit");
		KCJKGAOLOFC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Visual");
		CFPHHBNEOBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_InteractiveList");
		OEMIHHEKCOB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCanTip");
		NCMCELDPABN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Deco");
		ALHMGDKMDFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SkinGashapon");
		KAJGMOMGHJI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DailyQuest");
		BAFGELPGCFA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_QuestTip");
		BJFEBPPOMBM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Love");
		IGPLIHFEOMN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Chating");
		LIGMHEAHLOB = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGrp_InteravitveList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		PILAFPOLNKG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GetItem");
		NFILIHADBKC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnMap");
		ABOCKCDHDOM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Arrow");
		JIPHCHICMJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TargetList");
		NDCKKCPHKFD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Targets");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		EHLOINFHPOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tips");
		EHHCDDFNJNL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Set");
		IFFKPHHMPPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Left");
		ONLIOHFNHKP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Arrow");
		FBHCEEKDOJG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buff");
		AAHDNDKENNK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_CafeBuff");
		ODPCHCCGDIC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_CookBuff");
		KFLKAICKMGB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Look");
		HLEEKAENBOM = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mBlackBg");
		CJEIGJMALJM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Meiling");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		AADKJHAMIIB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnChrReplace");
		PNHKJBMNNOI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Party");
		OKJJCNFHMNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCanTip_1");
		EAOALKIOCNE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpCanTip");
		ACGNCFKMIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_1");
		FMHLPDMDAON = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Party");
		LEAEOJDPDPL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpQuestList");
		JJACDANCFAM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpMark");
		DFJBECNPPLD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRecord");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		GAOCDPJLMLH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Photo");
		PMDGBHKKOAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewTip");
		HHGGDAPGOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnArrow");
		APBJCJJIKGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnBuff");
	}

	private void PPPODDKFIIB(GameObject PJIBLJBPEAO)
	{
		NHEGOBLMOIN CS_0024_003C_003E8__locals3 = new NHEGOBLMOIN();
		CS_0024_003C_003E8__locals3.partyId = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ.MJBLFKOOPJB;
		Singleton<NFEBLKDCHJI>.Instance.JEBEDOJOAEM(CS_0024_003C_003E8__locals3.partyId, (int code) =>
		{
			if (code == -1000001)
			{
				FPDHLLPDCIB.HNDAONHBICF lCHDHKPOFMB = new FPDHLLPDCIB.HNDAONHBICF(CS_0024_003C_003E8__locals3.partyId);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyRecordPanel, lCHDHKPOFMB);
			}
		});
	}

	private void BKLNOBHICGJ()
	{
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
			FBIBJMDICPO();
		}
	}

	[CompilerGenerated]
	private void AAEBLPBJGGD(object ACCGGGPIHAM)
	{
		EAOALKIOCNE.SetTrigger("FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object FMDHHEJLPML) =>
		{
			OKJJCNFHMNC.KJKHOEOBEPE(JLDANEKNAAH: false);
		});
	}

	private void LBHEOLGFPHM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			if (NJLJGIPKOMP.OIKOJFEEEOM("SetUILobbyParty1StartItemShow"))
			{
				NJLJGIPKOMP.LAMLNPJIAJF("SetUILobbyParty1StartItemShow");
				uint mJBLFKOOPJB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ.MJBLFKOOPJB;
				LODPNJFOIBN gLNJNOOOMHP = LobbyHelper.PHCLLBHGMIB(LKPKEOCIFAI.EBBBJOHEIII.GetDataById(mJBLFKOOPJB));
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(gLNJNOOOMHP);
			}
		}
		else
		{
			uint num = Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA();
			if (num != 0)
			{
				INFPEFNEJMB iNFPEFNEJMB = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(num);
				if ((iNFPEFNEJMB == null || !iNFPEFNEJMB.DNGDKJONIMN()) && NJLJGIPKOMP.OIKOJFEEEOM("SetLobbyPartyBtnTip"))
				{
					NJLJGIPKOMP.LAMLNPJIAJF("SetLobbyPartyBtnTip");
					OKJJCNFHMNC.KJKHOEOBEPE(JLDANEKNAAH: true);
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object ACCGGGPIHAM) =>
					{
						EAOALKIOCNE.SetTrigger("FadeOut");
						Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object FMDHHEJLPML) =>
						{
							OKJJCNFHMNC.KJKHOEOBEPE(JLDANEKNAAH: false);
						});
					});
				}
			}
		}
		MOPBLKPCMDO = null;
		GANICGOMOGN();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		uint mKLGCENPBKL = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.INMLAMKHJGI;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GeneralLoginLog, null, new AGIMAGDJPMG(2u, 2u, mKLGCENPBKL, OPOONNKCPOE));
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Amo3DSpecialPlot)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GeneralLoginLog, null, new AGIMAGDJPMG(4u, 2u, mKLGCENPBKL));
		}
		EMDFHJKIHHH = null;
		MODICEEOPPK();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.LPDKJNBGMBI(this);
		MIIHFEFFCGO?.OFCHJEBIIKP();
		BDBJGFECMEF();
		PCDBOMPJOBJ?.OFCHJEBIIKP();
		MMAFKFHKKBH = ICFJNIIILKJ.FreeMove;
		NGBKIBOCFLL?.MHEEICBDOEE();
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INLAKKOIMAP iNLAKKOIMAP = (INLAKKOIMAP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (iNLAKKOIMAP == null)
		{
			return;
		}
		string fOPAOAMGKIC = iNLAKKOIMAP.FOPAOAMGKIC;
		if (fOPAOAMGKIC.StartsWith("FrontAVG"))
		{
			if (iNLAKKOIMAP.NLEHJJPOGHH.get_Item(0))
			{
				MMHGLJCPMHD CS_0024_003C_003E8__locals4 = new MMHGLJCPMHD();
				string[] array = fOPAOAMGKIC.Split('_');
				CS_0024_003C_003E8__locals4.storyId = uint.Parse(array[1]);
				Action action = () =>
				{
					Singleton<ELCLECKEIGP>.Instance.DFMKHJFCFJL(CS_0024_003C_003E8__locals4.storyId, (int errCode) =>
					{
						if (errCode == -1000001)
						{
							Singleton<ELCLECKEIGP>.Instance.KPAFPGKGMCJ(CS_0024_003C_003E8__locals4.storyId, BABCMDDDGOA: false, FNAMHDNENNE: true);
							Singleton<ELCLECKEIGP>.Instance.PEIEGLCOAMM(CS_0024_003C_003E8__locals4.storyId);
						}
					});
				};
				if (iNLAKKOIMAP.PIMKFHGDCDL != null)
				{
					iNLAKKOIMAP.PIMKFHGDCDL(action);
				}
				else
				{
					action();
				}
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractExit, null, null);
			}
		}
		else if (fOPAOAMGKIC.StartsWith("GachaAVG"))
		{
			uint iPOPMAMCKGL = uint.Parse(fOPAOAMGKIC.Split('_')[1]);
			Singleton<ELCLECKEIGP>.Instance.FNHBDOBFPCD(iPOPMAMCKGL);
			Singleton<ELCLECKEIGP>.Instance.KGKMIJCLIGA(() =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractExit, null, null);
				Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG();
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractGachaExit, null, null);
			});
		}
		else if (fOPAOAMGKIC == "LobbyDual")
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractExit, null, null);
		}
	}

	private void JMIMJLGFKGJ()
	{
		bool jLDANEKNAAH = Singleton<ELCLECKEIGP>.Instance.MPMNNGPCDAE();
		KCJKGAOLOFC.transform.Find("Root/Trans_RedPoint").KJKHOEOBEPE(jLDANEKNAAH);
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
		bool jLDANEKNAAH2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.PCOOCOGAEDK(616u);
		PNHKJBMNNOI.transform.Find("Root/Trans_RedPoint").KJKHOEOBEPE(jLDANEKNAAH2);
		bool jLDANEKNAAH3 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.EMGIKBJLBPA();
		NFILIHADBKC.transform.Find("Root/Trans_RedPoint").KJKHOEOBEPE(jLDANEKNAAH3);
		bool jLDANEKNAAH4 = Singleton<ELCLECKEIGP>.Instance.MJFBAPPCGKG();
		AADKJHAMIIB.transform.Find("Root/Trans_RedPoint").KJKHOEOBEPE(jLDANEKNAAH4);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/MayLingTopIcon");
	}

	public bool LLILBLLCHFJ()
	{
		if (!BNBIEELLEML.PICLCNLIOEC)
		{
			HashSet<IHHBMCADHEK> hashSet = new HashSet<IHHBMCADHEK>();
			foreach (IHHBMCADHEK item in GKAMJPPDEBI)
			{
				if (item is KODADNOCELN { JNDFOMBONDE: not null } kODADNOCELN && BNBIEELLEML.BAPPFLKMIFO(kODADNOCELN.JNDFOMBONDE).IndexOf(901u) > -1)
				{
					hashSet.Add(item);
				}
			}
			if (hashSet.Count <= 0)
			{
				return false;
			}
			GKAMJPPDEBI = hashSet;
		}
		return true;
	}

	private void LBFPJBBLLAL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		LoggerHelper.Info($"[LobbyTutorial] OnLobbyMainPanelBlackBg - {num} ");
		if (num != 0)
		{
			HLEEKAENBOM.alpha = 1f;
			HLEEKAENBOM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			HLEEKAENBOM.alpha = 0f;
			HLEEKAENBOM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void FEOGAAAMFLH()
	{
		for (int i = 0; i < 1; i++)
		{
			OJHNBCCACEI oJHNBCCACEI = null;
			if (CAPNNMANKKF.Count > i)
			{
				oJHNBCCACEI = CAPNNMANKKF.get_Item(i);
			}
			else
			{
				oJHNBCCACEI = new OJHNBCCACEI(BAFGELPGCFA.GHHMGPGKEBD());
				CAPNNMANKKF.Add(oJHNBCCACEI);
			}
			oJHNBCCACEI.PKBKGFGNFBL();
			EDNKPFMDIKB = oJHNBCCACEI;
			EDNKPFMDIKB.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public MLICAFOJDLO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BDFEIOIGCHJ = BJFEBPPOMBM.transform.Find("Root/Trans_RedPoint");
		FONBBIIGCCJ = BJFEBPPOMBM.GetComponent<Animator>();
		MGIECHFJMIH = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_LobbyPhoto";
		JFHNPLGFAAA();
		BKLNOBHICGJ();
		PCPANOLKFGF();
		IPNFKGMIGKJ();
		DAENNFBEPIB();
		JMIMJLGFKGJ();
		FEKAKBMOINC();
		JFIJHGMFIDH.IMEHFOJFKKB?.GCOIBHGFMOC();
		JFIJHGMFIDH.IMEHFOJFKKB = new JFIJHGMFIDH();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.OGIMELBPMAF();
	}

	private void PIIBGFACKPO(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyGacha))
		{
			Singleton<DFPIPJGBAHF>.Instance.MOEEIJKEIHH();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		MOPKKGODBMM();
		PMBBGDGCIMJ();
		NGBKIBOCFLL?.LKOLLIOIEBI();
		BGALKPCONFO();
		if (!PDOHBMDKNGL || PJADAMNDNEP())
		{
			return;
		}
		if (Input.GetKeyUp(KeyCode.F))
		{
			if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.DPNAMPEBAKL.FENLMHJFDPP(EBALAKAHFCL.FKey))
			{
				return;
			}
			FGOJAIEBMKJ();
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.JFLMJAMGJEO())
		{
			GAAEMAAOEEE(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.DJHIBAJHJDH());
		}
		if (KLDIBCLDIBA && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.BIPBCMLLBHP() != Vector2.zero)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.JDDGMJBPFFE();
			GKAMJPPDEBI.Clear();
			KLDIBCLDIBA = false;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.ODNLJCLKNAI == HJFIHDFHLNM.MFGCJEJKJNM.Interacting && BJNKGADJLIC && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.BIPBCMLLBHP() != Vector2.zero)
		{
			FGOJAIEBMKJ();
		}
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PC || !Cursor.visible || IKELBAHAKOG.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < IKELBAHAKOG.Count; i++)
		{
			if (RectTransformUtility.RectangleContainsScreenPoint(JIKBFNALBJI.get_Item(i).KNOKHKJDIBA, GFInput.mousePosition, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA))
			{
				LKCIHIEPDBD(JIKBFNALBJI.get_Item(i));
				break;
			}
		}
	}

	private void LKCIHIEPDBD(AFGEEMHBOHI EKFEKPBBOFK)
	{
		if (MOPBLKPCMDO != EKFEKPBBOFK)
		{
			MOPBLKPCMDO?.OCJHPGDFPFE(JGOFOKFGDKI: false);
			MOPBLKPCMDO = EKFEKPBBOFK;
			MOPBLKPCMDO?.OCJHPGDFPFE(JGOFOKFGDKI: true);
		}
	}

	private void DGANLOFOOGN(GameObject PJIBLJBPEAO)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
		{
			LoggerHelper.Info("[LobbyTutorial] 引导中不可触发 打开观察模式 切换视角打开其他UI");
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.DPNNBDGECDL())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802639));
		}
		else if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyCamera))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyVisualHPanel);
		}
	}

	private void IFOOJHGDAKD()
	{
		INDNGCLJBCG.IFOOJHGDAKD();
	}

	private void CLFBJLNPGCB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.NGKDJOAJPGD is RepeatedField<uint> { Count: >0 } repeatedField))
		{
			return;
		}
		uint num = 0u;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (i == 0)
			{
				NBCOCONHAGA(repeatedField[i]);
				LLGKPLBBDFP dataById = LKPKEOCIFAI.KDBOCFNACNN.GetDataById(repeatedField[i]);
				if (dataById != null)
				{
					num = dataById.FHGFCABIMMN;
				}
				continue;
			}
			LLGKPLBBDFP dataById2 = LKPKEOCIFAI.KDBOCFNACNN.GetDataById(repeatedField[i]);
			if (dataById2 != null)
			{
				JINKKJEJFAD CS_0024_003C_003E8__locals4 = new JINKKJEJFAD();
				CS_0024_003C_003E8__locals4._003C_003E4__this = this;
				AJKNCHEJGEA aJKNCHEJGEA;
				if (OOKIMJALHCE.Count >= i)
				{
					aJKNCHEJGEA = OOKIMJALHCE.get_Item(i - 1);
				}
				else
				{
					aJKNCHEJGEA = new AJKNCHEJGEA();
					OOKIMJALHCE.Add(aJKNCHEJGEA);
				}
				CS_0024_003C_003E8__locals4.messageId = repeatedField[i];
				aJKNCHEJGEA?.OFCHJEBIIKP();
				aJKNCHEJGEA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object obj) =>
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.NBCOCONHAGA(CS_0024_003C_003E8__locals4.messageId);
				});
				num += dataById2.FHGFCABIMMN;
			}
		}
	}

	public void AJOEJNHJNFB()
	{
		int num = Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/Lobby/LoveUp");
		BDFEIOIGCHJ.KJKHOEOBEPE(num > 0);
		FONBBIIGCCJ.SetBool("Bool", num > 0);
	}

	private void INJJMLFMFJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EGGKAEJCPHO();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		IKELBAHAKOG.Clear();
		KMKFIOILMNF(HAGLNLAFGNA: false);
		KLDIBCLDIBA = true;
		JMIMJLGFKGJ();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.GJMBHPLBABC(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("Main/LobbyDailyQuest");
	}

	private void PMBBGDGCIMJ()
	{
		foreach (KPLHLCGJFLJ item in KLFNAEABEPB)
		{
			item.Update();
		}
		foreach (KPLHLCGJFLJ item2 in NIIABOMJJCG)
		{
			item2.Update();
		}
	}

	private void IJIEBKBINGB()
	{
		if (Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/Lobby/Clean/Room") + Singleton<KCCEOAPFOEH>.Instance.IFJNIDMHBKH() > 0)
		{
			OEMIHHEKCOB.KJKHOEOBEPE(JLDANEKNAAH: true);
			GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(800401);
		}
		else if (Singleton<KCCEOAPFOEH>.Instance.HEPNOPMEBEB() != null)
		{
			OEMIHHEKCOB.KJKHOEOBEPE(JLDANEKNAAH: true);
			GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(800432);
		}
	}

	private void FKGAILGBJJO()
	{
		if ((bool)MonoSingleton<LobbyHelper>.IMEHFOJFKKB && NLHEFBAELJH != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41503u, null);
		}
	}

	private void JCGKNAGFPAJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GameObject gameObject = (GameObject)DKMPBDOFJNA.PGLIFEADPLM;
		LoggerHelper.Info("OnPartyItemInteractEnter: " + gameObject.name);
		Transform transform = gameObject.transform.Find("CameraPoint");
		if (transform == null)
		{
			GameObject gameObject2 = new GameObject("CameraPoint");
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			gameObject2.transform.localPosition = new Vector3(0f, 2f, 3.6f);
			gameObject2.transform.localEulerAngles = new Vector3(20f, -180f, 0f);
			transform = gameObject2.transform;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(transform);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GEKHIFHGFFC(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
	}

	private void ANOIDOMDDDD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (uint.TryParse(DKMPBDOFJNA.NGKDJOAJPGD.ToString(), out var result) && result != 0)
		{
			PBGJJLLMIJO dataById = LKPKEOCIFAI.AFHEMICCHMO.GetDataById(result);
			if (dataById != null)
			{
				LGCGOHIIKDJ(dataById.INJELCBBGKF.EFBNCCHMFCE);
			}
		}
	}

	private void CLBNALCKJCK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (bool.TryParse(DKMPBDOFJNA.NGKDJOAJPGD.ToString(), out var result))
		{
			KNLOEPNJDIK.SetTrigger(result ? "FadeIn" : "FadeOut");
		}
	}

	private void IPNFKGMIGKJ()
	{
		MFNNAKKODCF();
		IFFKPHHMPPN.KJKHOEOBEPE(JLDANEKNAAH: true);
		IFFKPHHMPPN.GetComponent<Animator>().SetTrigger("FadeOut");
		PNNIJFFHNNF();
		KMKFIOILMNF(HAGLNLAFGNA: false);
	}

	private void EEPOBLHPDAI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NOKDFJKNCLN();
	}

	private void JBFLOMLIABM()
	{
		if (Singleton<BKEHAFOPMIA>.Instance.OIHAPFBBAOG())
		{
			if (KKNFGEOEINK == null)
			{
				KKNFGEOEINK = new LLBCLBBBJPB(LEAEOJDPDPL.GHHMGPGKEBD());
			}
			KKNFGEOEINK.DADOOOFGKHD();
			KKNFGEOEINK.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		else
		{
			KKNFGEOEINK?.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void NJDELDOMAME(bool JMIBAFKJDJF)
	{
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.ResetTrigger("FadeOut");
		KNLOEPNJDIK.SetTrigger(JMIBAFKJDJF ? "FadeIn" : "FadeOut");
	}

	private void PJGMCHGLMAD(IHHBMCADHEK DBNHFHANGLP)
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (DBNHFHANGLP != null && null != gameObject)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.DHDENMAEPDJ(DBNHFHANGLP);
		}
	}

	private void IJONPJNFLHF(GameObject PJIBLJBPEAO)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
		{
			LoggerHelper.Info("[LobbyTutorial] 引导中不可触发 photoUI");
			return;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.DPNNBDGECDL())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802639));
			return;
		}
		PlayerPrefs.SetInt(MGIECHFJMIH, 1);
		AGFNBGHOMGC.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPhotoPanel);
	}

	private void PFLONAMGJMN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.PGLIFEADPLM;
		if (LIGMHEAHLOB != null)
		{
			LIGMHEAHLOB.alpha = num;
		}
		if (DDKJEHBNIIB != null)
		{
			DDKJEHBNIIB.KJKHOEOBEPE(num == 1);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (AVG3DMainSystem.IMEHFOJFKKB != null && AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK != null && !AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.PKDGPAJBEAC && Singleton<ELCLECKEIGP>.Instance.MBCFCHPADNK)
		{
			LobbyHelper.NMCLGDJLOOG()?.NBHMHMBKFDF();
			CGBMGEDJEOK.GIHGGCIHBLK(30143);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.OGIMELBPMAF();
		}
		Singleton<ELCLECKEIGP>.Instance.MBCFCHPADNK = true;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.HMGAGKNIFFA(this);
		if (!AVG3DMainSystem.IMEHFOJFKKB.AAFAIEOHGEC() && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.OEBMDCNMAAH())
		{
			bool flag = AVG3DMainSystem.IMEHFOJFKKB != null && AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK != null && !AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IKOENNNHIEF();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HDOBCHJAKAO>(flag);
			if (MMAFKFHKKBH == ICFJNIIILKJ.DisableMove)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(MMAFKFHKKBH);
				MMAFKFHKKBH = ICFJNIIILKJ.FreeMove;
			}
		}
		AKKLLGGNBAD = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractGachaExit, null, null);
		MFNNAKKODCF();
		IJIEBKBINGB();
		FKGAILGBJJO();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.BDMHEJLIFBL();
		PNNIJFFHNNF();
		KPIMKHJEPBD();
		NOKDFJKNCLN();
		IMAJGIOCHCO();
		int num = Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/Lobby/LoveUp");
		BDFEIOIGCHJ.KJKHOEOBEPE(num > 0);
		FONBBIIGCCJ.SetBool("Bool", num > 0);
		DHNHIIDKHEN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		JAABMMLOEDL();
		AJIGPJOAAPI();
		UIRedPointWatcher.FNHOIPPPNIL(NDKDJMEBOGA, "FurnitureStoreRoot");
		UIRedPointWatcher.FNHOIPPPNIL(CJEIGJMALJM.transform.Find("Root/Trans_RedPoint"), "Main/Lobby/MayLingTopIcon");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/MayLingTopIcon");
		DCMKFGDDBGG = false;
		LEAEOJDPDPL.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Amo3DSpecialPlot)
		{
			if (!DKEFCKKFLBB)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.INMLAMKHJGI = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
				{
					if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH)
					{
						OPOONNKCPOE = Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ?.MJBLFKOOPJB ?? 0;
						Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GeneralLoginLog, null, new AGIMAGDJPMG(2u, 1u, 0u, Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ?.MJBLFKOOPJB ?? 0));
					}
					else
					{
						OPOONNKCPOE = Singleton<ELCLECKEIGP>.Instance.FFFKEHBDACI?.MJBLFKOOPJB ?? 0;
						Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GeneralLoginLog, null, new AGIMAGDJPMG(2u, 1u, 0u, Singleton<ELCLECKEIGP>.Instance.FFFKEHBDACI?.MJBLFKOOPJB ?? 0));
					}
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GeneralLoginLog, null, new AGIMAGDJPMG(4u, 1u, 0u));
				}
				DKEFCKKFLBB = true;
			}
			LJGCEBPHLFE.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			BJFEBPPOMBM.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			MJJFIFEMOPC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			PNHKJBMNNOI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			AADKJHAMIIB.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			CJEIGJMALJM.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			EHHCDDFNJNL.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			GEJEDEOEBKL.KJKHOEOBEPE(JLDANEKNAAH: false);
			GAOCDPJLMLH.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Amo3DSpecialPlot)
			{
				KAJGMOMGHJI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				ALHMGDKMDFE.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				APBJCJJIKGI.KJKHOEOBEPE(JLDANEKNAAH: false);
				HHGGDAPGOML.KJKHOEOBEPE(JLDANEKNAAH: false);
				KCJKGAOLOFC.KJKHOEOBEPE(JLDANEKNAAH: false);
				KFLKAICKMGB.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			INFPEFNEJMB iNFPEFNEJMB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ;
			if (iNFPEFNEJMB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
			{
				DFJBECNPPLD.transform.parent.KJKHOEOBEPE(iNFPEFNEJMB.FHCNEMIIKKN && Singleton<NFEBLKDCHJI>.Instance.OAEIBMFIPKK(iNFPEFNEJMB.MJBLFKOOPJB).Count > 0);
			}
			if (NGBKIBOCFLL == null)
			{
				NGBKIBOCFLL = new LLBCLBBBJPB(LEAEOJDPDPL.GHHMGPGKEBD());
				NGBKIBOCFLL.KJEPNMEBJOI();
			}
			PMDGBHKKOAJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			uint num2 = Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA();
			List<uint> list = Singleton<ELCLECKEIGP>.Instance.BHFDAJOBBOF();
			if (num2 != 0 || list.Count > 0)
			{
				ACGNCFKMIPG.text = HOMJKCMHFCE.OEFJKLGKDEC(802008);
				if (num2 != 0)
				{
					bool flag2 = Singleton<ELCLECKEIGP>.Instance.LADMEBKGCEO(num2);
					PNHKJBMNNOI.transform.parent.KJKHOEOBEPE(flag2);
					bool flag3 = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(num2)?.DNGDKJONIMN() ?? false;
					if (!flag3)
					{
						DCMKFGDDBGG = true;
						BGALKPCONFO();
						if (NGBKIBOCFLL == null)
						{
							NGBKIBOCFLL = new LLBCLBBBJPB(LEAEOJDPDPL.GHHMGPGKEBD());
							NGBKIBOCFLL.KJEPNMEBJOI();
						}
					}
					NGBKIBOCFLL?.AGHHMENBCAK(flag2 && !flag3);
				}
				else
				{
					PNHKJBMNNOI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
					NGBKIBOCFLL?.AGHHMENBCAK(IDJOLHPECMD: false);
				}
			}
			else
			{
				PNHKJBMNNOI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				NGBKIBOCFLL?.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			bool jLDANEKNAAH = Singleton<AccountNetCmdHandler>.Instance.LLJAKFJDHIL();
			PMDGBHKKOAJ.KJKHOEOBEPE(jLDANEKNAAH);
			JBFLOMLIABM();
			EGGKAEJCPHO();
		}
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("Main/LobbyDailyQuest");
	}

	private void FGOJAIEBMKJ()
	{
		if (BJNKGADJLIC)
		{
			IHHBMCADHEK iHHBMCADHEK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.AEAEJFGCDFP;
			if (iHHBMCADHEK != null && iHHBMCADHEK.DLIJLAAOKHN())
			{
				IMHBOOEIAIA(HAGLNLAFGNA: false);
				JCBAKHMCBJD(iHHBMCADHEK);
			}
		}
		else if (MOPBLKPCMDO != null && MOPBLKPCMDO.LLJMDMEOLKJ.activeInHierarchy)
		{
			MOPBLKPCMDO.KMMMBKCFGJH();
		}
	}

	private bool NBCOCONHAGA(uint FLMFCEBLHHC, params string[] CEKANOJKCOD)
	{
		LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: true);
		uint num = 1u;
		for (int i = 0; i < num; i++)
		{
			POHCPEBFHDJ pOHCPEBFHDJ = null;
			if (LDFDNMBIIMG.Count > i)
			{
				pOHCPEBFHDJ = LDFDNMBIIMG.get_Item(i);
			}
			else
			{
				pOHCPEBFHDJ = new POHCPEBFHDJ(EHLOINFHPOP.GHHMGPGKEBD());
				LDFDNMBIIMG.Add(pOHCPEBFHDJ);
			}
			LLGKPLBBDFP dataById = LKPKEOCIFAI.KDBOCFNACNN.GetDataById(FLMFCEBLHHC);
			if (dataById != null)
			{
				pOHCPEBFHDJ.AGHHMENBCAK(IDJOLHPECMD: true);
				pOHCPEBFHDJ.PKBKGFGNFBL(dataById.CCHAANKLBOK, dataById.FHGFCABIMMN, CEKANOJKCOD);
			}
		}
		return true;
	}

	private void NPINKNGNHGO(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyGunEdit))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyChrEditPanelV2);
		}
	}

	private unsafe void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (EMDFHJKIHHH != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractExit, null, null);
			return;
		}
		BBECAKHIEOI(() =>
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
		}, () =>
		{
			Singleton<ELCLECKEIGP>.Instance.CBOBGFJBHFE();
		});
	}

	private void FEKAKBMOINC()
	{
		foreach (KPLHLCGJFLJ item in KLFNAEABEPB)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		List<KGMCKCGNLHH> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.KBCNPIGHKIF;
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			KPLHLCGJFLJ kPLHLCGJFLJ = null;
			if (i < KLFNAEABEPB.Count)
			{
				kPLHLCGJFLJ = KLFNAEABEPB.get_Item(i);
			}
			else
			{
				kPLHLCGJFLJ = new KPLHLCGJFLJ(JJACDANCFAM.GHHMGPGKEBD());
				KLFNAEABEPB.Add(kPLHLCGJFLJ);
			}
			KGMCKCGNLHH lICFINCJPOL = list.get_Item(i);
			kPLHLCGJFLJ.GHDJNLEFLLB(lICFINCJPOL, DDKJEHBNIIB);
			kPLHLCGJFLJ.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	private void DMJIFJHGFNL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KKNFGEOEINK?.AGHHMENBCAK(IDJOLHPECMD: false);
		foreach (KPLHLCGJFLJ item in NIIABOMJJCG)
		{
			if (item != null && item.IIOABMACGMK != null)
			{
				UnityEngine.Object.Destroy(item.IIOABMACGMK.gameObject);
			}
		}
		NIIABOMJJCG.Clear();
	}
}
