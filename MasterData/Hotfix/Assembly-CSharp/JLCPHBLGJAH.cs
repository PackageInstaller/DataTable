using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using Lobby.MiniGame.Fitness;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JLCPHBLGJAH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class JCEOBCBBPOI
	{
		public JLCPHBLGJAH _003C_003E4__this;

		public Action callback;

		internal void NAOAEDKLLDC(object a)
		{
			_003C_003E4__this.APCFHMHAEKL.KJKHOEOBEPE(JLDANEKNAAH: false);
			_003C_003E4__this.HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (_003C_003E4__this.EEGFGMPPFMK.JLJPLNKNJLE == HNHIDOKIEJN.Countdown)
			{
				if (_003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO != ELCLECKEIGP.BBPACABGNMM.Punch)
				{
					_003C_003E4__this.KNLOEPNJDIK.Play("FadeIn", 0, 0f);
				}
				if (_003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Punch)
				{
					_003C_003E4__this.OGHMJKCHFAL();
				}
				else if (_003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
				{
					_003C_003E4__this.CAMBCOHGKIG();
				}
				else if (_003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
				{
					_003C_003E4__this.HLHLFJOMCLD();
				}
			}
			else if (_003C_003E4__this.EEGFGMPPFMK.JLJPLNKNJLE == HNHIDOKIEJN.Countdown2)
			{
				if (_003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
				{
					_003C_003E4__this.AMDDHEKFFAI();
				}
				else if (_003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
				{
					_003C_003E4__this.MEDCFKDMGMK();
				}
			}
			callback?.Invoke();
			_003C_003E4__this.OAEENCIHHJD = null;
		}

		public JCEOBCBBPOI()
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
	private sealed class GCDENPENIEH
	{
		public Button button;

		public PointerEventData pointerEventData;

		public GCDENPENIEH()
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

		internal void KKCLGIKFHNO(object o)
		{
			if (!(button == null))
			{
				button.OnPointerUp(pointerEventData);
			}
		}
	}

	[CompilerGenerated]
	private sealed class KALEJJNKCNK
	{
		public JLCPHBLGJAH _003C_003E4__this;

		public bool leftActive;

		public bool rightActive;

		internal void NBIHPPCGPPJ(object o)
		{
			if (!_003C_003E4__this.LMANIEKAEKC() || _003C_003E4__this.IIAGMJPABCN.IPGKPECGDBN.CFIILEICLIP != BenchCharacter.MABLODDFJLD.Left)
			{
				_003C_003E4__this.GOBOECGMEDP.gameObject.KJKHOEOBEPE(leftActive);
			}
		}

		public KALEJJNKCNK()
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

		internal void MBEGCEIJECC(object o)
		{
			if (!_003C_003E4__this.LMANIEKAEKC() || _003C_003E4__this.IIAGMJPABCN.IPGKPECGDBN.CFIILEICLIP != BenchCharacter.MABLODDFJLD.Right)
			{
				_003C_003E4__this.DIOLPHBOBNB.gameObject.KJKHOEOBEPE(rightActive);
			}
		}
	}

	[CompilerGenerated]
	private sealed class CCMAHMCLIFO
	{
		public bool isFirstRound;

		public JLCPHBLGJAH _003C_003E4__this;

		public Action<object> _003C_003E9__2;

		internal void HMPNDHCCEEO(object a)
		{
			_003C_003E4__this.IOBODKENMGD.KJKHOEOBEPE(JLDANEKNAAH: true);
			_003C_003E4__this.JMNKAHAFJKC(1.5f, (object o) =>
			{
				_003C_003E4__this.IOBODKENMGD.KJKHOEOBEPE(JLDANEKNAAH: false);
				_003C_003E4__this.OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
				_003C_003E4__this.AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
				_003C_003E4__this.KKOMJCNOBBJ.KJKHOEOBEPE(_003C_003E4__this.NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.PvE);
				_003C_003E4__this.GFMAALELJOD.KJKHOEOBEPE(_003C_003E4__this.NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.Spectate);
				if (isFirstRound)
				{
					_003C_003E4__this.KNLOEPNJDIK.Play("FadeIn", 0, 0f);
				}
			});
		}

		public CCMAHMCLIFO()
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

		internal void DHLEFJNDGFG(object o)
		{
			_003C_003E4__this.IOBODKENMGD.KJKHOEOBEPE(JLDANEKNAAH: false);
			_003C_003E4__this.OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
			_003C_003E4__this.AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
			_003C_003E4__this.KKOMJCNOBBJ.KJKHOEOBEPE(_003C_003E4__this.NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.PvE);
			_003C_003E4__this.GFMAALELJOD.KJKHOEOBEPE(_003C_003E4__this.NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.Spectate);
			if (isFirstRound)
			{
				_003C_003E4__this.KNLOEPNJDIK.Play("FadeIn", 0, 0f);
			}
		}
	}

	[CompilerGenerated]
	private sealed class ALAGACKPOGN
	{
		public bool shouldBlockUI;

		public JLCPHBLGJAH _003C_003E4__this;

		public DNJBEJGCEKM message;

		internal void EOIMFGEKFIE(object o)
		{
			if (shouldBlockUI)
			{
				_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			}
			_003C_003E4__this.HBGLMKGKALG(message);
		}

		public ALAGACKPOGN()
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

	private JEGPBOODPDA EEGFGMPPFMK;

	private AJKNCHEJGEA OAEENCIHHJD;

	private const string HJOOIEHIBDF = "#efefef";

	private const string NBNDKJHEMPE = "#FF3F9F";

	private const string CGMNIBJFPEP = "#5538FF";

	private const float JGLAJJBBKFJ = 3f;

	private bool FDGDGHKEDAL;

	private const float PAHCFLNIJJL = 0.1f;

	private bool ELFCFDPJLAK;

	private JHOFCDOJOLL IIAGMJPABCN;

	private const float GDMBNJDJADP = 2f;

	private const string MCKKDPGMLCG = "Bool_Guidance";

	private bool OJAKNJHEFBE;

	private float AFHLKINCECO;

	private bool JCLNFFMNGMC;

	private const string DCIOGDOHPNC = "Trans_Exhaustion/Root";

	private const string DFCAIPIIAEN = "Fadeout";

	private const string GIBHEENBEKG = "FadeIn";

	private const string NPNLGMOHFFN = "FadeIn.Ani_Btn_GymMain_BenchPress_Exhaustion_FadeIn";

	private Transform[] CCKNFPACKKC;

	private Transform[] OHCBEOPEKDG;

	private int PIDMELBPKNJ;

	private int LPLNNEKOKPF;

	private int BANENMPAGBF;

	private int GGHLBLKLKPD;

	private int JHAFAAIJKML;

	private int DCDNADAPPOO;

	private const float BKNONJDBGPN = 1.2f;

	private AJKNCHEJGEA OHHGOHOMNJN;

	private bool JPIALCPBEGK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Text AEAEMNGPIFA;

	private Text BALPIFAECBK;

	private Text NHPFLPCEEAA;

	private Text HOCBFALEKIO;

	private GFButton HOCFEBPOJPG;

	private GFButton DLGIJCBELIG;

	private GFButton PPFJJPODLFJ;

	private GFButton NILJJOGEGOD;

	private GFButton ANIDFPKPKAE;

	private GFButton GOBOECGMEDP;

	private GFButton DIOLPHBOBNB;

	private GFButton CDJGCNJHJHM;

	private GFButton HENGNFNHOGL;

	private GFButton PKMEJGIKEAH;

	private GFButton JJDOMGHNDHK;

	private GFButton EHFJEJHOAMK;

	private GFButton DOFNGLIAFPM;

	private GFButton EAPMEDKONBB;

	private GFButton LICLOOONLNA;

	private Button ENAKONMMKFN;

	private Button PFKGIMADLFD;

	private Button NOPFFKHNHIF;

	private Button CCIKEOLNDCB;

	private Button IBKGAJJOALH;

	private Button CGELILNHBDB;

	private Button FKHOIHHHLLH;

	private Button EAFPNILBLNK;

	private Button NFGNDDDNABN;

	private Button MKPBKMHJJCE;

	private RectTransform JCKPKFENBHE;

	private RectTransform EBCBPMCKGHB;

	private RectTransform JNKEEFIOBFH;

	private RectTransform BKIHGLFHLPC;

	private RectTransform APILDAPGHBP;

	private RectTransform ELKBDHEBJLD;

	private RectTransform APCFHMHAEKL;

	private Image HFNICJKPMAH;

	private RectTransform GKEGCNDJJFM;

	private RectTransform PDOLIMOKOKO;

	private Image LBHEJMDLBEI;

	private RectTransform JJGICLFADDA;

	private RectTransform HLPHBIFMDFN;

	private RectTransform ICPBPDLJBDP;

	private RectTransform MJOAAINGPBH;

	private RectTransform NONKBJGKLMB;

	private RectTransform FOOIMFHHEFL;

	private RectTransform HCLKAEMHKOC;

	private RectTransform KKOMJCNOBBJ;

	private RectTransform IOBODKENMGD;

	private Image KNGEOLAIADA;

	private RectTransform GFMAALELJOD;

	private RectTransform MLENOFHAEAG;

	private Slider JIOGBBNINNP;

	private Image GHAHPDCFJOK;

	private Image EEHEJMCONEK;

	private RectTransform OGMAMEIPADH;

	private RectTransform AHOANAEOMJL;

	private Animation FFAPAOIEMIC;

	private Animator KNLOEPNJDIK;

	private Image PHJKNCJFIFM;

	private RectTransform AKFIEKDNEKJ;

	private Image DCJDOFKDHOK;

	private Image KCAPBEJHGBH;

	private RectTransform AAMOMPACENC;

	private RectTransform HHHOGKPKHEC;

	private Animator NPNOCAGLKLK;

	private Animator OOGPGCBBKOL;

	private Animator HMEJOHKOPKB;

	private Animator LGDMOJMMIDF;

	private RectTransform FDMFLEHNHNK;

	private RectTransform NKPKHKCONPB;

	private RectTransform BPEBLCAEELJ;

	private RectTransform FHAMJCIFOGC;

	private PCKeyComponent GAHCIDJAOLO;

	private SmoothMask AMKFPJFJEFP;

	private SmoothMask EIJEINGACII;

	private Animator GPIELJPNNJH;

	private GFButton NDKLOCHGGNA;

	private Animator FGOFEBLMKMC;

	private Text PHFCKFEONJG;

	private Text JNPILGNPHGO;

	private Animator JEDDFDLGBLJ;

	private Animator GDBJADMBPLI;

	private RectTransform JLNLCOGKFIB;

	private RectTransform BPBBHMGPGFB;

	private Animator BNOLIDPODPN;

	private Animator NFFFCMAIPIG;

	private Image CPIOMENNHAD;

	private RectTransform BPHFDKHMCAP;

	private RectTransform FJEIHNKJHGF;

	private Animator PAMHIHJNDGC;

	private Animator CHDPEENBNBG;

	private Animator INBHNGFCFLA;

	private Animator LPMLPKHDJHD;

	private Animator MGJHGKEIJIB;

	private Animator IPMCAKMNOII;

	private Animator MEEAJBMECOA;

	private RectTransform OLPBIBFHCHB;

	private GFButton JCMEPKJLOEC;

	private GFButton NPLCJMAKJDK;

	private Text CBGMBKKFIHA;

	private Text MALLHIIOJAO;

	private Image IFDBPEJFMPA;

	private RectTransform NGJJFAAJFAD;

	private Image KEACJGCHIEC;

	private RectTransform HOMLCLHEIBM;

	private SmoothMask HHLMHDHOENE;

	private SmoothMask FNGLFMMBMDD;

	private Text EGFMLJCFILF;

	private RectTransform OFCBCPLJACP;

	private Image FCPMGKMPOGL;

	private Image MJPNCKEIKJO;

	private Image KILKDCJCGOF;

	private Image NEAAMNKPGNG;

	private Animator ECMHGJLPJHO;

	private Animator NOFJKKDHDMB;

	private PCKeyComponent GAAKBLAGPPJ;

	private Animator CNOKFBFGJMK;

	private Image GNFGNIFLLDD;

	private Image PDDMFEBDCMP;

	private Image EMHBFJNHNHC;

	private RectTransform DABFGMJMKBB;

	private RectTransform KABCHHFDKOO;

	private Image EKHGBIGJILA;

	private CanvasRenderer DBJOJADEKLN;

	private RectTransform OCKDOPCMLPF;

	private RectTransform MBMCIEDOFJP;

	private Image LDILIHMMIDB;

	private const float AKFPBPJAAFG = 440f;

	private const float EOHGAFFJGNB = 0.85f;

	private const float POJOANCLFCM = 1.2f;

	private const float LJOELDBFGEL = 0.75f;

	private const float JKPNKMDDPMH = 1f;

	private const float FCAPNMPKHGE = 0.25f;

	private const float AGJHLONGKMA = 3.5f;

	private const string NLCLEPJLDOJ = "#a1df3d";

	private const string CAAHDDMECFD = "#ffffff";

	private const string EFFEGLCBHAG = "#FF9494";

	private BCAPJEOLFPI NKHNPICMDLI;

	private int LAIDPMFPNHK;

	private bool IKCOALFBGKB;

	private bool LDFAIKECJGF;

	private bool JNIMEJNBKBA;

	private Button DIHOJBEPDON;

	private bool KENBBAJNFBE;

	private float BFEOLEIKPLG;

	private float BCIGNCLMDAG;

	private float BAEIEJJDGPJ;

	private bool BJKECMOJFNB;

	private bool COGHGCGCDCB;

	private float KDHBLOOPOLE;

	private float NAPOMBDALAL;

	private float JHOGBGJEGAF;

	private float NFDACBGIDMK;

	private DEKMCBGGKNC BJNFEMLDDHJ;

	private HKBLEFDAHKP JFPDMDDKIIG;

	private HKBLEFDAHKP EEGFNGBFDDE;

	private bool FFPOBENLABA;

	private int IPNEMCPLJBP;

	private FJEBDBFNHJN FPILHKCGONK;

	private bool NDPJMGJFKLO;

	private const float OPBHBANAMEA = 2f;

	private const string DKIOJNCMKPE = "New Bool";

	private float OCEFFFLJFKJ;

	private bool KLAIJMIAPNI;

	private Text[] GHILBJHCCJN;

	private Text[] JFNKOFIGLAA;

	private uint DGHFJMHGKOI = uint.MaxValue;

	private uint PMONOJHOKCA = uint.MaxValue;

	private Transform HEIONNKAHAD;

	private Transform BLNOOHKGOAA;

	private bool NLCHLLAEOPM;

	private Animator CEPHJNKHFOC;

	private Animator KKDJNLEAJFK;

	private Transform FOMNLKEIHMK;

	private Transform OPCENPHOHEE;

	private Animator[] ALPDAOOMOEN;

	private Animator[] IDPBKODAIOF;

	private const string INFLIBGCMMA = "Bool";

	private const string NEHIDGBNLHG = "Switch";

	private int APIHEPFHOPB = -1;

	private int DKBPNFOEBMK = -1;

	private const string LBICHLLANIB = "UIRes/Atlas/Lobby/Gym/Img_GymMain_TreadmillBg2_Pressed";

	private const string FLNPHAJBHKM = "UIRes/Atlas/Lobby/Gym/Img_GymMain_TreadmillBg3_Pressed";

	private Sprite GKBJDBAIFOF;

	private Sprite BCFBIHFBJCD;

	private Transform[] LAGJLOMNIDH;

	private Transform[] FJKFIKAKLEB;

	private static void APEEIIPCKNL(Animator[] IGFIOOELBHA, bool DODPLBMHIMH)
	{
		if (IGFIOOELBHA == null)
		{
			return;
		}
		foreach (Animator animator in IGFIOOELBHA)
		{
			if (animator != null)
			{
				animator.SetBool("Bool", !DODPLBMHIMH);
			}
		}
	}

	private bool BJBBGFLPBMI()
	{
		if (ELFCFDPJLAK && PDOHBMDKNGL && BFNMHCFDELN == APPKLJPNHMB.Show && IIAGMJPABCN != null)
		{
			return IIAGMJPABCN.JLJPLNKNJLE == HNHIDOKIEJN.Playing;
		}
		return false;
	}

	private void MHNNKFPFLJJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NDPJMGJFKLO = false;
		AEAEMNGPIFA.text = HLMIBOBLPLD(FPILHKCGONK.FFIJJHHEPPH);
		PLHEIIFAAJF();
		if (NLCHLLAEOPM)
		{
			NLCHLLAEOPM = false;
			HKNCPBLJGNM(CEPHJNKHFOC, JLDANEKNAAH: false);
			HKNCPBLJGNM(KKDJNLEAJFK, JLDANEKNAAH: false);
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		GKEGCNDJJFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		PDOLIMOKOKO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Punch)
		{
			EFDOKCECMAA();
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
		{
			MNLKEOEELHL();
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
		{
			FPJOPAINJFJ();
		}
	}

	private void PLCNFEPKJKC()
	{
		CCKNFPACKKC = KOPKBFMIEEC(GOBOECGMEDP.transform);
		OHCBEOPEKDG = KOPKBFMIEEC(DIOLPHBOBNB.transform);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (BDHKBGEIEAH())
			{
				return;
			}
			if (EEGFGMPPFMK.JLJPLNKNJLE == HNHIDOKIEJN.Playing)
			{
				if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<NOEOIMHGDBK>(LODPNJFOIBN.UIGymPauseDialog) == null)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymPauseDialog);
				}
			}
			else if (EEGFGMPPFMK.JLJPLNKNJLE == HNHIDOKIEJN.Pause)
			{
				if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<DALNMNILJPK>(LODPNJFOIBN.UIGymGameItemDialog) != null)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGymGameItemDialog);
					return;
				}
				EEGFGMPPFMK.JOLEDCPEHGK();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGymPauseDialog);
			}
		}
		else if (Input.GetKeyDown(KeyCode.P))
		{
			OEOPMDLNFED(null);
		}
		if (EEGFGMPPFMK.JLJPLNKNJLE == HNHIDOKIEJN.Pause)
		{
			HIMFOIHDIFP();
			return;
		}
		OGKDCCJEDCH(Time.deltaTime);
		PECHBKPCNFN(Time.deltaTime);
		OJHIKEPHNIK(Time.deltaTime);
		JGNDIIGPIJB(Time.deltaTime);
	}

	public JLCPHBLGJAH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
	}

	private void KNHOEDJLNBH()
	{
		if (LDFAIKECJGF && LEOHCHGDEKM() && NKHNPICMDLI.AMHOMPHMAMP == BCAPJEOLFPI.IHEECBDNJGF.BuildUp)
		{
			NKHNPICMDLI.AMHOMPHMAMP = BCAPJEOLFPI.IHEECBDNJGF.WaitingStart;
		}
		LDFAIKECJGF = false;
	}

	private void IOPPHPJJFFB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			JLNLCOGKFIB.KJKHOEOBEPE(JLDANEKNAAH: false);
			BPBBHMGPGFB.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (NKHNPICMDLI.GGLDBOPHEGO == DEKMCBGGKNC.P1)
			{
				JLNLCOGKFIB.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				BPBBHMGPGFB.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	private void MMLAAMPAPPI(GameObject PJIBLJBPEAO)
	{
		if (KENBBAJNFBE)
		{
			KENBBAJNFBE = false;
		}
		else if (BJKECMOJFNB && PDOHBMDKNGL && BFNMHCFDELN == APPKLJPNHMB.Show && PPFJJPODLFJ.IsInteractable() && LEOHCHGDEKM() && NKHNPICMDLI.JLJPLNKNJLE == HNHIDOKIEJN.Playing && NKHNPICMDLI.AMHOMPHMAMP == BCAPJEOLFPI.IHEECBDNJGF.Qte)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1021125);
			int mJAGBEFIEDB = IMAGGJGBABN(out var OMDPMFDBGBO);
			OPINJGHMPPN(mJAGBEFIEDB, OMDPMFDBGBO);
		}
	}

	private void JCKLKFAPHKF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (NPNBJPBLIIN())
		{
			if (NKHNPICMDLI.GGLDBOPHEGO == DEKMCBGGKNC.P1)
			{
				EBOPMHIKKOK(BNOLIDPODPN, NKHNPICMDLI.AFJDPFENFPL().NpcId, 1);
			}
			else
			{
				EBOPMHIKKOK(NFFFCMAIPIG, NKHNPICMDLI.AFJDPFENFPL().NpcId, 1);
			}
		}
		else if (NKHNPICMDLI.GGLDBOPHEGO == DEKMCBGGKNC.P1)
		{
			EBOPMHIKKOK(NFFFCMAIPIG, NKHNPICMDLI.AFJDPFENFPL().NpcId, 2);
		}
		else
		{
			EBOPMHIKKOK(BNOLIDPODPN, NKHNPICMDLI.AFJDPFENFPL().NpcId, 2);
		}
	}

	[CompilerGenerated]
	private void BINELOHJMIM(object BPHHALPPCME)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		HHHOGKPKHEC.KJKHOEOBEPE(JLDANEKNAAH: false);
		EKHGBIGJILA.KJKHOEOBEPE(JLDANEKNAAH: false);
		DBJOJADEKLN.KJKHOEOBEPE(JLDANEKNAAH: false);
		DPAEFJIFNKO();
	}

	private void MFMNMEAJJOB(bool DODPLBMHIMH)
	{
		EHFJEJHOAMK.interactable = DODPLBMHIMH;
		DOFNGLIAFPM.interactable = DODPLBMHIMH;
		EAPMEDKONBB.interactable = DODPLBMHIMH;
		LICLOOONLNA.interactable = DODPLBMHIMH;
	}

	private void PMHINECDAIO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (IIAGMJPABCN.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			JLNLCOGKFIB.KJKHOEOBEPE(JLDANEKNAAH: false);
			BPBBHMGPGFB.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (IIAGMJPABCN.GGLDBOPHEGO == DEKMCBGGKNC.P1)
			{
				JLNLCOGKFIB.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				BPBBHMGPGFB.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	private void DFKGMCLDJGM(GameObject PJIBLJBPEAO)
	{
		if (NDPJMGJFKLO && PDOHBMDKNGL && BFNMHCFDELN == APPKLJPNHMB.Show)
		{
			FPILHKCGONK?.KIFNGIONAJK();
		}
	}

	[CompilerGenerated]
	private void DIFALKMPKHL()
	{
		if (NKHNPICMDLI != null && NKHNPICMDLI.JLJPLNKNJLE != HNHIDOKIEJN.None)
		{
			NKHNPICMDLI.PFALDOBDPCH();
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
		}
	}

	private void BIOJFOCEFKN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		BKIHGLFHLPC.KJKHOEOBEPE(JLDANEKNAAH: false);
		JNIMEJNBKBA = false;
		DIHOJBEPDON = null;
		FINKHLOPAKI?.NIGLKEKJMIO();
		KENBBAJNFBE = false;
		HHHOGKPKHEC.KJKHOEOBEPE(JLDANEKNAAH: false);
		AAMOMPACENC.KJKHOEOBEPE(JLDANEKNAAH: false);
		EMHBFJNHNHC.KJKHOEOBEPE(JLDANEKNAAH: false);
		EKHGBIGJILA.KJKHOEOBEPE(JLDANEKNAAH: false);
		DBJOJADEKLN.KJKHOEOBEPE(JLDANEKNAAH: false);
		OCKDOPCMLPF.KJKHOEOBEPE(JLDANEKNAAH: false);
		MBMCIEDOFJP.KJKHOEOBEPE(JLDANEKNAAH: false);
		OHPNEGAIDDA();
		HPCBCCOENMD(CPFCNFKCNOA: false);
		EMHNAMCBLBH(CPFCNFKCNOA: false);
		DLODMMBEMDK(NGADOECMJMP: true);
		LAIDPMFPNHK = 0;
		IPNEMCPLJBP = 0;
		NILJJOGEGOD.interactable = true;
		JCMEPKJLOEC.interactable = true;
		NDKLOCHGGNA.interactable = true;
		NPLCJMAKJDK.interactable = true;
		GPIELJPNNJH.SetBool("Bool", value: false);
		FGOFEBLMKMC.SetBool("Bool", value: false);
		ECMHGJLPJHO.SetBool("Bool", value: false);
		NOFJKKDHDMB.SetBool("Bool", value: false);
		BJNFEMLDDHJ = DEKMCBGGKNC.P1;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
		{
			NKHNPICMDLI.BJCOFBHLDGM();
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
		}, Ease.Linear, EECHJBEKAJE: false, BFGGLOHJBIB: false);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		EEGFGMPPFMK = Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK();
		CABFAEFNFJI();
		FJKBFKJBKLH();
		OAFOLKEKPOM();
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			new JLAOALIBKFD(GAHCIDJAOLO.GPJCOMGOKNB().transform).MHCBHMHCEJC("ESC");
			new JLAOALIBKFD(GAAKBLAGPPJ.GPJCOMGOKNB().transform).MHCBHMHCEJC("P");
		}
	}

	private static void MHPMCGBLDFG(Transform[] NDEBLJHAELK, float HIEIONGJBHK)
	{
		if (NDEBLJHAELK != null)
		{
			HIEIONGJBHK = Mathf.Clamp01(HIEIONGJBHK);
			for (int i = 0; i < NDEBLJHAELK.Length; i++)
			{
				Vector3 localScale = NDEBLJHAELK[i].localScale;
				localScale.x = HIEIONGJBHK;
				NDEBLJHAELK[i].localScale = localScale;
			}
		}
	}

	private void PECHBKPCNFN(float PHLIBECGKMO)
	{
		if (!BJKECMOJFNB)
		{
			return;
		}
		if (!LEOHCHGDEKM() || NKHNPICMDLI.JLJPLNKNJLE != HNHIDOKIEJN.Playing || NKHNPICMDLI.AMHOMPHMAMP != BCAPJEOLFPI.IHEECBDNJGF.Qte)
		{
			KNAONMODLEN();
			return;
		}
		NFDACBGIDMK += PHLIBECGKMO;
		if (NFDACBGIDMK >= 3.5f)
		{
			OPINJGHMPPN((int)NBNIDKMHOMD.JHJBAOOLLJJ.OIGBDFEOHNF, HKBLEFDAHKP.BBFMFMHNLNI.Miss);
			return;
		}
		DFEGBMGKMLP dFEGBMGKMLP = NBNIDKMHOMD.JHJBAOOLLJJ;
		float num = dFEGBMGKMLP.ECBAKOKPNAP;
		float num2 = Mathf.Max(0f, (float)dFEGBMGKMLP.KIBMPIBOKFC);
		float num3 = Mathf.Max(0f, (float)dFEGBMGKMLP.MNFECADPCIP);
		if (COGHGCGCDCB)
		{
			KDHBLOOPOLE += NAPOMBDALAL * PHLIBECGKMO + 0.5f * num3 * PHLIBECGKMO * PHLIBECGKMO;
			NAPOMBDALAL += num3 * PHLIBECGKMO;
			if (KDHBLOOPOLE >= num)
			{
				KDHBLOOPOLE = num;
				NAPOMBDALAL = Mathf.Sqrt(num2 * num2 + 2f * num3 * num);
				COGHGCGCDCB = false;
			}
		}
		else
		{
			KDHBLOOPOLE -= Mathf.Max(0f, NAPOMBDALAL * PHLIBECGKMO - 0.5f * num3 * PHLIBECGKMO * PHLIBECGKMO);
			NAPOMBDALAL = Mathf.Max(num2, NAPOMBDALAL - num3 * PHLIBECGKMO);
			if (KDHBLOOPOLE <= 0f)
			{
				KDHBLOOPOLE = 0f;
				NAPOMBDALAL = num2;
				COGHGCGCDCB = true;
			}
		}
		NLIAAADDDGB(KDHBLOOPOLE);
	}

	private void MKFAKODHPHP()
	{
		bool flag = FPILHKCGONK.PBPEJANPNLF != null && FPILHKCGONK.PBPEJANPNLF.FBBLNJDOBHP;
		if (flag != NLCHLLAEOPM)
		{
			NLCHLLAEOPM = flag;
			HKNCPBLJGNM(CEPHJNKHFOC, flag);
			HKNCPBLJGNM(KKDJNLEAJFK, flag);
			FOMNLKEIHMK.KJKHOEOBEPE(flag);
			OPCENPHOHEE.KJKHOEOBEPE(flag);
		}
	}

	private void JGNDIIGPIJB(float PHLIBECGKMO)
	{
		if (IIAGMJPABCN == null)
		{
			return;
		}
		if (!ELFCFDPJLAK)
		{
			ECCMAOPLFHF();
			return;
		}
		if (BJBBGFLPBMI())
		{
			LMDMAOJGONC(KeyCode.Q, GOBOECGMEDP);
			LMDMAOJGONC(KeyCode.E, DIOLPHBOBNB);
			LMDMAOJGONC(KeyCode.A, CDJGCNJHJHM);
			LMDMAOJGONC(KeyCode.D, HENGNFNHOGL);
		}
		AEAEMNGPIFA.text = HLMIBOBLPLD(IIAGMJPABCN.FFIJJHHEPPH);
		MNPDOHECEPJ(IIAGMJPABCN.FFIJJHHEPPH);
		DEIOGBEFGHB();
		FFDMJGBJECG();
		ECCMAOPLFHF();
	}

	private void HIMFOIHDIFP()
	{
		if (IIAGMJPABCN != null)
		{
			DNIFIPPGDCF();
		}
	}

	private void OCOJLMGENIO(GameObject PJIBLJBPEAO)
	{
		if (NDPJMGJFKLO && PDOHBMDKNGL && BFNMHCFDELN == APPKLJPNHMB.Show && JJDOMGHNDHK.IsInteractable())
		{
			FILHMLODIMA(OCIDBBHAIGP: false);
		}
	}

	[CompilerGenerated]
	private void HJNCKEMPFGB(object BPHHALPPCME)
	{
		BKIHGLFHLPC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void FGNNNGABJIM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
		{
			FOIEIFKAKIE(DKMPBDOFJNA);
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
		{
			PMHINECDAIO(DKMPBDOFJNA);
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Punch)
		{
			IOPPHPJJFFB(DKMPBDOFJNA);
		}
	}

	private static void MHBNLIEEGHO(Image HOLIGFLIEDK, string HIBOCEOPPMI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Invalid field token*/;
	}

	public void DPAEFJIFNKO()
	{
		if (BFNMHCFDELN == APPKLJPNHMB.Show && PDOHBMDKNGL && LEOHCHGDEKM() && NKHNPICMDLI.JLJPLNKNJLE == HNHIDOKIEJN.Playing && NKHNPICMDLI.AMHOMPHMAMP == BCAPJEOLFPI.IHEECBDNJGF.BuildUp)
		{
			NPNOCAGLKLK.SetTrigger("FadeOut");
			OOAGIKOGMPB(0.3f, (object BPHHALPPCME) =>
			{
				NPNOCAGLKLK.SetTrigger("FadeIn");
				NPNOCAGLKLK.SetBool("Bool", value: true);
			});
			OOGPGCBBKOL.KJKHOEOBEPE(JLDANEKNAAH: false);
			EGFMLJCFILF.text = HOMJKCMHFCE.OEFJKLGKDEC(808019);
			NKHNPICMDLI.DPAEFJIFNKO();
			KPLMMAJCKBK();
		}
	}

	private void CCLIJIHOJJL()
	{
		DLODMMBEMDK(NGADOECMJMP: false);
		float lDFDKFBCNIF = NKHNPICMDLI.BOPNKMOJOOE(DEKMCBGGKNC.P1);
		OOAGIKOGMPB(lDFDKFBCNIF, (object BPHHALPPCME) =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			HPCBCCOENMD();
			KIGKOPLNLKK(LAIDPMFPNHK, DEKMCBGGKNC.P2);
		});
	}

	private bool CJINEKNLJNF()
	{
		if (FINKHLOPAKI != null && FINKHLOPAKI.isActiveAndEnabled && Singleton<BOKKNKBDPAP>.Instance.PHFLOIOBCAF(FINKHLOPAKI))
		{
			if (DMAIBPDOCDD.LCCKJLDEKND != null)
			{
				return !DMAIBPDOCDD.LCCKJLDEKND.NKGAJNAHHDA(KeyCode.Space);
			}
			return true;
		}
		return false;
	}

	private int FAODMGMIIPM(out HKBLEFDAHKP.BBFMFMHNLNI OMDPMFDBGBO)
	{
		DFEGBMGKMLP dFEGBMGKMLP = NBNIDKMHOMD.JHJBAOOLLJJ;
		float num = Mathf.Abs(BFEOLEIKPLG - BAEIEJJDGPJ);
		if (num <= (float)dFEGBMGKMLP.KGLCNOFCKGN * 0.5f)
		{
			OMDPMFDBGBO = HKBLEFDAHKP.BBFMFMHNLNI.Perfect;
		}
		else if (num >= (float)dFEGBMGKMLP.EIINAONKCGH)
		{
			OMDPMFDBGBO = ((BFEOLEIKPLG < BAEIEJJDGPJ) ? HKBLEFDAHKP.BBFMFMHNLNI.Early : HKBLEFDAHKP.BBFMFMHNLNI.Late);
		}
		else
		{
			OMDPMFDBGBO = HKBLEFDAHKP.BBFMFMHNLNI.Good;
		}
		float t = 0f;
		if (num == 0f)
		{
			t = 1f;
		}
		else if (dFEGBMGKMLP.EIINAONKCGH != 0 && num < (float)dFEGBMGKMLP.EIINAONKCGH)
		{
			float num2 = num / (float)dFEGBMGKMLP.EIINAONKCGH;
			float num3 = Mathf.Exp(-4.5f);
			t = (Mathf.Exp(-4.5f * num2 * num2) - num3) / (1f - num3);
		}
		int num4 = Mathf.RoundToInt(Mathf.Lerp(dFEGBMGKMLP.BIHOFJLCDBK[0], dFEGBMGKMLP.BIHOFJLCDBK[1], t));
		if (num <= (float)dFEGBMGKMLP.KGLCNOFCKGN * 0.5f)
		{
			num4 += (int)dFEGBMGKMLP.JPAFNECJPOP;
		}
		return num4;
	}

	private void GDKBEOLHNMC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Punch)
		{
			BIOJFOCEFKN(DKMPBDOFJNA);
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
		{
			EJKOIGKMJGD(DKMPBDOFJNA);
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
		{
			JCBNNPIDCIL(DKMPBDOFJNA);
		}
	}

	private void NLIAAADDDGB(float KKLLNAOJDIL)
	{
		float t = KKLLNAOJDIL / (float)NBNIDKMHOMD.JHJBAOOLLJJ.ECBAKOKPNAP;
		float num = Mathf.Lerp(0.85f, 1.2f, t);
		Vector3 localScale = DCJDOFKDHOK.rectTransform.localScale;
		localScale.x = num;
		localScale.y = num;
		DCJDOFKDHOK.rectTransform.localScale = localScale;
	}

	private void MBMOHMJLOHB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
		{
			OGLMMEGAPBD(DKMPBDOFJNA);
		}
	}

	private static void BFNEEMFADMF(RectTransform PFIIBHAFLBE, RectTransform OLMDOLGNCOL, TreadmillCharacter KNKKOKLLMCC, bool OLIJEHCKAOE)
	{
		if (!(KNKKOKLLMCC == null) && KNKKOKLLMCC.ConfigData != null)
		{
			float num = KNKKOKLLMCC.CKOEBAOALBD();
			if (!(num <= 0f))
			{
				float num2 = OLMDOLGNCOL.rect.width * ((float)KNKKOKLLMCC.ConfigData.BHFJGPDFBLG / num - 0.5f);
				Vector2 anchoredPosition = PFIIBHAFLBE.anchoredPosition;
				anchoredPosition.x = (OLIJEHCKAOE ? (0f - num2) : num2);
				PFIIBHAFLBE.anchoredPosition = anchoredPosition;
			}
		}
	}

	public bool BDHKBGEIEAH()
	{
		if (LDFAIKECJGF)
		{
			return true;
		}
		return false;
	}

	protected override void FALCDMCOLAO()
	{
		KNHOEDJLNBH();
		KNAONMODLEN();
		ODFKAILIAIO();
		POIMGOEMBKD();
		NKHNPICMDLI?.OECENOIDMFL();
		FPILHKCGONK?.NEGDGEPALJK();
		OAEENCIHHJD = null;
		base.FALCDMCOLAO();
	}

	private void HINCKGDMOJA(bool OCIDBBHAIGP)
	{
		Transform[] array = (OCIDBBHAIGP ? CCKNFPACKKC : OHCBEOPEKDG);
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i] == null))
			{
				if (array[i].gameObject.activeSelf)
				{
					Animator component = array[i].GetComponent<Animator>();
					component?.ResetTrigger("Fadeout");
					component?.SetTrigger("FadeIn");
				}
				else
				{
					array[i].KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
		}
		if (OCIDBBHAIGP)
		{
			PIDMELBPKNJ = 0;
			BANENMPAGBF = 0;
			JHAFAAIJKML = Time.frameCount;
		}
		else
		{
			LPLNNEKOKPF = 0;
			GGHLBLKLKPD = 0;
			DCDNADAPPOO = Time.frameCount;
		}
	}

	private Animator LCCDCNHCNNE(int FBLOLLOFEGM)
	{
		if (!((FBLOLLOFEGM == 1) ? FPILHKCGONK.KCIIAIEBNBH : (!FPILHKCGONK.KCIIAIEBNBH)))
		{
			return NFFFCMAIPIG;
		}
		return BNOLIDPODPN;
	}

	[CompilerGenerated]
	private void KPFBNPLJKDM()
	{
		NKHNPICMDLI.BJCOFBHLDGM();
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
	}

	private void LMDMAOJGONC(KeyCode ENOPGNALLNL, Button IGFOELMFLOP)
	{
		if (Input.GetKeyDown(ENOPGNALLNL) && IGFOELMFLOP.isActiveAndEnabled && IGFOELMFLOP.IsInteractable())
		{
			KJEKGIGMCJD(IGFOELMFLOP);
			IGFOELMFLOP.onClick.Invoke();
		}
	}

	private bool PEPDLGODHDH()
	{
		if (FPILHKCGONK.JLJPLNKNJLE != HNHIDOKIEJN.Countdown)
		{
			return FPILHKCGONK.JLJPLNKNJLE == HNHIDOKIEJN.Countdown2;
		}
		return true;
	}

	private void OGHMJKCHFAL()
	{
		LAIDPMFPNHK = 0;
		IPNEMCPLJBP = 0;
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
		AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
		BKIHGLFHLPC.KJKHOEOBEPE(JLDANEKNAAH: true);
		HFNICJKPMAH.KJKHOEOBEPE(JLDANEKNAAH: true);
		AEAEMNGPIFA.KJKHOEOBEPE(JLDANEKNAAH: false);
		HHHOGKPKHEC.KJKHOEOBEPE(JLDANEKNAAH: false);
		AAMOMPACENC.KJKHOEOBEPE(JLDANEKNAAH: false);
		EMHBFJNHNHC.KJKHOEOBEPE(JLDANEKNAAH: false);
		KIGKOPLNLKK(1, DEKMCBGGKNC.P1);
	}

	private void MHGIPCADLMD(GameObject PJIBLJBPEAO)
	{
		if (PEGJJOMJPNO())
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1021116);
			if (IIAGMJPABCN.MHGIPCADLMD())
			{
				GLKDFKMBJJJ(OCIDBBHAIGP: true);
			}
			FFDMJGBJECG();
		}
	}

	private void CPMMFELEOCF()
	{
		if (!(PPFJJPODLFJ == null) && JNIMEJNBKBA)
		{
			JNIMEJNBKBA = false;
			MEKNDBFIEGB(PPFJJPODLFJ.gameObject);
			PPFJJPODLFJ.onClick.Invoke();
		}
	}

	public void JMHIOLJCONB(float IMBDBDFDNLH)
	{
		IMBDBDFDNLH = Mathf.Clamp01(IMBDBDFDNLH);
		JIOGBBNINNP.value = IMBDBDFDNLH;
		EEHEJMCONEK.fillAmount = IMBDBDFDNLH;
	}

	private void JKILEIHAMDN()
	{
		if (FPILHKCGONK.PBPEJANPNLF != null && !FPILHKCGONK.PBPEJANPNLF.IsCommander)
		{
			float num = FPILHKCGONK.PBPEJANPNLF.CKOEBAOALBD();
			MHPMCGBLDFG(LAGJLOMNIDH, (num > 0f) ? (FPILHKCGONK.PBPEJANPNLF.Energy / num) : 0f);
		}
		if (FPILHKCGONK.PPOOFHHEHBF != null)
		{
			float num2 = FPILHKCGONK.PPOOFHHEHBF.CKOEBAOALBD();
			MHPMCGBLDFG(FJKFIKAKLEB, (num2 > 0f) ? (FPILHKCGONK.PPOOFHHEHBF.Energy / num2) : 0f);
		}
	}

	public void HPCBCCOENMD(bool CPFCNFKCNOA = true)
	{
		ALECGJNLLNK.text = (NKHNPICMDLI.PBPEJANPNLF.CMJGPFOLJMO + NKHNPICMDLI.PBPEJANPNLF.JCKKPBJEJBF).ToString();
		HMEJOHKOPKB.SetTrigger("New Trigger");
	}

	private static Transform[] KOPKBFMIEEC(Transform KEBKFEMHEII)
	{
		Transform transform = KEBKFEMHEII.Find("Trans_Exhaustion/Root");
		if (transform == null)
		{
			return null;
		}
		Transform[] array = new Transform[transform.childCount];
		for (int i = 0; i < transform.childCount; i++)
		{
			array[i] = transform.GetChild(i);
		}
		return array;
	}

	private void HMCAFHDHJLP()
	{
		CGNBIODMEJG();
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		GOBOECGMEDP.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		DIOLPHBOBNB.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (IIAGMJPABCN.PBPEJANPNLF.IsCommander)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male)
			{
				LBHEJMDLBEI.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/Avatar/Avatar_Head_Player_MaleUP");
			}
			else
			{
				LBHEJMDLBEI.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/Avatar/Avatar_Head_Player_FemaleUP");
			}
		}
		else
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(IIAGMJPABCN.PBPEJANPNLF.NpcSkinId);
			LBHEJMDLBEI.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById.CLPIBAHMDDP + "UP");
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(IIAGMJPABCN.PPOOFHHEHBF.NpcSkinId);
		PHJKNCJFIFM.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById2.CLPIBAHMDDP + "UP");
		CPIOMENNHAD.sprite = APCFNMEIDEM.BLNEPIMBPJC(JHOFCDOJOLL.PMIMGMNDPCG);
		GHAHPDCFJOK.sprite = APCFNMEIDEM.BLNEPIMBPJC(JHOFCDOJOLL.PMIMGMNDPCG);
		JLNLCOGKFIB.KJKHOEOBEPE(JLDANEKNAAH: false);
		BPBBHMGPGFB.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (IIAGMJPABCN.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			if (IIAGMJPABCN.GGLDBOPHEGO == DEKMCBGGKNC.P1)
			{
				JLNLCOGKFIB.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				BPBBHMGPGFB.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		PLCNFEPKJKC();
		DNIFIPPGDCF();
		HIIBKKEFMKD();
		DEIOGBEFGHB();
		bool flag = IIAGMJPABCN.GGPKDNJFKHM == IHGPNMHCOND.Spectate;
		APILDAPGHBP.KJKHOEOBEPE(JLDANEKNAAH: true);
		CDJGCNJHJHM.KJKHOEOBEPE(!flag);
		HENGNFNHOGL.KJKHOEOBEPE(!flag);
		CDJGCNJHJHM.interactable = false;
		HENGNFNHOGL.interactable = false;
		INBHNGFCFLA.SetBool("Bool", value: false);
		LPMLPKHDJHD.SetBool("Bool", value: false);
		CDJGCNJHJHM.enabled = true;
		HENGNFNHOGL.enabled = true;
		JEBEELOHKBC();
		OHPNEGAIDDA();
	}

	public void KPLMMAJCKBK()
	{
		KNAONMODLEN();
		if (BFNMHCFDELN == APPKLJPNHMB.Show && LEOHCHGDEKM() && NKHNPICMDLI.JLJPLNKNJLE == HNHIDOKIEJN.Playing && NKHNPICMDLI.AMHOMPHMAMP == BCAPJEOLFPI.IHEECBDNJGF.Qte)
		{
			DFEGBMGKMLP dFEGBMGKMLP = NBNIDKMHOMD.JHJBAOOLLJJ;
			if (dFEGBMGKMLP.ECBAKOKPNAP == 0)
			{
				LoggerHelper.Error("PunchGrowthCircleRadius must be greater than zero.");
				return;
			}
			if (dFEGBMGKMLP.PBAEKEHKABH.Count < 2)
			{
				LoggerHelper.Error("PunchGrowthCirclePerfectAreaPlace must contain minimum and maximum positions.");
				return;
			}
			float a = (float)dFEGBMGKMLP.PBAEKEHKABH[0];
			float b = (float)dFEGBMGKMLP.PBAEKEHKABH[1];
			JHOGBGJEGAF = Mathf.Clamp(UnityEngine.Random.Range(Mathf.Min(a, b), Mathf.Max(a, b)), 0f, dFEGBMGKMLP.ECBAKOKPNAP);
			KDHBLOOPOLE = 0f;
			NAPOMBDALAL = Mathf.Max(0f, (float)dFEGBMGKMLP.KIBMPIBOKFC);
			COGHGCGCDCB = true;
			NLIAAADDDGB(KDHBLOOPOLE);
			float num = Mathf.Clamp(JHOGBGJEGAF - (float)dFEGBMGKMLP.IHFEKFHIIBC, 0f, dFEGBMGKMLP.ECBAKOKPNAP);
			float num2 = Mathf.Clamp(JHOGBGJEGAF + (float)dFEGBMGKMLP.IHFEKFHIIBC, 0f, dFEGBMGKMLP.ECBAKOKPNAP);
			float num3 = Mathf.Lerp(0.75f, 1f, num / (float)dFEGBMGKMLP.ECBAKOKPNAP);
			float num4 = Mathf.Lerp(0.75f, 1f, num2 / (float)dFEGBMGKMLP.ECBAKOKPNAP);
			Vector3 localScale = KCAPBEJHGBH.rectTransform.localScale;
			localScale.x = num4;
			localScale.y = num4;
			KCAPBEJHGBH.rectTransform.localScale = localScale;
			float value = 1f - num3 / num4;
			KCAPBEJHGBH.material.SetFloat("_OutlineWidth", Mathf.Clamp(value, 0f, 0.25f));
			NFDACBGIDMK = 0f;
			BJKECMOJFNB = true;
		}
	}

	private void EJEECOGHCBC(bool CBGPHCPDNOL)
	{
		if (!LDFAIKECJGF)
		{
			return;
		}
		if (!LEOHCHGDEKM() || NKHNPICMDLI.JLJPLNKNJLE != HNHIDOKIEJN.Playing || NKHNPICMDLI.AMHOMPHMAMP != BCAPJEOLFPI.IHEECBDNJGF.BuildUp)
		{
			KNHOEDJLNBH();
			return;
		}
		if (CBGPHCPDNOL)
		{
			KENBBAJNFBE = true;
		}
		LDFAIKECJGF = false;
		OFCBCPLJACP.KJKHOEOBEPE(JLDANEKNAAH: false);
		int cFPDINLKEEA = FAODMGMIIPM(out var OMDPMFDBGBO);
		NKHNPICMDLI.PBPEJANPNLF.KMPKHHMHCHF(LAIDPMFPNHK, cFPDINLKEEA);
		HHHOGKPKHEC.KJKHOEOBEPE(JLDANEKNAAH: true);
		AAMOMPACENC.KJKHOEOBEPE(JLDANEKNAAH: false);
		EMHBFJNHNHC.KJKHOEOBEPE(JLDANEKNAAH: false);
		EEGFNGBFDDE.ALKPHMHCNPG(OMDPMFDBGBO);
		if (OMDPMFDBGBO == HKBLEFDAHKP.BBFMFMHNLNI.Perfect)
		{
			EKHGBIGJILA.KJKHOEOBEPE(JLDANEKNAAH: true);
			DBJOJADEKLN.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (OMDPMFDBGBO == HKBLEFDAHKP.BBFMFMHNLNI.Late || OMDPMFDBGBO == HKBLEFDAHKP.BBFMFMHNLNI.Early)
		{
			MHBNLIEEGHO(LDILIHMMIDB, "#FF9494");
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		OOAGIKOGMPB(1.5f, (object BPHHALPPCME) =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			HHHOGKPKHEC.KJKHOEOBEPE(JLDANEKNAAH: false);
			EKHGBIGJILA.KJKHOEOBEPE(JLDANEKNAAH: false);
			DBJOJADEKLN.KJKHOEOBEPE(JLDANEKNAAH: false);
			DPAEFJIFNKO();
		});
	}

	private void FFDMJGBJECG()
	{
		BenchCharacter benchCharacter = IIAGMJPABCN?.PBPEJANPNLF;
		BenchCharacter benchCharacter2 = IIAGMJPABCN?.IPGKPECGDBN;
		bool flag = HCDPOOKDJGC() && benchCharacter != null && benchCharacter.DIEJKKBHFAI;
		bool flag2 = PEGJJOMJPNO() && benchCharacter2 != null;
		bool flag3 = LMANIEKAEKC();
		bool flag4 = flag3 && benchCharacter2.CFIILEICLIP == BenchCharacter.MABLODDFJLD.Left;
		bool flag5 = flag3 && benchCharacter2.CFIILEICLIP == BenchCharacter.MABLODDFJLD.Right;
		NNCEHFFBJEO(flag4, flag5, flag2);
		JCLNFFMNGMC = !flag | flag2;
		bool flag6 = benchCharacter != null && benchCharacter.DIEJKKBHFAI;
		bool flag7 = !flag6 | flag2;
		bool value = flag2 || (!flag6 && !JPIALCPBEGK);
		INBHNGFCFLA.SetBool("Bool", value);
		LPMLPKHDJHD.SetBool("Bool", value);
		CDJGCNJHJHM.enabled = !flag7;
		HENGNFNHOGL.enabled = !flag7;
		if (IIAGMJPABCN.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			CDJGCNJHJHM.KJKHOEOBEPE(JLDANEKNAAH: false);
			HENGNFNHOGL.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		NGJJFAAJFAD.KJKHOEOBEPE(JLDANEKNAAH: true);
		HOMLCLHEIBM.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (benchCharacter != null && benchCharacter.GEMHMLNFOOP != 0)
		{
			float num = benchCharacter.GEMHMLNFOOP;
			FCPMGKMPOGL.fillAmount = Mathf.Clamp01((float)benchCharacter.GJAJLBEIINB / num);
			MJPNCKEIKJO.fillAmount = Mathf.Clamp01((float)benchCharacter.JANHMLAIJJI / num);
		}
		else
		{
			FCPMGKMPOGL.fillAmount = 0f;
			MJPNCKEIKJO.fillAmount = 0f;
		}
		float num2 = (flag3 ? benchCharacter2.HIHDALFAEHE : 0f);
		float num3 = ((num2 > 0f) ? Mathf.Clamp01(benchCharacter2.CCDBNABFCOC / num2) : 0f);
		IFDBPEJFMPA.fillAmount = (flag4 ? num3 : 0f);
		KEACJGCHIEC.fillAmount = (flag5 ? num3 : 0f);
	}

	private bool HCDPOOKDJGC()
	{
		if (BJBBGFLPBMI())
		{
			return IIAGMJPABCN.GGPKDNJFKHM == IHGPNMHCOND.PvE;
		}
		return false;
	}

	private void MNLKEOEELHL()
	{
		FPILHKCGONK = EEGFGMPPFMK as FJEBDBFNHJN;
		if (FPILHKCGONK == null)
		{
			LoggerHelper.Error("游戏管理器类型错误，无法初始化跑步机游戏");
			return;
		}
		HHDCMEGGCPN();
		FIPEGPGBEBC();
		NJGALOCNJCF();
	}

	private void DEIOGBEFGHB()
	{
		if (IIAGMJPABCN?.PBPEJANPNLF != null)
		{
			ALECGJNLLNK.text = IIAGMJPABCN.PBPEJANPNLF.OOPCDMFNNIE.ToString();
		}
		if (IIAGMJPABCN?.PPOOFHHEHBF != null)
		{
			MIFDJNKHAEC.text = IIAGMJPABCN.PPOOFHHEHBF.OOPCDMFNNIE.ToString();
		}
	}

	[CompilerGenerated]
	private void KKBNCFAJCIN()
	{
		EEGFGMPPFMK.JOLEDCPEHGK();
	}

	private void LDOHDOANNJN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Punch)
		{
			AFPGEDAIKKJ(DKMPBDOFJNA);
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
		{
			DMOPAGDJIBN(DKMPBDOFJNA);
		}
	}

	private void JPBONCAHJOH()
	{
		if (!(PPFJJPODLFJ == null))
		{
			JNIMEJNBKBA = true;
			JFOIIMBGICE(PPFJJPODLFJ.gameObject);
		}
	}

	private void ECCMAOPLFHF()
	{
		bool flag = JCLNFFMNGMC || !ELFCFDPJLAK || IIAGMJPABCN.JLJPLNKNJLE != HNHIDOKIEJN.Playing || Time.time - AFHLKINCECO < 2f;
		if (flag != OJAKNJHEFBE)
		{
			OJAKNJHEFBE = flag;
			INBHNGFCFLA.SetBool("Bool_Guidance", flag);
			LPMLPKHDJHD.SetBool("Bool_Guidance", flag);
		}
	}

	private void OHFEILIFJPD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (NKHNPICMDLI.AFJDPFENFPL().IsPerfect)
		{
			NKHNPICMDLI.HLDLNNNCPOE();
		}
	}

	private void OEOPMDLNFED(GameObject PJIBLJBPEAO)
	{
		if (EEGFGMPPFMK != null && EEGFGMPPFMK.JLJPLNKNJLE == HNHIDOKIEJN.Playing)
		{
			EEGFGMPPFMK.CGCIJAFOEMM();
			DALNMNILJPK.DNEOIPFGIAP lCHDHKPOFMB = new DALNMNILJPK.DNEOIPFGIAP
			{
				CKOEAFHBGGN = 0u,
				HGEGBGBIFDN = EEGFGMPPFMK.NAJIIMOICOE,
				HCPHHBEOLJF = () =>
				{
					EEGFGMPPFMK.JOLEDCPEHGK();
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymGameItemDialog, lCHDHKPOFMB);
		}
	}

	[CompilerGenerated]
	private void BOOABEKADHO(object NAPOICNDPCB)
	{
		OHHGOHOMNJN = null;
		JPIALCPBEGK = false;
		FFDMJGBJECG();
	}

	private void POIMGOEMBKD()
	{
		ELFCFDPJLAK = false;
		CGNBIODMEJG();
		NNCEHFFBJEO(CKMMLNCLOAL: false, EMBENFKKNNI: false, FDAGGONEDLC: false);
		HIIBKKEFMKD();
		JLNLCOGKFIB.KJKHOEOBEPE(JLDANEKNAAH: false);
		BPBBHMGPGFB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void KJEKGIGMCJD(Button IGFOELMFLOP)
	{
		GCDENPENIEH CS_0024_003C_003E8__locals8 = new GCDENPENIEH();
		CS_0024_003C_003E8__locals8.button = IGFOELMFLOP;
		if (CS_0024_003C_003E8__locals8.button == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.pointerEventData = new PointerEventData(EventSystem.current);
		CS_0024_003C_003E8__locals8.button.OnPointerDown(CS_0024_003C_003E8__locals8.pointerEventData);
		OOAGIKOGMPB(0.1f, (object o) =>
		{
			if (!(CS_0024_003C_003E8__locals8.button == null))
			{
				CS_0024_003C_003E8__locals8.button.OnPointerUp(CS_0024_003C_003E8__locals8.pointerEventData);
			}
		});
	}

	private static Transform[] DFGHIAJNMMK(Transform JEFDCNJPIAH)
	{
		if (JEFDCNJPIAH == null)
		{
			return null;
		}
		Transform[] array = new Transform[JEFDCNJPIAH.childCount];
		int num = 0;
		for (int i = 0; i < JEFDCNJPIAH.childCount; i++)
		{
			Transform child = JEFDCNJPIAH.GetChild(i);
			if (child.GetComponent<Image>() != null)
			{
				array[num++] = child;
			}
		}
		if (num == 0)
		{
			return null;
		}
		Transform[] array2 = new Transform[num];
		Array.Copy(array, array2, num);
		return array2;
	}

	private void KIGKOPLNLKK(int HOLGLJJKALN, DEKMCBGGKNC CIFGCLAPDHI)
	{
		CKPHBLPHEEK(CIFGCLAPDHI);
		DIHOJBEPDON = null;
		KNHOEDJLNBH();
		KNAONMODLEN();
		NKHNPICMDLI.KIGKOPLNLKK(HOLGLJJKALN, CIFGCLAPDHI);
		NPNOCAGLKLK.SetBool("Bool", value: false);
		OOGPGCBBKOL.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (LEOHCHGDEKM())
		{
			AEDMHKKGIPI();
		}
		if (NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			DLBDIFIOFHE();
		}
		ICPBPDLJBDP.KJKHOEOBEPE(NKHNPICMDLI.KBEBIGDGHIL);
		FOOIMFHHEFL.KJKHOEOBEPE(!NKHNPICMDLI.KBEBIGDGHIL);
		KNGEOLAIADA.sprite = APCFNMEIDEM.BLNEPIMBPJC(BCAPJEOLFPI.JFILCJIAEHB(HOLGLJJKALN));
		HFNICJKPMAH.sprite = APCFNMEIDEM.BLNEPIMBPJC(BCAPJEOLFPI.EAJLFFBHIIH(HOLGLJJKALN));
		IOBODKENMGD.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (LAIDPMFPNHK != HOLGLJJKALN)
		{
			CCMAHMCLIFO CS_0024_003C_003E8__locals13 = new CCMAHMCLIFO();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			CS_0024_003C_003E8__locals13.isFirstRound = LAIDPMFPNHK == 0;
			float pBJNMIALFIJ = 0f;
			if (BJNFEMLDDHJ != CIFGCLAPDHI)
			{
				pBJNMIALFIJ = 0.5f;
			}
			OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: false);
			AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: false);
			KKOMJCNOBBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			GFMAALELJOD.KJKHOEOBEPE(JLDANEKNAAH: false);
			JMNKAHAFJKC(pBJNMIALFIJ, (object a) =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.IOBODKENMGD.KJKHOEOBEPE(JLDANEKNAAH: true);
				CS_0024_003C_003E8__locals13._003C_003E4__this.JMNKAHAFJKC(1.5f, (object o) =>
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.IOBODKENMGD.KJKHOEOBEPE(JLDANEKNAAH: false);
					CS_0024_003C_003E8__locals13._003C_003E4__this.OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
					CS_0024_003C_003E8__locals13._003C_003E4__this.AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
					CS_0024_003C_003E8__locals13._003C_003E4__this.KKOMJCNOBBJ.KJKHOEOBEPE(CS_0024_003C_003E8__locals13._003C_003E4__this.NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.PvE);
					CS_0024_003C_003E8__locals13._003C_003E4__this.GFMAALELJOD.KJKHOEOBEPE(CS_0024_003C_003E8__locals13._003C_003E4__this.NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.Spectate);
					if (CS_0024_003C_003E8__locals13.isFirstRound)
					{
						CS_0024_003C_003E8__locals13._003C_003E4__this.KNLOEPNJDIK.Play("FadeIn", 0, 0f);
					}
				});
			});
		}
		if (BJNFEMLDDHJ != CIFGCLAPDHI)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
			{
				if (NKHNPICMDLI != null && NKHNPICMDLI.JLJPLNKNJLE != HNHIDOKIEJN.None)
				{
					NKHNPICMDLI.PFALDOBDPCH();
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
				}
			}, Ease.Linear, EECHJBEKAJE: false, BFGGLOHJBIB: false);
		}
		else
		{
			NKHNPICMDLI.PFALDOBDPCH();
		}
		NKHNPICMDLI.OJKEJHNJANA(IPNEMCPLJBP);
		NKHNPICMDLI.OJBJKIHEPMP(0);
		LAIDPMFPNHK = HOLGLJJKALN;
		BJNFEMLDDHJ = CIFGCLAPDHI;
	}

	private void FCKNLCAGMPF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(PKMEJGIKEAH).onDown = CDPDKGIIOJJ;
		ButtonEventTriggerListener.GMBACJEEACH(JJDOMGHNDHK).onDown = OCOJLMGENIO;
		GKBJDBAIFOF = APCFNMEIDEM.JKJJINICGJN("UIRes/Atlas/Lobby/Gym/Img_GymMain_TreadmillBg2_Pressed");
		BCFBIHFBJCD = APCFNMEIDEM.JKJJINICGJN("UIRes/Atlas/Lobby/Gym/Img_GymMain_TreadmillBg3_Pressed");
		LAGJLOMNIDH = DFGHIAJNMMK((AMKFPJFJEFP == null) ? null : AMKFPJFJEFP.transform);
		FJKFIKAKLEB = DFGHIAJNMMK((EIJEINGACII == null) ? null : EIJEINGACII.transform);
		HEIONNKAHAD = PKMEJGIKEAH.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_ImgLight");
		BLNOOHKGOAA = JJDOMGHNDHK.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_ImgLight");
		CEPHJNKHFOC = PKMEJGIKEAH.GetComponent<LuaBindingNew>().GMBACJEEACH<Animator>("mAnimator_ImgLight");
		KKDJNLEAJFK = JJDOMGHNDHK.GetComponent<LuaBindingNew>().GMBACJEEACH<Animator>("mAnimator_ImgLight");
		FOMNLKEIHMK = PKMEJGIKEAH.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_Fx1");
		OPCENPHOHEE = JJDOMGHNDHK.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_Fx1");
		ButtonEventTriggerListener.GMBACJEEACH(EHFJEJHOAMK).onClick = DFKGMCLDJGM;
		ButtonEventTriggerListener.GMBACJEEACH(DOFNGLIAFPM).onClick = OPADIHHHEKF;
		ButtonEventTriggerListener.GMBACJEEACH(EAPMEDKONBB).onClick = DFKGMCLDJGM;
		ButtonEventTriggerListener.GMBACJEEACH(LICLOOONLNA).onClick = OPADIHHHEKF;
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			Button button = PKMEJGIKEAH.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon");
			PAJHHBEOKAA pAJHHBEOKAA = new PAJHHBEOKAA(button.transform);
			pAJHHBEOKAA.NHAONKJBFNO("A");
			pAJHHBEOKAA.INGPHANAFGI(JMIBAFKJDJF: false);
			button.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			Button button2 = JJDOMGHNDHK.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon");
			PAJHHBEOKAA pAJHHBEOKAA2 = new PAJHHBEOKAA(button2.transform);
			pAJHHBEOKAA2.NHAONKJBFNO("D");
			pAJHHBEOKAA2.INGPHANAFGI(JMIBAFKJDJF: false);
			button2.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			Button button3 = EAPMEDKONBB.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC");
			PAJHHBEOKAA pAJHHBEOKAA3 = new PAJHHBEOKAA(button3.transform);
			pAJHHBEOKAA3.NHAONKJBFNO("1");
			pAJHHBEOKAA3.INGPHANAFGI(JMIBAFKJDJF: false);
			button3.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			Button button4 = LICLOOONLNA.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC");
			PAJHHBEOKAA pAJHHBEOKAA4 = new PAJHHBEOKAA(button4.transform);
			pAJHHBEOKAA4.NHAONKJBFNO("2");
			pAJHHBEOKAA4.INGPHANAFGI(JMIBAFKJDJF: false);
			button4.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		ALPDAOOMOEN = new Animator[2]
		{
			EHFJEJHOAMK.GetComponent<Animator>(),
			EAPMEDKONBB.GetComponent<Animator>()
		};
		IDPBKODAIOF = new Animator[2]
		{
			DOFNGLIAFPM.GetComponent<Animator>(),
			LICLOOONLNA.GetComponent<Animator>()
		};
		GHILBJHCCJN = new Text[2]
		{
			EHFJEJHOAMK.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num"),
			EAPMEDKONBB.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num")
		};
		JFNKOFIGLAA = new Text[2]
		{
			DOFNGLIAFPM.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num"),
			LICLOOONLNA.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num")
		};
	}

	private void ODFKAILIAIO()
	{
		NDPJMGJFKLO = false;
	}

	[CompilerGenerated]
	private void DFFHGCACLEK(object BPHHALPPCME)
	{
		AAMOMPACENC.KJKHOEOBEPE(JLDANEKNAAH: false);
		NPNOCAGLKLK.SetTrigger("FadeOut");
		OCKDOPCMLPF.KJKHOEOBEPE(JLDANEKNAAH: false);
		MBMCIEDOFJP.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void CBNHIAGIGNK()
	{
		KNHOEDJLNBH();
		KNAONMODLEN();
		ODFKAILIAIO();
		POIMGOEMBKD();
		base.CBNHIAGIGNK();
	}

	private void HJDKEDLFNNO()
	{
		IHMGDLNEPCB(IPMCAKMNOII, FPILHKCGONK.PBPEJANPNLF, ref APIHEPFHOPB);
		IHMGDLNEPCB(MEEAJBMECOA, FPILHKCGONK.PPOOFHHEHBF, ref DKBPNFOEBMK);
	}

	private bool LMANIEKAEKC()
	{
		BenchCharacter benchCharacter = IIAGMJPABCN?.IPGKPECGDBN;
		if (ELFCFDPJLAK && benchCharacter != null && benchCharacter.KGJLKJALOBH)
		{
			if (IIAGMJPABCN.GGPKDNJFKHM != IHGPNMHCOND.PvE)
			{
				return benchCharacter.CPCMHAGKIFJ;
			}
			return true;
		}
		return false;
	}

	private void BEOMOAKLENO(bool OCIDBBHAIGP)
	{
		Transform[] array = (OCIDBBHAIGP ? CCKNFPACKKC : OHCBEOPEKDG);
		int num = (OCIDBBHAIGP ? PIDMELBPKNJ : LPLNNEKOKPF);
		int i = (OCIDBBHAIGP ? BANENMPAGBF : GGHLBLKLKPD);
		int num2 = (OCIDBBHAIGP ? JHAFAAIJKML : DCDNADAPPOO);
		if (array == null || i >= num || Time.frameCount <= num2)
		{
			return;
		}
		Animator animator = (OCIDBBHAIGP ? PAMHIHJNDGC : CHDPEENBNBG);
		if (animator != null)
		{
			if (!animator.isActiveAndEnabled)
			{
				return;
			}
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.IsName("FadeIn.Ani_Btn_GymMain_BenchPress_Exhaustion_FadeIn") && currentAnimatorStateInfo.normalizedTime < 1f)
			{
				return;
			}
		}
		for (; i < num; i++)
		{
			Transform transform = array[array.Length - 1 - i];
			if (transform != null)
			{
				if (!transform.gameObject.activeInHierarchy)
				{
					break;
				}
				Animator component = transform.GetComponent<Animator>();
				component?.ResetTrigger("FadeIn");
				component?.SetTrigger("Fadeout");
			}
		}
		if (OCIDBBHAIGP)
		{
			BANENMPAGBF = i;
		}
		else
		{
			GGHLBLKLKPD = i;
		}
	}

	private void EFDOKCECMAA()
	{
		JNIMEJNBKBA = false;
		DIHOJBEPDON = null;
		NKHNPICMDLI = EEGFGMPPFMK as BCAPJEOLFPI;
		if (NKHNPICMDLI == null)
		{
			LoggerHelper.Error("游戏管理器类型错误，无法初始化拳击游戏");
		}
		else
		{
			DPGCGFDHCGB();
		}
	}

	private void KNAONMODLEN()
	{
		BJKECMOJFNB = false;
		NFDACBGIDMK = 0f;
	}

	public void AEDMHKKGIPI()
	{
		KKOMJCNOBBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		GFMAALELJOD.KJKHOEOBEPE(JLDANEKNAAH: false);
		KNHOEDJLNBH();
		IKCOALFBGKB = false;
		if (!LEOHCHGDEKM())
		{
			return;
		}
		DFEGBMGKMLP dFEGBMGKMLP = NBNIDKMHOMD.JHJBAOOLLJJ;
		BFEOLEIKPLG = 0f;
		BCIGNCLMDAG = (float)dFEGBMGKMLP.DDEHGIMALDN;
		JMHIOLJCONB(0f);
		EGFMLJCFILF.text = HOMJKCMHFCE.OEFJKLGKDEC(808019);
		MHBNLIEEGHO(LDILIHMMIDB, "#ffffff");
		if (dFEGBMGKMLP.CMODPPDGKLH == 0)
		{
			LoggerHelper.Error("PunchBarLength must be greater than zero.");
			return;
		}
		if (dFEGBMGKMLP.ILINOGONEPF.Count < 2)
		{
			LoggerHelper.Error("PunchPerfectPointRange must contain minimum and maximum positions.");
			return;
		}
		BAEIEJJDGPJ = UnityEngine.Random.Range(dFEGBMGKMLP.ILINOGONEPF[0], dFEGBMGKMLP.ILINOGONEPF[1]);
		float num = 440f / (float)dFEGBMGKMLP.CMODPPDGKLH;
		RectTransform component = AKFIEKDNEKJ.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float)dFEGBMGKMLP.KGLCNOFCKGN * num);
		Vector2 anchoredPosition = component.anchoredPosition;
		anchoredPosition.x = BAEIEJJDGPJ * num - 440f;
		component.anchoredPosition = anchoredPosition;
		if (dFEGBMGKMLP.BIHOFJLCDBK.Count < 2)
		{
			LoggerHelper.Error("PunchBarPointRange must contain minimum and maximum scores.");
			return;
		}
		BKIHGLFHLPC.KJKHOEOBEPE(JLDANEKNAAH: true);
		OFCBCPLJACP.KJKHOEOBEPE(JLDANEKNAAH: true);
		IKCOALFBGKB = true;
	}

	private void GCACBNAHMAK()
	{
		bool flag = FPILHKCGONK.DLOAANEBBBJ;
		JLNLCOGKFIB.KJKHOEOBEPE(flag && FPILHKCGONK.KCIIAIEBNBH);
		BPBBHMGPGFB.KJKHOEOBEPE(flag && !FPILHKCGONK.KCIIAIEBNBH);
	}

	private void NONNKFLAJAF(uint DCPBIECGKOB)
	{
		BenchCharacter benchCharacter = IIAGMJPABCN?.PBPEJANPNLF;
		if (!(benchCharacter == null) && benchCharacter.OOPCDMFNNIE > DCPBIECGKOB)
		{
			OHHGOHOMNJN?.OFCHJEBIIKP();
			JPIALCPBEGK = true;
			DABFGMJMKBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			KABCHHFDKOO.KJKHOEOBEPE(JLDANEKNAAH: false);
			DABFGMJMKBB.KJKHOEOBEPE(JLDANEKNAAH: true);
			KABCHHFDKOO.KJKHOEOBEPE(JLDANEKNAAH: true);
			OHHGOHOMNJN = OOAGIKOGMPB(1.2f, (object NAPOICNDPCB) =>
			{
				OHHGOHOMNJN = null;
				JPIALCPBEGK = false;
				FFDMJGBJECG();
			});
		}
	}

	private void JIFFLLAEFBH()
	{
		int iPHIGCPAMGO;
		if (EEGFGMPPFMK.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
			{
				return;
			}
			iPHIGCPAMGO = 808035;
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
		{
			iPHIGCPAMGO = (int)LKPKEOCIFAI.GFADLEJGFHI.BICGDAFKGPB;
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Punch)
		{
			iPHIGCPAMGO = (int)LKPKEOCIFAI.GFADLEJGFHI.MCIBIGPAINK;
		}
		else
		{
			if (EEGFGMPPFMK.NCOMDIFMKLO != ELCLECKEIGP.BBPACABGNMM.Treadmill)
			{
				return;
			}
			iPHIGCPAMGO = (int)LKPKEOCIFAI.GFADLEJGFHI.EKHMACPNGDP;
		}
		HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO);
		HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void ECGEEPCKPEC(Animator AJAGGLGJNBH, uint CLJKOPMDEHI)
	{
		AJAGGLGJNBH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJAGGLGJNBH.KJKHOEOBEPE(JLDANEKNAAH: true);
		AJAGGLGJNBH.SetInteger("New Int", 3);
		AJAGGLGJNBH.transform.Find("GrpInfo/Text_Des").GetComponent<Text>().text = HOMJKCMHFCE.OEFJKLGKDEC(802543);
		Image component = AJAGGLGJNBH.transform.Find("GrpInfo/Trans_Chr/GrpMask/Img_Chr").GetComponent<Image>();
		NFFLLALBLHM dataById = LKPKEOCIFAI.JCJCJBGHKCD.GetDataById(CLJKOPMDEHI);
		HDFKLJFDGLD dataById2 = LKPKEOCIFAI.DMHANJNNHHD.GetDataById(dataById.NOHGGANLICK);
		component.sprite = APCFNMEIDEM.NPPBJCMDLCL(dataById2.HJANMMINPGN);
	}

	private void OJHIKEPHNIK(float PHLIBECGKMO)
	{
		if (FPILHKCGONK == null)
		{
			return;
		}
		if (!NDPJMGJFKLO || PEPDLGODHDH())
		{
			LAJCGCCDIPN();
			return;
		}
		if (PDOHBMDKNGL && BFNMHCFDELN == APPKLJPNHMB.Show)
		{
			if (FPILHKCGONK.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
			{
				if (Input.GetKeyDown(KeyCode.Alpha1))
				{
					KJEKGIGMCJD(EHFJEJHOAMK);
					KJEKGIGMCJD(EAPMEDKONBB);
					DFKGMCLDJGM(null);
				}
				else if (Input.GetKeyDown(KeyCode.Alpha2))
				{
					KJEKGIGMCJD(DOFNGLIAFPM);
					KJEKGIGMCJD(LICLOOONLNA);
					OPADIHHHEKF(null);
				}
			}
			else if (Input.GetKeyDown(KeyCode.A))
			{
				KJEKGIGMCJD(PKMEJGIKEAH);
				FILHMLODIMA(OCIDBBHAIGP: true);
			}
			else if (Input.GetKeyDown(KeyCode.D))
			{
				KJEKGIGMCJD(JJDOMGHNDHK);
				FILHMLODIMA(OCIDBBHAIGP: false);
			}
		}
		AEAEMNGPIFA.text = HLMIBOBLPLD(FPILHKCGONK.FFIJJHHEPPH);
		MNPDOHECEPJ(FPILHKCGONK.FFIJJHHEPPH);
		PLHEIIFAAJF();
		JKILEIHAMDN();
		HJDKEDLFNNO();
		LAJCGCCDIPN();
		MKFAKODHPHP();
		if (FPILHKCGONK.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			GEKBKBDLNLD();
		}
	}

	private void KIGAKIBLBHM()
	{
		if (JNIMEJNBKBA && !Input.GetKey(KeyCode.Space))
		{
			CPMMFELEOCF();
		}
		if (NKHNPICMDLI == null || !PDOHBMDKNGL || BFNMHCFDELN != APPKLJPNHMB.Show || !CJINEKNLJNF() || NKHNPICMDLI.JLJPLNKNJLE != HNHIDOKIEJN.Playing)
		{
			return;
		}
		if (NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.PvE)
		{
			if (LEOHCHGDEKM() && Input.GetKeyDown(KeyCode.Space) && PPFJJPODLFJ.gameObject.activeInHierarchy && PPFJJPODLFJ.IsInteractable())
			{
				KJEKGIGMCJD(PPFJJPODLFJ);
				JPBONCAHJOH();
			}
		}
		else
		{
			if (NKHNPICMDLI.GGPKDNJFKHM != IHGPNMHCOND.Spectate)
			{
				return;
			}
			bool keyDown = Input.GetKeyDown(KeyCode.Space);
			bool keyUp = Input.GetKeyUp(KeyCode.Space);
			if (!keyDown && !keyUp)
			{
				return;
			}
			if (keyDown)
			{
				bool flag = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile;
				Button button;
				if (NPNBJPBLIIN())
				{
					button = (flag ? NILJJOGEGOD : JCMEPKJLOEC);
				}
				else
				{
					button = (flag ? NDKLOCHGGNA : NPLCJMAKJDK);
				}
				DIHOJBEPDON = ((button.isActiveAndEnabled && button.IsInteractable()) ? button : null);
				if (DIHOJBEPDON != null)
				{
					KJEKGIGMCJD(DIHOJBEPDON);
				}
			}
			if (keyUp)
			{
				Button dIHOJBEPDON = DIHOJBEPDON;
				DIHOJBEPDON = null;
				if (dIHOJBEPDON != null && dIHOJBEPDON.isActiveAndEnabled && dIHOJBEPDON.IsInteractable())
				{
					dIHOJBEPDON.onClick.Invoke();
				}
			}
		}
	}

	private void HIIBKKEFMKD()
	{
		IFDBPEJFMPA.fillAmount = 0f;
		KEACJGCHIEC.fillAmount = 0f;
		FCPMGKMPOGL.fillAmount = 0f;
		MJPNCKEIKJO.fillAmount = 0f;
	}

	private static void LDDINHMOGCC(Text[] BBINMNFNICE, uint CCFNJIAIHMB)
	{
		if (BBINMNFNICE == null)
		{
			return;
		}
		string text = CCFNJIAIHMB.ToString();
		for (int i = 0; i < BBINMNFNICE.Length; i++)
		{
			if (BBINMNFNICE[i] != null)
			{
				BBINMNFNICE[i].text = text;
			}
		}
	}

	private void LAJCGCCDIPN()
	{
		bool flag = !NDPJMGJFKLO || PEPDLGODHDH() || Time.time - OCEFFFLJFKJ < 2f;
		if (flag != KLAIJMIAPNI)
		{
			KLAIJMIAPNI = flag;
			MGJHGKEIJIB.SetBool("New Bool", flag);
		}
	}

	private void FPJOPAINJFJ()
	{
		IIAGMJPABCN = EEGFGMPPFMK as JHOFCDOJOLL;
		if (IIAGMJPABCN == null)
		{
			LoggerHelper.Error("游戏管理器类型错误，无法初始化卧推游戏");
		}
		else
		{
			HMCAFHDHJLP();
		}
	}

	private void MNPDOHECEPJ(float GOOLHNKABCB)
	{
		bool flag = GOOLHNKABCB <= 3f;
		if (flag != FDGDGHKEDAL)
		{
			FDGDGHKEDAL = flag;
			CNOKFBFGJMK.SetBool("New Bool", flag);
		}
	}

	private void EKKDOACHKII()
	{
		OCEFFFLJFKJ = Time.time - 2f;
		KLAIJMIAPNI = true;
		MGJHGKEIJIB.SetBool("New Bool", value: true);
	}

	private void BBHALJFGKEG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FCKKDGFCPKB(DKMPBDOFJNA);
	}

	private void MEDCFKDMGMK()
	{
		AEAEMNGPIFA.text = HLMIBOBLPLD(IIAGMJPABCN.FFIJJHHEPPH);
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
		AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
		APILDAPGHBP.KJKHOEOBEPE(JLDANEKNAAH: true);
		HFNICJKPMAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AEAEMNGPIFA.KJKHOEOBEPE(JLDANEKNAAH: true);
		CDJGCNJHJHM.interactable = true;
		HENGNFNHOGL.interactable = true;
		FFDMJGBJECG();
	}

	private void AFPGEDAIKKJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (NPNBJPBLIIN())
		{
			if (NKHNPICMDLI.GGLDBOPHEGO == DEKMCBGGKNC.P1)
			{
				HAKDDONPOBG(BNOLIDPODPN, NKHNPICMDLI.AFJDPFENFPL().NpcId, 1);
			}
			else
			{
				HAKDDONPOBG(NFFFCMAIPIG, NKHNPICMDLI.AFJDPFENFPL().NpcId, 1);
			}
		}
		else if (NKHNPICMDLI.GGLDBOPHEGO == DEKMCBGGKNC.P1)
		{
			HAKDDONPOBG(NFFFCMAIPIG, NKHNPICMDLI.AFJDPFENFPL().NpcId, 2);
		}
		else
		{
			HAKDDONPOBG(BNOLIDPODPN, NKHNPICMDLI.AFJDPFENFPL().NpcId, 2);
		}
	}

	private void HHENICIFBKD(GameObject PJIBLJBPEAO)
	{
		if (NKHNPICMDLI.ILOLEHDCOJK != 0)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1021131);
			NKHNPICMDLI.AHNNHLDFFJO(FFPOBENLABA);
			_ = FFPOBENLABA;
			DLBDIFIOFHE();
		}
	}

	private void DNIFIPPGDCF()
	{
		BenchCharacter benchCharacter = IIAGMJPABCN?.IPGKPECGDBN;
		bool flag = LMANIEKAEKC();
		bool cKMMLNCLOAL = flag && benchCharacter.CFIILEICLIP == BenchCharacter.MABLODDFJLD.Left;
		bool eMBENFKKNNI = flag && benchCharacter.CFIILEICLIP == BenchCharacter.MABLODDFJLD.Right;
		NNCEHFFBJEO(cKMMLNCLOAL, eMBENFKKNNI, PEGJJOMJPNO());
	}

	private void LFNIOOAKIMK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EBOJFJBNNMO(DKMPBDOFJNA);
	}

	private void KCPJOLBMPPI()
	{
		OCEFFFLJFKJ = Time.time;
	}

	private void OAFOLKEKPOM()
	{
		MLMKNPCIAIB(HONPPNLECMP.BeginCountdown, FDNBDGOEMLN);
		MLMKNPCIAIB(HONPPNLECMP.OnRestartGame, GDKBEOLHNMC);
		MLMKNPCIAIB(HONPPNLECMP.TreadmillGameOver, MHNNKFPFLJJ);
		MLMKNPCIAIB(HONPPNLECMP.SupportChrSelected, FGNNNGABJIM);
		MLMKNPCIAIB(HONPPNLECMP.NpcBuildUpEnd, BBHALJFGKEG);
		MLMKNPCIAIB(HONPPNLECMP.NpcBuildUpStart, LFNIOOAKIMK);
		MLMKNPCIAIB(HONPPNLECMP.UseItemSuccess, LDOHDOANNJN);
		MLMKNPCIAIB(HONPPNLECMP.UseItemFail, KBDHOOEENJA);
		MLMKNPCIAIB(HONPPNLECMP.UseItemDisabled, MBMOHMJLOHB);
		MLMKNPCIAIB(HONPPNLECMP.HitDisplayShowEnd, OHFEILIFJPD);
		MLMKNPCIAIB(HONPPNLECMP.PunchCharacterHit, FFFCNDOPKNG);
	}

	private bool NPNBJPBLIIN()
	{
		if (NKHNPICMDLI.GGLDBOPHEGO == DEKMCBGGKNC.P1)
		{
			return NKHNPICMDLI.KBEBIGDGHIL;
		}
		return !NKHNPICMDLI.KBEBIGDGHIL;
	}

	private void EBOJFJBNNMO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = DKMPBDOFJNA.NGKDJOAJPGD;
		FFPOBENLABA = true;
		if (!NDKLOCHGGNA.gameObject.activeSelf)
		{
			_ = NPLCJMAKJDK.gameObject.activeSelf;
		}
		if (!NILJJOGEGOD.gameObject.activeSelf)
		{
			_ = JCMEPKJLOEC.gameObject.activeSelf;
		}
	}

	private void CKPHBLPHEEK(DEKMCBGGKNC CIFGCLAPDHI)
	{
		OHPNEGAIDDA();
		if (NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.PvE)
		{
			MHBNLIEEGHO((CIFGCLAPDHI == DEKMCBGGKNC.P1) ? GNFGNIFLLDD : PDDMFEBDCMP, "#a1df3d");
		}
	}

	private void JCLEKDBIEND()
	{
		BFNEEMFADMF(BPHFDKHMCAP, HLPHBIFMDFN, FPILHKCGONK.PBPEJANPNLF, OLIJEHCKAOE: false);
		BFNEEMFADMF(FJEIHNKJHGF, NONKBJGKLMB, FPILHKCGONK.PPOOFHHEHBF, OLIJEHCKAOE: true);
	}

	private void HAKDDONPOBG(Animator AJAGGLGJNBH, uint CLJKOPMDEHI, int AGOJJGPPJAH)
	{
		AJAGGLGJNBH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJAGGLGJNBH.KJKHOEOBEPE(JLDANEKNAAH: true);
		AJAGGLGJNBH.SetInteger("New Int", 1);
		Text component = AJAGGLGJNBH.transform.Find("GrpInfo/Text_Des").GetComponent<Text>();
		Image component2 = AJAGGLGJNBH.transform.Find("GrpInfo/Trans_Chr/GrpMask/Img_Chr").GetComponent<Image>();
		NFFLLALBLHM dataById = LKPKEOCIFAI.JCJCJBGHKCD.GetDataById(CLJKOPMDEHI);
		switch (AGOJJGPPJAH)
		{
		case 1:
		{
			component.text = dataById.IPDNPONJLBA.EFBNCCHMFCE;
			HDFKLJFDGLD dataById3 = LKPKEOCIFAI.DMHANJNNHHD.GetDataById(dataById.HIMDDOPPJBO);
			component2.sprite = APCFNMEIDEM.NPPBJCMDLCL(dataById3.HJANMMINPGN);
			break;
		}
		case 2:
		{
			component.text = dataById.CMAGKBNGCOA.EFBNCCHMFCE;
			HDFKLJFDGLD dataById2 = LKPKEOCIFAI.DMHANJNNHHD.GetDataById(dataById.NOHGGANLICK);
			component2.sprite = APCFNMEIDEM.NPPBJCMDLCL(dataById2.HJANMMINPGN);
			break;
		}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		NHPFLPCEEAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des_1");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		HOCFEBPOJPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Settings");
		DLGIJCBELIG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Details");
		PPFJJPODLFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Boxing");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
		ANIDFPKPKAE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnItem");
		GOBOECGMEDP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ExhaustionL");
		DIOLPHBOBNB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ExhaustionR");
		CDJGCNJHJHM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BenchPressL");
		HENGNFNHOGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BenchPressR");
		PKMEJGIKEAH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TreadmillL");
		JJDOMGHNDHK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TreadmillR");
		EHFJEJHOAMK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item1");
		DOFNGLIAFPM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item2");
		EAPMEDKONBB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnItem1");
		LICLOOONLNA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnItem2");
		ENAKONMMKFN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC");
		PFKGIMADLFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_1");
		NOPFFKHNHIF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_2");
		CCIKEOLNDCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_3");
		IBKGAJJOALH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_4");
		CGELILNHBDB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_5");
		FKHOIHHHLLH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_6");
		EAFPNILBLNK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_7");
		NFGNDDDNABN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_8");
		MKPBKMHJJCE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_9");
		JCKPKFENBHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpEffect");
		EBCBPMCKGHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpEffectItemTop");
		JNKEEFIOBFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpEffectItem");
		BKIHGLFHLPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Boxing");
		APILDAPGHBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BenchPress");
		ELKBDHEBJLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Treadmill");
		APCFHMHAEKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTimeText");
		HFNICJKPMAH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Round");
		GKEGCNDJJFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEffectL");
		PDOLIMOKOKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEffectR");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		JJGICLFADDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfo");
		HLPHBIFMDFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgressBar");
		ICPBPDLJBDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBoxing");
		MJOAAINGPBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfo_1");
		NONKBJGKLMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgressBar_1");
		FOOIMFHHEFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBoxing_1");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
		KKOMJCNOBBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Compete");
		IOBODKENMGD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRoundText");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
		GFMAALELJOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WatchBattle");
		MLENOFHAEAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PC");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpBar");
		GHAHPDCFJOK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_1");
		EEHEJMCONEK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pressed");
		OGMAMEIPADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTop");
		AHOANAEOMJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTopInfo");
		FFAPAOIEMIC = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_GrpHint");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PHJKNCJFIFM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr_1");
		AKFIEKDNEKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_ImgSuccessDot");
		DCJDOFKDHOK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgCircle1");
		KCAPBEJHGBH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgCircle2");
		AAMOMPACENC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEffectItemTop");
		HHHOGKPKHEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEffectItem");
		NPNOCAGLKLK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Boxing");
		OOGPGCBBKOL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpChargeUp");
		HMEJOHKOPKB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpInfo");
		LGDMOJMMIDF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpInfo_1");
		FDMFLEHNHNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Compete_1");
		NKPKHKCONPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WatchBattle_1");
		BPEBLCAEELJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnAction");
		FHAMJCIFOGC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PC_1");
		GAHCIDJAOLO = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_InputKeyIcon");
		AMKFPJFJEFP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar_1");
		EIJEINGACII = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar_2");
		GPIELJPNNJH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Item1");
		NDKLOCHGGNA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item2_1");
		FGOFEBLMKMC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Item2");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		JNPILGNPHGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_3");
		JEDDFDLGBLJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root_1");
		GDBJADMBPLI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root_2");
		JLNLCOGKFIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SupportIcon");
		BPBBHMGPGFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SupportIcon_1");
		BNOLIDPODPN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpEffectL");
		NFFFCMAIPIG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpEffectR");
		CPIOMENNHAD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_L");
		BPHFDKHMCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot");
		FJEIHNKJHGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot_1");
		PAMHIHJNDGC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ExhaustionL");
		CHDPEENBNBG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ExhaustionR");
		INBHNGFCFLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BenchPressL");
		LPMLPKHDJHD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BenchPressR");
		MGJHGKEIJIB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Compete");
		IPMCAKMNOII = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpBar");
		MEEAJBMECOA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpBar_1");
		OLPBIBFHCHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnAction_1");
		JCMEPKJLOEC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnItem3");
		NPLCJMAKJDK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnItem4");
		CBGMBKKFIHA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_4");
		MALLHIIOJAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_5");
		IFDBPEJFMPA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBar");
		NGJJFAAJFAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBar");
		KEACJGCHIEC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBar_1");
		HOMLCLHEIBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBar_1");
		HHLMHDHOENE = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_BarMask");
		FNGLFMMBMDD = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_BarMask_1");
		EGFMLJCFILF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des_2");
		OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
		FCPMGKMPOGL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBar_2");
		MJPNCKEIKJO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBar_3");
		KILKDCJCGOF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BgPressed");
		NEAAMNKPGNG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BgPressed_1");
		ECMHGJLPJHO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BtnItem1");
		NOFJKKDHDMB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BtnItem2");
		GAAKBLAGPPJ = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_InputKeyIcon_1");
		CNOKFBFGJMK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Time");
		GNFGNIFLLDD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Color");
		PDDMFEBDCMP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Color_1");
		EMHBFJNHNHC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgDeco");
		DABFGMJMKBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Fx");
		KABCHHFDKOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Fx_1");
		EKHGBIGJILA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Handle");
		DBJOJADEKLN = EBPOFLJGDIC.GMBACJEEACH<CanvasRenderer>("mCanvasRenderer_Light");
		OCKDOPCMLPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Perfect");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		LDILIHMMIDB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Fill");
	}

	private void JCBNNPIDCIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ELFCFDPJLAK = false;
		JEBEELOHKBC();
		DLODMMBEMDK(NGADOECMJMP: false);
		HMCAFHDHJLP();
		APILDAPGHBP.KJKHOEOBEPE(JLDANEKNAAH: false);
		AEAEMNGPIFA.text = HLMIBOBLPLD(IIAGMJPABCN.FFIJJHHEPPH);
		FFDMJGBJECG();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private static void HKNCPBLJGNM(Animator AFEGKGNJOJJ, bool JLDANEKNAAH)
	{
		if (AFEGKGNJOJJ == null)
		{
			return;
		}
		if (JLDANEKNAAH)
		{
			if (!AFEGKGNJOJJ.gameObject.activeSelf)
			{
				AFEGKGNJOJJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				AFEGKGNJOJJ.SetTrigger("FadeIn");
			}
		}
		else
		{
			AFEGKGNJOJJ.SetTrigger("FadeOut");
		}
	}

	private void CGNBIODMEJG()
	{
		OHHGOHOMNJN?.OFCHJEBIIKP();
		OHHGOHOMNJN = null;
		JPIALCPBEGK = false;
		DABFGMJMKBB.KJKHOEOBEPE(JLDANEKNAAH: false);
		KABCHHFDKOO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void MEKNDBFIEGB(GameObject PJIBLJBPEAO)
	{
		EJEECOGHCBC(CBGPHCPDNOL: false);
	}

	[CompilerGenerated]
	private void OKFHMOPMFOI(object BPHHALPPCME)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		HPCBCCOENMD();
		KIGKOPLNLKK(LAIDPMFPNHK, DEKMCBGGKNC.P2);
	}

	private void FOIEIFKAKIE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GCACBNAHMAK();
	}

	private void FDNBDGOEMLN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JCEOBCBBPOI CS_0024_003C_003E8__locals20 = new JCEOBCBBPOI();
		CS_0024_003C_003E8__locals20._003C_003E4__this = this;
		CS_0024_003C_003E8__locals20.callback = DKMPBDOFJNA.NGKDJOAJPGD as Action;
		HHDCMEGGCPN();
		APCFHMHAEKL.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
		{
			NJGALOCNJCF();
			if (EEGFGMPPFMK.JLJPLNKNJLE == HNHIDOKIEJN.Countdown2)
			{
				OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
				AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				JIFFLLAEFBH();
			}
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
		{
			HMCAFHDHJLP();
			if (EEGFGMPPFMK.JLJPLNKNJLE == HNHIDOKIEJN.Countdown2)
			{
				OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
				AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				JIFFLLAEFBH();
			}
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Punch && EEGFGMPPFMK.JLJPLNKNJLE != HNHIDOKIEJN.Countdown2)
		{
			JIFFLLAEFBH();
		}
		if (OAEENCIHHJD != null)
		{
			OAEENCIHHJD.OFCHJEBIIKP();
		}
		OAEENCIHHJD = OOAGIKOGMPB(3f, (object a) =>
		{
			CS_0024_003C_003E8__locals20._003C_003E4__this.APCFHMHAEKL.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals20._003C_003E4__this.HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (CS_0024_003C_003E8__locals20._003C_003E4__this.EEGFGMPPFMK.JLJPLNKNJLE == HNHIDOKIEJN.Countdown)
			{
				if (CS_0024_003C_003E8__locals20._003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO != ELCLECKEIGP.BBPACABGNMM.Punch)
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.KNLOEPNJDIK.Play("FadeIn", 0, 0f);
				}
				if (CS_0024_003C_003E8__locals20._003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Punch)
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.OGHMJKCHFAL();
				}
				else if (CS_0024_003C_003E8__locals20._003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.CAMBCOHGKIG();
				}
				else if (CS_0024_003C_003E8__locals20._003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.HLHLFJOMCLD();
				}
			}
			else if (CS_0024_003C_003E8__locals20._003C_003E4__this.EEGFGMPPFMK.JLJPLNKNJLE == HNHIDOKIEJN.Countdown2)
			{
				if (CS_0024_003C_003E8__locals20._003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.AMDDHEKFFAI();
				}
				else if (CS_0024_003C_003E8__locals20._003C_003E4__this.EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.MEDCFKDMGMK();
				}
			}
			CS_0024_003C_003E8__locals20.callback?.Invoke();
			CS_0024_003C_003E8__locals20._003C_003E4__this.OAEENCIHHJD = null;
		});
	}

	public void ADMKEJKPNFJ()
	{
		AEDMHKKGIPI();
		KPLMMAJCKBK();
	}

	private void OGKDCCJEDCH(float PHLIBECGKMO)
	{
		KIGAKIBLBHM();
		if (!LDFAIKECJGF)
		{
			return;
		}
		if (!LEOHCHGDEKM() || NKHNPICMDLI.JLJPLNKNJLE != HNHIDOKIEJN.Playing || NKHNPICMDLI.AMHOMPHMAMP != BCAPJEOLFPI.IHEECBDNJGF.BuildUp)
		{
			KNHOEDJLNBH();
			return;
		}
		DFEGBMGKMLP dFEGBMGKMLP = NBNIDKMHOMD.JHJBAOOLLJJ;
		if (!(BFEOLEIKPLG >= (float)dFEGBMGKMLP.CMODPPDGKLH))
		{
			float num = (float)dFEGBMGKMLP.GCKKNNBOPCO;
			BFEOLEIKPLG = Mathf.Clamp(BFEOLEIKPLG + BCIGNCLMDAG * PHLIBECGKMO + 0.5f * num * PHLIBECGKMO * PHLIBECGKMO, 0f, dFEGBMGKMLP.CMODPPDGKLH);
			BCIGNCLMDAG += num * PHLIBECGKMO;
			JMHIOLJCONB(BFEOLEIKPLG / (float)dFEGBMGKMLP.CMODPPDGKLH);
			if (BFEOLEIKPLG >= (float)dFEGBMGKMLP.CMODPPDGKLH)
			{
				EJEECOGHCBC(CBGPHCPDNOL: true);
			}
		}
	}

	private void OGLMMEGAPBD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ECGEEPCKPEC(LCCDCNHCNNE((int)DKMPBDOFJNA.NGKDJOAJPGD), FPILHKCGONK.MKIEFJDIJPH.NpcId);
	}

	private void GLKDFKMBJJJ(bool OCIDBBHAIGP)
	{
		Transform[] array = (OCIDBBHAIGP ? CCKNFPACKKC : OHCBEOPEKDG);
		if (array == null)
		{
			return;
		}
		int num = (OCIDBBHAIGP ? PIDMELBPKNJ : LPLNNEKOKPF);
		if (num < array.Length)
		{
			if (OCIDBBHAIGP)
			{
				PIDMELBPKNJ = num + 1;
			}
			else
			{
				LPLNNEKOKPF = num + 1;
			}
			BEOMOAKLENO(OCIDBBHAIGP);
		}
	}

	private void OPINJGHMPPN(int MJAGBEFIEDB, HKBLEFDAHKP.BBFMFMHNLNI OMDPMFDBGBO)
	{
		if (BJKECMOJFNB)
		{
			BJKECMOJFNB = false;
			NFDACBGIDMK = 0f;
			NKHNPICMDLI.PBPEJANPNLF.HMDIADKHCPA(LAIDPMFPNHK, MJAGBEFIEDB);
			NKHNPICMDLI.AMHOMPHMAMP = BCAPJEOLFPI.IHEECBDNJGF.QteEnding;
			HHHOGKPKHEC.KJKHOEOBEPE(JLDANEKNAAH: false);
			AAMOMPACENC.KJKHOEOBEPE(JLDANEKNAAH: true);
			switch (OMDPMFDBGBO)
			{
			case HKBLEFDAHKP.BBFMFMHNLNI.Perfect:
				OCKDOPCMLPF.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			case HKBLEFDAHKP.BBFMFMHNLNI.Good:
				MBMCIEDOFJP.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			}
			JFPDMDDKIIG.ALKPHMHCNPG(OMDPMFDBGBO);
			OOAGIKOGMPB(1.5f, (object BPHHALPPCME) =>
			{
				AAMOMPACENC.KJKHOEOBEPE(JLDANEKNAAH: false);
				NPNOCAGLKLK.SetTrigger("FadeOut");
				OCKDOPCMLPF.KJKHOEOBEPE(JLDANEKNAAH: false);
				MBMCIEDOFJP.KJKHOEOBEPE(JLDANEKNAAH: false);
			});
			OOAGIKOGMPB(2f, (object BPHHALPPCME) =>
			{
				BKIHGLFHLPC.KJKHOEOBEPE(JLDANEKNAAH: false);
			});
			CCLIJIHOJJL();
		}
	}

	private void EBOPMHIKKOK(Animator AJAGGLGJNBH, uint CLJKOPMDEHI, int AGOJJGPPJAH)
	{
		AJAGGLGJNBH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJAGGLGJNBH.KJKHOEOBEPE(JLDANEKNAAH: true);
		AJAGGLGJNBH.SetInteger("New Int", 2);
		Text component = AJAGGLGJNBH.transform.Find("GrpInfo/Text_Des").GetComponent<Text>();
		Image component2 = AJAGGLGJNBH.transform.Find("GrpInfo/Trans_Chr/GrpMask/Img_Chr").GetComponent<Image>();
		NFFLLALBLHM dataById = LKPKEOCIFAI.JCJCJBGHKCD.GetDataById(CLJKOPMDEHI);
		switch (AGOJJGPPJAH)
		{
		case 1:
		{
			component.text = dataById.CKILCBAMPDI.EFBNCCHMFCE;
			HDFKLJFDGLD dataById3 = LKPKEOCIFAI.DMHANJNNHHD.GetDataById(dataById.CAGKOOLOHCP);
			component2.sprite = APCFNMEIDEM.NPPBJCMDLCL(dataById3.HJANMMINPGN);
			break;
		}
		case 2:
		{
			component.text = dataById.LHAMEBLANIP.EFBNCCHMFCE;
			HDFKLJFDGLD dataById2 = LKPKEOCIFAI.DMHANJNNHHD.GetDataById(dataById.JFIOPENGHOC);
			component2.sprite = APCFNMEIDEM.NPPBJCMDLCL(dataById2.HJANMMINPGN);
			break;
		}
		}
	}

	private void DPGCGFDHCGB()
	{
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (NKHNPICMDLI.PBPEJANPNLF.IsCommander)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male)
			{
				LBHEJMDLBEI.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/Avatar/Avatar_Head_Player_MaleUP");
			}
			else
			{
				LBHEJMDLBEI.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/Avatar/Avatar_Head_Player_FemaleUP");
			}
		}
		else
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NKHNPICMDLI.PBPEJANPNLF.NpcSkinId);
			LBHEJMDLBEI.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById.CLPIBAHMDDP + "UP");
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NKHNPICMDLI.PPOOFHHEHBF.NpcSkinId);
		PHJKNCJFIFM.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById2.CLPIBAHMDDP + "UP");
		CPIOMENNHAD.sprite = APCFNMEIDEM.BLNEPIMBPJC(BCAPJEOLFPI.PMIMGMNDPCG);
		GHAHPDCFJOK.sprite = APCFNMEIDEM.BLNEPIMBPJC(BCAPJEOLFPI.PMIMGMNDPCG);
		JLNLCOGKFIB.KJKHOEOBEPE(JLDANEKNAAH: false);
		BPBBHMGPGFB.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			if (NKHNPICMDLI.GGLDBOPHEGO == DEKMCBGGKNC.P1)
			{
				JLNLCOGKFIB.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				BPBBHMGPGFB.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		OHPNEGAIDDA();
		HPCBCCOENMD(CPFCNFKCNOA: false);
		EMHNAMCBLBH(CPFCNFKCNOA: false);
		ADMKEJKPNFJ();
		JFPDMDDKIIG = new HKBLEFDAHKP(EBCBPMCKGHB);
		EEGFNGBFDDE = new HKBLEFDAHKP(JNKEEFIOBFH);
	}

	private void CAIJFMJFFHO(GameObject PJIBLJBPEAO)
	{
		if (PEGJJOMJPNO())
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1021116);
			if (IIAGMJPABCN.CAIJFMJFFHO())
			{
				GLKDFKMBJJJ(OCIDBBHAIGP: false);
			}
			FFDMJGBJECG();
		}
	}

	private void OPADIHHHEKF(GameObject PJIBLJBPEAO)
	{
		if (NDPJMGJFKLO && PDOHBMDKNGL && BFNMHCFDELN == APPKLJPNHMB.Show)
		{
			FPILHKCGONK?.ELFODDCPJBK();
		}
	}

	private void FHNANLIFJDM(GameObject PJIBLJBPEAO)
	{
		if (HCDPOOKDJGC())
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1021131);
			uint dCPBIECGKOB = IIAGMJPABCN.PBPEJANPNLF?.OOPCDMFNNIE ?? 0;
			AFHLKINCECO = Time.time;
			IIAGMJPABCN?.FHNANLIFJDM();
			NONNKFLAJAF(dCPBIECGKOB);
			FFDMJGBJECG();
		}
	}

	private void CAJFFDKLKAK(GameObject PJIBLJBPEAO)
	{
		if (NKHNPICMDLI.JNIAPFDBJEE != 0)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1021131);
			NKHNPICMDLI.MGKPAAIEMJG(FFPOBENLABA);
			_ = FFPOBENLABA;
			DLBDIFIOFHE();
		}
	}

	private void CJNMBHEIFED(Image KAJKLENLFIP, bool ELBILEMIGDN)
	{
		Sprite sprite = (ELBILEMIGDN ? GKBJDBAIFOF : BCFBIHFBJCD);
		if (KAJKLENLFIP != null && sprite != null)
		{
			KAJKLENLFIP.sprite = sprite;
		}
	}

	private int IMAGGJGBABN(out HKBLEFDAHKP.BBFMFMHNLNI OMDPMFDBGBO)
	{
		DFEGBMGKMLP dFEGBMGKMLP = NBNIDKMHOMD.JHJBAOOLLJJ;
		float num = Mathf.Abs(KDHBLOOPOLE - JHOGBGJEGAF);
		if (num <= (float)dFEGBMGKMLP.IHFEKFHIIBC)
		{
			OMDPMFDBGBO = HKBLEFDAHKP.BBFMFMHNLNI.Perfect;
			return (int)dFEGBMGKMLP.FBOJEELJDAI;
		}
		if (num <= (float)dFEGBMGKMLP.CDMJFOINNHF)
		{
			OMDPMFDBGBO = HKBLEFDAHKP.BBFMFMHNLNI.Good;
			return (int)dFEGBMGKMLP.IBACDOCGMDB;
		}
		OMDPMFDBGBO = HKBLEFDAHKP.BBFMFMHNLNI.Miss;
		return (int)dFEGBMGKMLP.OIGBDFEOHNF;
	}

	private void AMDDHEKFFAI()
	{
		if (FPILHKCGONK.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			MFMNMEAJJOB(DODPLBMHIMH: true);
			MGAIBKKKCBB();
		}
		PKMEJGIKEAH.interactable = true;
		JJDOMGHNDHK.interactable = true;
		DLODMMBEMDK(NGADOECMJMP: true);
		PLHEIIFAAJF();
	}

	private void FILHMLODIMA(bool OCIDBBHAIGP)
	{
		KCPJOLBMPPI();
		CGBMGEDJEOK.GIHGGCIHBLK(1021131);
		bool eLBILEMIGDN = FPILHKCGONK != null && FPILHKCGONK.FILHMLODIMA(OCIDBBHAIGP);
		CJNMBHEIFED(OCIDBBHAIGP ? KILKDCJCGOF : NEAAMNKPGNG, eLBILEMIGDN);
	}

	private void KBDHOOEENJA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Punch)
		{
			JCKLKFAPHKF(DKMPBDOFJNA);
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
		{
			LAKOCNKHLKN(DKMPBDOFJNA);
		}
	}

	private void JEBEELOHKBC()
	{
		AFHLKINCECO = Time.time - 2f;
		OJAKNJHEFBE = true;
		INBHNGFCFLA.SetBool("Bool_Guidance", value: true);
		LPMLPKHDJHD.SetBool("Bool_Guidance", value: true);
	}

	private void HLHLFJOMCLD()
	{
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
		AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
		APILDAPGHBP.KJKHOEOBEPE(JLDANEKNAAH: true);
		HFNICJKPMAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AEAEMNGPIFA.KJKHOEOBEPE(JLDANEKNAAH: true);
		HHHOGKPKHEC.KJKHOEOBEPE(JLDANEKNAAH: false);
		AAMOMPACENC.KJKHOEOBEPE(JLDANEKNAAH: false);
		IIAGMJPABCN.LLCFHNLCHIG();
		ELFCFDPJLAK = true;
		JEBEELOHKBC();
		DLODMMBEMDK(NGADOECMJMP: true);
		CDJGCNJHJHM.interactable = true;
		HENGNFNHOGL.interactable = true;
		FFDMJGBJECG();
	}

	private AJKNCHEJGEA OOAGIKOGMPB(float LDFDKFBCNIF, Action<object> JJKNCOLEFOO, object DMLAAAJAFLL = null, int HCCFOHLOPNL = 1)
	{
		AJKNCHEJGEA aJKNCHEJGEA = JMNKAHAFJKC(LDFDKFBCNIF, JJKNCOLEFOO, DMLAAAJAFLL, HCCFOHLOPNL);
		if (EEGFGMPPFMK is BCAPJEOLFPI bCAPJEOLFPI)
		{
			bCAPJEOLFPI.KOCACJJNNBF(aJKNCHEJGEA);
		}
		return aJKNCHEJGEA;
	}

	private void JFOIIMBGICE(GameObject PJIBLJBPEAO)
	{
		if (PDOHBMDKNGL && BFNMHCFDELN == APPKLJPNHMB.Show && PPFJJPODLFJ.IsInteractable() && LEOHCHGDEKM() && NKHNPICMDLI.JLJPLNKNJLE == HNHIDOKIEJN.Playing)
		{
			KENBBAJNFBE = false;
			if (IKCOALFBGKB && !LDFAIKECJGF && NKHNPICMDLI.AMHOMPHMAMP == BCAPJEOLFPI.IHEECBDNJGF.WaitingStart)
			{
				BFEOLEIKPLG = 0f;
				BCIGNCLMDAG = (float)NBNIDKMHOMD.JHJBAOOLLJJ.DDEHGIMALDN;
				JMHIOLJCONB(0f);
				EGFMLJCFILF.text = HOMJKCMHFCE.OEFJKLGKDEC(808021);
				LDFAIKECJGF = true;
				CGBMGEDJEOK.GIHGGCIHBLK(1021124);
				EMHBFJNHNHC.KJKHOEOBEPE(JLDANEKNAAH: true);
				NKHNPICMDLI.GCAHMOBAGGC();
			}
		}
	}

	private void HBGLMKGKALG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((DKMPBDOFJNA.NGKDJOAJPGD as PunchCharacter).ActiveLocation == DEKMCBGGKNC.P1)
		{
			HPCBCCOENMD();
		}
		else
		{
			EMHNAMCBLBH();
		}
		if (LAIDPMFPNHK >= 3 && BJNFEMLDDHJ == DEKMCBGGKNC.P2)
		{
			NKHNPICMDLI.BFAOGNLPNCA();
		}
		else if (BJNFEMLDDHJ == DEKMCBGGKNC.P1)
		{
			KIGKOPLNLKK(LAIDPMFPNHK, DEKMCBGGKNC.P2);
		}
		else
		{
			KIGKOPLNLKK(LAIDPMFPNHK + 1, DEKMCBGGKNC.P1);
		}
	}

	private void FFFCNDOPKNG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = NKHNPICMDLI.AFJDPFENFPL().FMMLFNHBKOF(LAIDPMFPNHK);
		FFPOBENLABA = false;
		IPNEMCPLJBP = num;
		NKHNPICMDLI.OJBJKIHEPMP(num);
	}

	private void FJKBFKJBKLH()
	{
		ButtonEventTriggerListener.GMBACJEEACH(HOCFEBPOJPG).onClick = ANMKCGKAPGF;
		ButtonEventTriggerListener.GMBACJEEACH(DLGIJCBELIG).onClick = OEOPMDLNFED;
		DLGIJCBELIG.transform.parent.KJKHOEOBEPE(EEGFGMPPFMK != null && EEGFGMPPFMK.GGPKDNJFKHM == IHGPNMHCOND.Spectate && EEGFGMPPFMK.NCOMDIFMKLO != ELCLECKEIGP.BBPACABGNMM.Bench);
		LHFKKDBMEEA();
		FCKNLCAGMPF();
		JBJMKOCIDNJ();
	}

	private void GEKBKBDLNLD()
	{
		uint num = FPILHKCGONK.CCAFIHOBBKD;
		if (num != DGHFJMHGKOI)
		{
			DGHFJMHGKOI = num;
			LDDINHMOGCC(GHILBJHCCJN, num);
			MGAIBKKKCBB();
		}
		uint num2 = FPILHKCGONK.DKPDHOGOAGN;
		if (num2 != PMONOJHOKCA)
		{
			PMONOJHOKCA = num2;
			LDDINHMOGCC(JFNKOFIGLAA, num2);
			MGAIBKKKCBB();
		}
	}

	private void CAMBCOHGKIG()
	{
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
		AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (FPILHKCGONK.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			MFMNMEAJJOB(DODPLBMHIMH: true);
			MGAIBKKKCBB();
		}
		PKMEJGIKEAH.interactable = true;
		JJDOMGHNDHK.interactable = true;
		NDPJMGJFKLO = true;
		FPILHKCGONK.LLCFHNLCHIG();
		DLODMMBEMDK(NGADOECMJMP: true);
		PLHEIIFAAJF();
	}

	private static string HLMIBOBLPLD(float GOOLHNKABCB)
	{
		return TimeSpan.FromSeconds(Mathf.CeilToInt(GOOLHNKABCB)).ToString("mm\\:ss");
	}

	private bool LEOHCHGDEKM()
	{
		if (NKHNPICMDLI != null && NKHNPICMDLI.GGPKDNJFKHM == IHGPNMHCOND.PvE)
		{
			return NKHNPICMDLI.KBEBIGDGHIL;
		}
		return false;
	}

	private void MGAIBKKKCBB()
	{
		APEEIIPCKNL(ALPDAOOMOEN, FPILHKCGONK.CCAFIHOBBKD != 0);
		APEEIIPCKNL(IDPBKODAIOF, FPILHKCGONK.DKPDHOGOAGN != 0);
	}

	private void PLHEIIFAAJF()
	{
		if (FPILHKCGONK != null && !(FPILHKCGONK.PBPEJANPNLF == null) && !(FPILHKCGONK.PPOOFHHEHBF == null))
		{
			ALECGJNLLNK.text = ((int)FPILHKCGONK.PBPEJANPNLF.Distance).ToString();
			MIFDJNKHAEC.text = ((int)FPILHKCGONK.PPOOFHHEHBF.Distance).ToString();
		}
	}

	private void JBJMKOCIDNJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GOBOECGMEDP).onClick = MHGIPCADLMD;
		ButtonEventTriggerListener.GMBACJEEACH(DIOLPHBOBNB).onClick = CAIJFMJFFHO;
		ButtonEventTriggerListener.GMBACJEEACH(CDJGCNJHJHM).onClick = FHNANLIFJDM;
		ButtonEventTriggerListener.GMBACJEEACH(HENGNFNHOGL).onClick = FOOKKMHOLDA;
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			Button button = GOBOECGMEDP.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon");
			PAJHHBEOKAA pAJHHBEOKAA = new PAJHHBEOKAA(button.transform);
			pAJHHBEOKAA.NHAONKJBFNO("Q");
			pAJHHBEOKAA.INGPHANAFGI(JMIBAFKJDJF: false);
			button.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			Button button2 = DIOLPHBOBNB.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon");
			PAJHHBEOKAA pAJHHBEOKAA2 = new PAJHHBEOKAA(button2.transform);
			pAJHHBEOKAA2.NHAONKJBFNO("E");
			pAJHHBEOKAA2.INGPHANAFGI(JMIBAFKJDJF: false);
			button2.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			Button button3 = CDJGCNJHJHM.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon");
			PAJHHBEOKAA pAJHHBEOKAA3 = new PAJHHBEOKAA(button3.transform);
			pAJHHBEOKAA3.NHAONKJBFNO("A");
			pAJHHBEOKAA3.INGPHANAFGI(JMIBAFKJDJF: false);
			button3.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			Button button4 = HENGNFNHOGL.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon");
			PAJHHBEOKAA pAJHHBEOKAA4 = new PAJHHBEOKAA(button4.transform);
			pAJHHBEOKAA4.NHAONKJBFNO("D");
			pAJHHBEOKAA4.INGPHANAFGI(JMIBAFKJDJF: false);
			button4.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void EMHNAMCBLBH(bool CPFCNFKCNOA = true)
	{
		MIFDJNKHAEC.text = (NKHNPICMDLI.PPOOFHHEHBF.CMJGPFOLJMO + NKHNPICMDLI.PPOOFHHEHBF.JCKKPBJEJBF).ToString();
		LGDMOJMMIDF.SetTrigger("New Trigger");
	}

	public void DLBDIFIOFHE()
	{
		KKOMJCNOBBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		GFMAALELJOD.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (NPNBJPBLIIN())
		{
			NILJJOGEGOD.KJKHOEOBEPE(JLDANEKNAAH: true);
			JCMEPKJLOEC.KJKHOEOBEPE(JLDANEKNAAH: true);
			NDKLOCHGGNA.KJKHOEOBEPE(JLDANEKNAAH: false);
			NPLCJMAKJDK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			NILJJOGEGOD.KJKHOEOBEPE(JLDANEKNAAH: false);
			JCMEPKJLOEC.KJKHOEOBEPE(JLDANEKNAAH: false);
			NDKLOCHGGNA.KJKHOEOBEPE(JLDANEKNAAH: true);
			NPLCJMAKJDK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		PHFCKFEONJG.text = NKHNPICMDLI.JNIAPFDBJEE.ToString();
		CBGMBKKFIHA.text = NKHNPICMDLI.JNIAPFDBJEE.ToString();
		JNPILGNPHGO.text = NKHNPICMDLI.ILOLEHDCOJK.ToString();
		MALLHIIOJAO.text = NKHNPICMDLI.ILOLEHDCOJK.ToString();
		bool flag = NKHNPICMDLI.JNIAPFDBJEE != 0;
		bool flag2 = NKHNPICMDLI.ILOLEHDCOJK != 0;
		bool interactable = !NKHNPICMDLI.DDENOLMEKLB & flag;
		bool interactable2 = !NKHNPICMDLI.DDENOLMEKLB & flag2;
		NILJJOGEGOD.interactable = interactable;
		JCMEPKJLOEC.interactable = interactable;
		NDKLOCHGGNA.interactable = interactable2;
		NPLCJMAKJDK.interactable = interactable2;
		GPIELJPNNJH.SetBool("Bool", !flag);
		ECMHGJLPJHO.SetBool("Bool", !flag);
		FGOFEBLMKMC.SetBool("Bool", !flag2);
		NOFJKKDHDMB.SetBool("Bool", !flag2);
	}

	private void FCKKDGFCPKB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ALAGACKPOGN CS_0024_003C_003E8__locals9 = new ALAGACKPOGN();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.message = DKMPBDOFJNA;
		PunchCharacter punchCharacter = CS_0024_003C_003E8__locals9.message.NGKDJOAJPGD as PunchCharacter;
		float lDFDKFBCNIF = NKHNPICMDLI.BOPNKMOJOOE(punchCharacter.ActiveLocation);
		if (!NDKLOCHGGNA.gameObject.activeSelf)
		{
			_ = NPLCJMAKJDK.gameObject.activeSelf;
		}
		if (!NILJJOGEGOD.gameObject.activeSelf)
		{
			_ = JCMEPKJLOEC.gameObject.activeSelf;
		}
		CS_0024_003C_003E8__locals9.shouldBlockUI = NKHNPICMDLI.GGPKDNJFKHM != IHGPNMHCOND.Spectate;
		if (CS_0024_003C_003E8__locals9.shouldBlockUI)
		{
			DLODMMBEMDK(NGADOECMJMP: false);
		}
		OOAGIKOGMPB(lDFDKFBCNIF, (object o) =>
		{
			if (CS_0024_003C_003E8__locals9.shouldBlockUI)
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			}
			CS_0024_003C_003E8__locals9._003C_003E4__this.HBGLMKGKALG(CS_0024_003C_003E8__locals9.message);
		});
	}

	private void NJGALOCNJCF()
	{
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		ELKBDHEBJLD.KJKHOEOBEPE(JLDANEKNAAH: true);
		AEAEMNGPIFA.KJKHOEOBEPE(JLDANEKNAAH: true);
		AEAEMNGPIFA.text = HLMIBOBLPLD((FPILHKCGONK.JLJPLNKNJLE == HNHIDOKIEJN.Countdown2) ? FPILHKCGONK.FFIJJHHEPPH : ((float)NBNIDKMHOMD.JHJBAOOLLJJ.GDHNFJIHAHA));
		bool flag = FPILHKCGONK.GGPKDNJFKHM == IHGPNMHCOND.Spectate;
		FDMFLEHNHNK.KJKHOEOBEPE(!flag);
		NKPKHKCONPB.KJKHOEOBEPE(flag);
		if (flag)
		{
			bool flag2 = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile;
			BPEBLCAEELJ.KJKHOEOBEPE(flag2);
			FHAMJCIFOGC.KJKHOEOBEPE(!flag2);
			GCACBNAHMAK();
			GEKBKBDLNLD();
			MFMNMEAJJOB(DODPLBMHIMH: false);
		}
		PKMEJGIKEAH.interactable = false;
		JJDOMGHNDHK.interactable = false;
		bool jLDANEKNAAH = FPILHKCGONK.GGPKDNJFKHM == IHGPNMHCOND.Spectate;
		HLPHBIFMDFN.KJKHOEOBEPE(jLDANEKNAAH);
		NONKBJGKLMB.KJKHOEOBEPE(jLDANEKNAAH);
		NLCHLLAEOPM = false;
		HEIONNKAHAD.KJKHOEOBEPE(JLDANEKNAAH: false);
		BLNOOHKGOAA.KJKHOEOBEPE(JLDANEKNAAH: false);
		FOMNLKEIHMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		OPCENPHOHEE.KJKHOEOBEPE(JLDANEKNAAH: false);
		JKILEIHAMDN();
		JCLEKDBIEND();
		EKKDOACHKII();
		PLHEIIFAAJF();
		APIHEPFHOPB = -1;
		DKBPNFOEBMK = -1;
		OHPNEGAIDDA();
	}

	private void HHDCMEGGCPN()
	{
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		GKEGCNDJJFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		PDOLIMOKOKO.KJKHOEOBEPE(JLDANEKNAAH: false);
		FFAPAOIEMIC.KJKHOEOBEPE(JLDANEKNAAH: false);
		BKIHGLFHLPC.KJKHOEOBEPE(JLDANEKNAAH: false);
		APILDAPGHBP.KJKHOEOBEPE(JLDANEKNAAH: false);
		ELKBDHEBJLD.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void OHPNEGAIDDA()
	{
		if (EEGFGMPPFMK.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			MHBNLIEEGHO(GNFGNIFLLDD, "#FF3F9F");
			MHBNLIEEGHO(PDDMFEBDCMP, "#5538FF");
		}
		else
		{
			MHBNLIEEGHO(GNFGNIFLLDD, "#efefef");
			MHBNLIEEGHO(PDDMFEBDCMP, "#efefef");
		}
	}

	private void NNCEHFFBJEO(bool CKMMLNCLOAL, bool EMBENFKKNNI, bool FDAGGONEDLC)
	{
		KALEJJNKCNK CS_0024_003C_003E8__locals17 = new KALEJJNKCNK();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.leftActive = CKMMLNCLOAL;
		CS_0024_003C_003E8__locals17.rightActive = EMBENFKKNNI;
		if (CS_0024_003C_003E8__locals17.leftActive && !GOBOECGMEDP.gameObject.activeSelf)
		{
			HINCKGDMOJA(OCIDBBHAIGP: true);
		}
		if (CS_0024_003C_003E8__locals17.rightActive && !DIOLPHBOBNB.gameObject.activeSelf)
		{
			HINCKGDMOJA(OCIDBBHAIGP: false);
		}
		if (CS_0024_003C_003E8__locals17.leftActive)
		{
			GOBOECGMEDP.gameObject.KJKHOEOBEPE(CS_0024_003C_003E8__locals17.leftActive);
		}
		else
		{
			OOAGIKOGMPB(0.5f, (object o) =>
			{
				if (!CS_0024_003C_003E8__locals17._003C_003E4__this.LMANIEKAEKC() || CS_0024_003C_003E8__locals17._003C_003E4__this.IIAGMJPABCN.IPGKPECGDBN.CFIILEICLIP != BenchCharacter.MABLODDFJLD.Left)
				{
					CS_0024_003C_003E8__locals17._003C_003E4__this.GOBOECGMEDP.gameObject.KJKHOEOBEPE(CS_0024_003C_003E8__locals17.leftActive);
				}
			});
		}
		if (CS_0024_003C_003E8__locals17.rightActive)
		{
			DIOLPHBOBNB.gameObject.KJKHOEOBEPE(CS_0024_003C_003E8__locals17.rightActive);
		}
		else
		{
			OOAGIKOGMPB(0.5f, (object o) =>
			{
				if (!CS_0024_003C_003E8__locals17._003C_003E4__this.LMANIEKAEKC() || CS_0024_003C_003E8__locals17._003C_003E4__this.IIAGMJPABCN.IPGKPECGDBN.CFIILEICLIP != BenchCharacter.MABLODDFJLD.Right)
				{
					CS_0024_003C_003E8__locals17._003C_003E4__this.DIOLPHBOBNB.gameObject.KJKHOEOBEPE(CS_0024_003C_003E8__locals17.rightActive);
				}
			});
		}
		GOBOECGMEDP.interactable = FDAGGONEDLC;
		DIOLPHBOBNB.interactable = FDAGGONEDLC;
		BEOMOAKLENO(OCIDBBHAIGP: true);
		BEOMOAKLENO(OCIDBBHAIGP: false);
	}

	private void LAKOCNKHLKN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		EBOPMHIKKOK(LCCDCNHCNNE(num), FPILHKCGONK.MKIEFJDIJPH.NpcId, num);
	}

	private void FIPEGPGBEBC()
	{
		if (FPILHKCGONK.GGPKDNJFKHM == IHGPNMHCOND.PvE)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male)
			{
				LBHEJMDLBEI.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/Avatar/Avatar_Head_Player_MaleUP");
			}
			else
			{
				LBHEJMDLBEI.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/Avatar/Avatar_Head_Player_FemaleUP");
			}
		}
		else
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(FPILHKCGONK.PBPEJANPNLF.NpcSkinId);
			LBHEJMDLBEI.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById.CLPIBAHMDDP + "UP");
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(FPILHKCGONK.PPOOFHHEHBF.NpcSkinId);
		PHJKNCJFIFM.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById2.CLPIBAHMDDP + "UP");
		PLHEIIFAAJF();
	}

	private void IHMGDLNEPCB(Animator LFKPJDLJIGN, TreadmillCharacter KNKKOKLLMCC, ref int EANPLLMNBEE)
	{
		if (LFKPJDLJIGN == null || KNKKOKLLMCC == null || KNKKOKLLMCC.ConfigData == null)
		{
			return;
		}
		bool flag = KNKKOKLLMCC.Energy <= (float)KNKKOKLLMCC.ConfigData.BHFJGPDFBLG;
		if (EANPLLMNBEE < 0)
		{
			EANPLLMNBEE = ((!flag) ? 1 : 2);
			LFKPJDLJIGN.SetInteger("Switch", EANPLLMNBEE);
			return;
		}
		bool flag2 = EANPLLMNBEE == 2 || EANPLLMNBEE == 3;
		if (flag != flag2)
		{
			EANPLLMNBEE = (flag ? 3 : 4);
			LFKPJDLJIGN.SetInteger("Switch", EANPLLMNBEE);
		}
	}

	[CompilerGenerated]
	private void NHPOFBAHBKM(object BPHHALPPCME)
	{
		NPNOCAGLKLK.SetTrigger("FadeIn");
		NPNOCAGLKLK.SetBool("Bool", value: true);
	}

	private void LHFKKDBMEEA()
	{
		ButtonEventTriggerListener.GMBACJEEACH(PPFJJPODLFJ).onClick = MMLAAMPAPPI;
		ButtonEventTriggerListener.GMBACJEEACH(PPFJJPODLFJ).onDown = JFOIIMBGICE;
		ButtonEventTriggerListener.GMBACJEEACH(PPFJJPODLFJ).onUp = MEKNDBFIEGB;
		ButtonEventTriggerListener.GMBACJEEACH(NILJJOGEGOD).onClick = CAJFFDKLKAK;
		ButtonEventTriggerListener.GMBACJEEACH(NDKLOCHGGNA).onClick = HHENICIFBKD;
		ButtonEventTriggerListener.GMBACJEEACH(JCMEPKJLOEC).onClick = CAJFFDKLKAK;
		ButtonEventTriggerListener.GMBACJEEACH(NPLCJMAKJDK).onClick = HHENICIFBKD;
		if (FINKHLOPAKI == null)
		{
			FINKHLOPAKI = MLLNNPOCEDM.GetComponent<UIKeyboardEventMono>();
		}
		bool flag = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile;
		if (!flag)
		{
			Button button = PPFJJPODLFJ.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("Btn_InputKeyIcon_PC");
			PAJHHBEOKAA pAJHHBEOKAA = new PAJHHBEOKAA(button.transform);
			pAJHHBEOKAA.NHAONKJBFNO("Space");
			pAJHHBEOKAA.INGPHANAFGI(JMIBAFKJDJF: false);
			button.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			Button button2 = JCMEPKJLOEC.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC");
			PAJHHBEOKAA pAJHHBEOKAA2 = new PAJHHBEOKAA(button2.transform);
			pAJHHBEOKAA2.NHAONKJBFNO("Space");
			pAJHHBEOKAA2.INGPHANAFGI(JMIBAFKJDJF: false);
			button2.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			Button button3 = NPLCJMAKJDK.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC");
			PAJHHBEOKAA pAJHHBEOKAA3 = new PAJHHBEOKAA(button3.transform);
			pAJHHBEOKAA3.NHAONKJBFNO("Space");
			pAJHHBEOKAA3.INGPHANAFGI(JMIBAFKJDJF: false);
			button3.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		OLPBIBFHCHB.KJKHOEOBEPE(flag);
		MLENOFHAEAG.KJKHOEOBEPE(!flag);
	}

	private void DMOPAGDJIBN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		HAKDDONPOBG(LCCDCNHCNNE(num), FPILHKCGONK.MKIEFJDIJPH.NpcId, num);
	}

	private bool PEGJJOMJPNO()
	{
		if (BJBBGFLPBMI())
		{
			return IIAGMJPABCN.DHFBAPLFJBF();
		}
		return false;
	}

	private void FOOKKMHOLDA(GameObject PJIBLJBPEAO)
	{
		if (HCDPOOKDJGC())
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1021131);
			uint dCPBIECGKOB = IIAGMJPABCN.PBPEJANPNLF?.OOPCDMFNNIE ?? 0;
			AFHLKINCECO = Time.time;
			IIAGMJPABCN?.FOOKKMHOLDA();
			NONNKFLAJAF(dCPBIECGKOB);
			FFDMJGBJECG();
		}
	}

	private void EJKOIGKMJGD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NJGALOCNJCF();
		ELKBDHEBJLD.KJKHOEOBEPE(JLDANEKNAAH: false);
		EKKDOACHKII();
	}

	private void ANMKCGKAPGF(GameObject PJIBLJBPEAO)
	{
		if (EEGFGMPPFMK != null && EEGFGMPPFMK.JLJPLNKNJLE == HNHIDOKIEJN.Playing)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymPauseDialog);
		}
	}

	private void CDPDKGIIOJJ(GameObject PJIBLJBPEAO)
	{
		if (NDPJMGJFKLO && PDOHBMDKNGL && BFNMHCFDELN == APPKLJPNHMB.Show && PKMEJGIKEAH.IsInteractable())
		{
			FILHMLODIMA(OCIDBBHAIGP: true);
		}
	}
}
