using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IHEBBMBIAEA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum MFBIJIOMOML
	{
		Stage1,
		Stage1To2,
		Stage2,
		Stage2To3,
		Stage3,
		Stage3To4,
		Stage4,
		Stage4To5,
		Stage5
	}

	[CompilerGenerated]
	private sealed class CLLJILGHOFK
	{
		public IHEBBMBIAEA _003C_003E4__this;

		public float contentOffsetX;

		public List<Animator> targetAnimators;

		internal void NALKHLJBFHM(object go)
		{
			FLDPHCBCHLC.DHBIHLDFOFM(_003C_003E4__this.LMENDEHAAFE.content.GetComponent<RectTransform>(), contentOffsetX, 0.75f);
		}

		public CLLJILGHOFK()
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

		internal void EIOJELBCMCB(object go)
		{
			_003C_003E4__this.PAFEGIPLCBN.blocksRaycasts = true;
			foreach (Animator item in targetAnimators)
			{
				_003C_003E4__this.JEKLMLHJLOH(item);
			}
		}
	}

	[CompilerGenerated]
	private sealed class KDIHCLMFDIP
	{
		public OIJFLKHENML itemData1;

		public OIJFLKHENML itemData2;

		internal void POGAGIEMDCD(GameObject go)
		{
			NLMJDPDDGON.JLKLAKGIIAK(itemData2, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}

		internal void EKGCBPJABAF(GameObject go)
		{
			NLMJDPDDGON.JLKLAKGIIAK(itemData1, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}

		public KDIHCLMFDIP()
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
	private sealed class KLKAEMCKOEG
	{
		public OIJFLKHENML itemData1;

		public OIJFLKHENML itemData2;

		public KLKAEMCKOEG()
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

		internal void GKKCDAKIPDL(GameObject go)
		{
			NLMJDPDDGON.JLKLAKGIIAK(itemData2, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}

		internal void JBCGJBAANBL(GameObject go)
		{
			NLMJDPDDGON.JLKLAKGIIAK(itemData1, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	[CompilerGenerated]
	private sealed class EAMEBNNMOIL
	{
		public long openTime;

		public long closeTime;

		public EAMEBNNMOIL()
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

		internal void GEAHOBCONJJ(GameObject go)
		{
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num < openTime)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750070));
				return;
			}
			if (num >= closeTime)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750071));
				return;
			}
			OIGDPENIAMH.ADLLLHMNCIH("{0}_Anniversary2nd_AnniversaryThemeId1FirstClick");
			EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10704L);
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KNEMMMIOCAB);
		}
	}

	[CompilerGenerated]
	private sealed class HEPODFCJCKP
	{
		public IHEBBMBIAEA _003C_003E4__this;

		public long openTime;

		public long closeTime;

		public HEPODFCJCKP()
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

		internal void FABFFDMNLND(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10709u, openTime, closeTime, "{0}_Anniversary2nd_AnniversaryChrFirstClick");
		}
	}

	[CompilerGenerated]
	private sealed class MKHPOAPFOFK
	{
		public IHEBBMBIAEA _003C_003E4__this;

		public long openTime;

		public long closeTime;

		public MKHPOAPFOFK()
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

		internal void PLFNBNJEBPI(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10702u, openTime, closeTime, "{0}_Anniversary2nd_AnniversarySign1FirstClick");
		}
	}

	[CompilerGenerated]
	private sealed class CPOJBOHGKLF
	{
		public IHEBBMBIAEA _003C_003E4__this;

		public long openTime;

		public long closeTime;

		internal void BMBLPCOAMPD(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10706u, openTime, closeTime, "{0}_Anniversary2nd_AnniversarySign2FirstClick");
		}

		public CPOJBOHGKLF()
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
	private sealed class DFMDADJPANJ
	{
		public IHEBBMBIAEA _003C_003E4__this;

		public long openTime;

		public long closeTime;

		internal void PMNBCHOFOPK(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10710u, openTime, closeTime, "{0}_Anniversary2nd_AnniversarySkinFirstClick");
		}

		public DFMDADJPANJ()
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
	private sealed class JHDCBAJLENP
	{
		public IHEBBMBIAEA _003C_003E4__this;

		public long openTime;

		public long closeTime;

		public JHDCBAJLENP()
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

		internal void FMLIFEDHLFJ(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10711u, openTime, closeTime, "{0}_Anniversary2nd_AnniversaryGachaFirstClick");
		}
	}

	[CompilerGenerated]
	private sealed class HBENMHBMABH
	{
		public IHEBBMBIAEA _003C_003E4__this;

		public long openTime;

		public long closeTime;

		internal void LAKGOOAHFPL(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10713u, openTime, closeTime, "{0}_Anniversary2nd_AnniversaryGiftFirstClick");
		}

		public HBENMHBMABH()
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
	private sealed class NFOIHEGEAFK
	{
		public IHEBBMBIAEA _003C_003E4__this;

		public long openTime;

		public long closeTime;

		public NFOIHEGEAFK()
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

		internal void CMNNONIAGOF(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10703u, openTime, closeTime, "{0}_Anniversary2nd_AnniversaryDelaySignFirstClick");
		}
	}

	[CompilerGenerated]
	private sealed class NAFBGOKHNPC
	{
		public IHEBBMBIAEA _003C_003E4__this;

		public long openTime;

		public long closeTime;

		internal void CAEMNJICMDD(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10707u, openTime, closeTime, "{0}_Anniversary2nd_AnniversaryAcGachaFirstClick");
		}

		public NAFBGOKHNPC()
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
	private sealed class CLCGFENOJDA
	{
		public long openTime;

		public IHEBBMBIAEA _003C_003E4__this;

		public CLCGFENOJDA()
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

		internal void JEBJPLDDJIG(GameObject go)
		{
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < openTime)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750070));
				return;
			}
			string platformUrl = ClientConfig.GetPlatformUrl("review_web_url");
			if (platformUrl == null)
			{
				LoggerHelper.Info("周年回顾的url为空！将尝试重新获取url");
				ClientConfig.TryRequireOssResUrl();
				return;
			}
			OIGDPENIAMH.ADLLLHMNCIH("{0}_Anniversary2nd_AnniversaryAnniversaryReviewFirstClick");
			platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
			if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
			{
				HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
			}
			HNPDKPBBNJF.BOCNBCKMHOI(_003C_003E4__this.APBMNDJADMK, ECACABAAFDJ: false);
		}
	}

	[CompilerGenerated]
	private sealed class GGOPGDNKOGB
	{
		public IHEBBMBIAEA _003C_003E4__this;

		public long openTime;

		public long closeTime;

		internal void COPPBKLGGNE(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10708u, openTime, closeTime, string.Empty);
		}

		public GGOPGDNKOGB()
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
	private sealed class LAAHOAKGLFL
	{
		public IONLBPFBHCB act1;

		public IONLBPFBHCB act3;

		public EDMDMPHADHM anniversaryCfg;

		internal void KECPMMKMFKJ(GameObject go)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num < act1.PJGLDKEOBNI)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750070));
			}
			else if (num >= act3.DPNEGCDHJHI)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750071));
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)anniversaryCfg.KNEMMMIOCAB);
			}
		}

		public LAAHOAKGLFL()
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

	private List<uint> LAECBFFJPCB;

	private RectTransform[] ECONHHCAADL;

	private Animator[] NJGODCCABCI;

	private AJKNCHEJGEA EFAIGMCHBIF;

	private AJKNCHEJGEA LFJCBEKKDGD;

	private RectTransform[] ABGLHKBAILG;

	private uint HMLCNEAJDIL;

	private bool[] LKKJGLEIGMJ = new bool[5] { false, true, true, true, true };

	private bool[] DNCEFCPMDJO = new bool[5] { true, true, true, false, false };

	private uint[] FIEGGFLKDLM = new uint[5] { 750004u, 750067u, 750068u, 750004u, 750004u };

	private List<uint> JMJMBJLAECI = new List<uint>();

	private int[] ABOFCFKKPLA = new int[4]
	{
		Animator.StringToHash("1_Stage1to2"),
		Animator.StringToHash("3_Stage2to3"),
		Animator.StringToHash("5_Stage3to4"),
		Animator.StringToHash("7_Stage4to5")
	};

	private uint MLOOHIMPENJ;

	private uint KOAJJBPJFHN;

	private bool AGAGNBILOHN;

	private bool MKIHFCAHHIM;

	private uint LKJNOHAIHCN;

	private bool GDDOOGEMAML;

	private bool NDGADHNCFDH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private RectTransform DBLPGCHHCGH;

	private ScrollRect LMENDEHAAFE;

	private RectTransform BPHOHGJFFDP;

	private Text CFKJOIANIGK;

	private Text GFOAODLOEFN;

	private Text MIPKLGDIPKH;

	private Text JPBMFGEAMGP;

	private Text EPCMCNEONAM;

	private Component LMPODLLMGGE;

	private RectTransform EIEFMOBPBKI;

	private RectTransform NGJNPDJDPHB;

	private Text DAMDHICLCPB;

	private Animator FJKMHMBCLKK;

	private GFButton ODMKPACJOOF;

	private RectTransform OOMAFCBPIMO;

	private GFButton NCMKLJEBKHL;

	private RectTransform JEANPEKGEHE;

	private RectTransform LOMNDOGDNPI;

	private GFButton PHHOOMCFILL;

	private Button NEBDCLCDNGD;

	private RectTransform FHFNFDEHAFG;

	private GFButton EEHBHJBMIFD;

	private GFButton GGPKONCPDPA;

	private GFButton APGILCCMHOE;

	private Text BDMOONJHGLO;

	private RectTransform MIJEGKPIOBK;

	private Text MHPCNJPLELB;

	private Text EJLPBKFODNH;

	private RectTransform KCILPHNJDNG;

	private Text DDDNAFJOACF;

	private Text HLLGKKKIACO;

	private GFButton GBLNENDJJMM;

	private GFButton HACJHOFGBCN;

	private RectTransform FANIEPEECDF;

	private Text DOAFKGCMOIP;

	private Text JDKPNCCIACM;

	private GFButton HFLEEGINKEA;

	private Text DCGGFHMEECK;

	private Text HCBJHLDHPKK;

	private RectTransform JNKJEMLOGIJ;

	private Animator FMJKICAOABM;

	private Animator MHGNDEEPNOD;

	private GFButton EFHIKPBGMBH;

	private Text LBNGFKEOAEB;

	private Text BLDKINLIOOF;

	private RectTransform PKGPHHIGOBI;

	private Text FCLEHNNJKBK;

	private Text HKFLMOFDFCG;

	private RectTransform HFHOMLJFBOC;

	private GFButton LJAKHEOKJEF;

	private GFButton CIEDMCHDBFN;

	private Text PHJDLOPLJHB;

	private Text CMEGHCLKDPA;

	private RectTransform PODCNCJENDH;

	private GFButton KKONCCHEDLO;

	private RectTransform AINONHKKCHO;

	private Animator FDAMKEGJKFN;

	private Animator DKHEHBCOINM;

	private Animator PHGNCFIBNIA;

	private Animator OGIJJHPOGNO;

	private Animator LJJDOBGMPLA;

	private GFButton KOCHONJJFPL;

	private RectTransform BJCGNJMIAIE;

	private Text NPCIGHMFIBA;

	private Text EODBAJDNLEM;

	private Animator MLPOLPEFNGP;

	private GFButton LBEMLMCNEHC;

	private RectTransform OJHKLEMNIHC;

	private Text CBFFEEDOGJC;

	private Text AOGFODGBBBO;

	private Animator DOFJFEOHNID;

	private Animator LEKEMBBACLM;

	private Text JEBEDKKHFLI;

	private Text HEBPFHDNLEJ;

	private RectTransform KFFHBIKGEID;

	private GFButton AOAMOBFHIBH;

	private RectTransform LHFGCONLPNM;

	private GFButton AHBOPKJDIEK;

	private RectTransform NKIPNGIMNAI;

	private RectTransform ENBLCMDFKPD;

	private RectTransform APBMNDJADMK;

	private GFButton LOMGBCPBHJO;

	private Animator DDJJFNODHFI;

	private GFButton KKOKMDAEDGL;

	private Text CKPBNPJLBOG;

	private Text PLENIOIPAMH;

	private RectTransform CNJCMPOMEFC;

	private Text MCOIAFCHGGI;

	private RectTransform FGCCFFDBBJN;

	private RectTransform AFPADBOAHAO;

	private RectTransform LAAFPKIIJNJ;

	private RectTransform GHELCFBJOLL;

	private RectTransform FDKKNBJMHKG;

	private CanvasGroup PAFEGIPLCBN;

	private RectTransform LHCHMIEBCOK;

	private Animator JJJNHCBCKDM;

	private RectTransform PFNGPLADBLO;

	private RectTransform MAKCMMFHBON;

	private Animator HGCGALODBDP;

	private Text FFDGFHNMNIL;

	private Text PHEKMAKLCBG;

	private RectTransform IOKELHEMMNP;

	private GFButton MIDMMDNFMJN;

	private GFButton JHMNOABMMIF;

	private uint IBAEECGFABM;

	private uint NHDGNJKJFPC;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		OIGDPENIAMH.HKCHOIEFKMC(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	private void GFDDOEBKINI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NDGADHNCFDH = true;
		if (GDDOOGEMAML)
		{
			GNOJGKBAPPN();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(107L);
		JPBMFGEAMGP.text = OOIIANCJLMP((uint)dataById.ACFFDNHHDGH);
		EPCMCNEONAM.text = OOIIANCJLMP((uint)dataById.EIDLLAIHCCC);
		LMENDEHAAFE.content.anchoredPosition = Vector2.zero;
		LMENDEHAAFE.onValueChanged.AddListener(PINGMKMJHLE);
		ECIGPHDPBCN();
	}

	[CompilerGenerated]
	private void KGGDPBEIBMO()
	{
		HDEOFONAJPE(GAIJJOPAMIO: false);
		uint bBADBPKMNDA = BOFAFLDDIEA();
		uint pAPNJOHELJJ = Singleton<OCBCFICHHNP>.Instance.GBJDEAKKHOL(bBADBPKMNDA);
		NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(bBADBPKMNDA, pAPNJOHELJJ);
		if (nPAFHONJKKP != null)
		{
			PDOCNHDPILG.DBMKKEFBMDF(nPAFHONJKKP.DGHIOOJCBNJ.EFBNCCHMFCE);
		}
	}

	private void LJIOAHNHKGM()
	{
		NAFBGOKHNPC CS_0024_003C_003E8__locals11 = new NAFBGOKHNPC();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		OIGDPENIAMH.INDFLIBKFDM(10707u, out CS_0024_003C_003E8__locals11.openTime, out CS_0024_003C_003E8__locals11.closeTime);
		JEBEDKKHFLI.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.openTime);
		HEBPFHDNLEJ.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(KFFHBIKGEID, OIGDPENIAMH.GJHNCHELCEF());
		MHCKECCEIAH.DCCGIKDBLPO(AOAMOBFHIBH).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.PNODDPLHCIC(10707u, CS_0024_003C_003E8__locals11.openTime, CS_0024_003C_003E8__locals11.closeTime, "{0}_Anniversary2nd_AnniversaryAcGachaFirstClick");
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10707L);
		uint bBADBPKMNDA = dataById.IMBDBDFDNLH;
		if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(bBADBPKMNDA) || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals11.openTime)
		{
			LEKEMBBACLM.SetInteger("Lock", 0);
		}
		else
		{
			LEKEMBBACLM.SetInteger("Lock", 2);
		}
		LDDFJLGJEOP(LEKEMBBACLM, CS_0024_003C_003E8__locals11.closeTime, KFFHBIKGEID, AOAMOBFHIBH, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals11.openTime && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH));
	}

	private void NBKJLKNBMFH()
	{
		uint oMBILOIJOBB = BOFAFLDDIEA();
		HNPDKPBBNJF.BOCNBCKMHOI(EIEFMOBPBKI, Singleton<OCBCFICHHNP>.Instance.PPMGLENPLHL(oMBILOIJOBB));
		HNPDKPBBNJF.BOCNBCKMHOI(JEANPEKGEHE, Singleton<OCBCFICHHNP>.Instance.OHBOILPDENG(oMBILOIJOBB));
	}

	private void BEBNOIIDPLE()
	{
		if (ABGLHKBAILG == null)
		{
			ABGLHKBAILG = new RectTransform[15]
			{
				EIEFMOBPBKI, JEANPEKGEHE, MIJEGKPIOBK, KCILPHNJDNG, JNKJEMLOGIJ, PKGPHHIGOBI, HFHOMLJFBOC, PODCNCJENDH, AINONHKKCHO, BJCGNJMIAIE,
				OJHKLEMNIHC, KFFHBIKGEID, APBMNDJADMK, CNJCMPOMEFC, FANIEPEECDF
			};
		}
		bool flag = false;
		bool flag2 = false;
		RectTransform[] aBGLHKBAILG = ABGLHKBAILG;
		foreach (RectTransform pMIPONOIJKN in aBGLHKBAILG)
		{
			flag2 = flag2 || FFOFDAJMKEA(pMIPONOIJKN);
			flag = flag || ECFHPCFJMGF(pMIPONOIJKN);
		}
		BPHOHGJFFDP.KJKHOEOBEPE(LMENDEHAAFE.horizontalNormalizedPosition < 0.98f && !flag2);
		NKIPNGIMNAI.KJKHOEOBEPE(flag);
		ENBLCMDFKPD.KJKHOEOBEPE(flag2);
	}

	private void DFCJHJDFFKC()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		OIGDPENIAMH.INDFLIBKFDM(10706u, out var OCFEEOEPOME, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(MHGNDEEPNOD, HAKHMKADMOO, JNKJEMLOGIJ, HFLEEGINKEA);
		}
		if (IBAEECGFABM < OCFEEOEPOME && num >= OCFEEOEPOME)
		{
			MHGNDEEPNOD.SetInteger("Lock", 1);
		}
	}

	private void COKCHFFIBHE(GameObject PJIBLJBPEAO)
	{
		if (!float.IsFinite(null))
		{
			throw new ArithmeticException();
		}
		/*Error near IL_0002: Unknown opcode: 0xC8*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		LGBNJHKHIJO();
		MEDFHKJBFDK();
		EFHLLNFGOJN();
	}

	[CompilerGenerated]
	private void IAENDHJMAMO(object NAPOICNDPCB)
	{
		BEBNOIIDPLE();
	}

	private void KDGIAPJPILI()
	{
		HDEOFONAJPE(GAIJJOPAMIO: false, KHFCBHOHLFO: false);
	}

	private void EOCLLONACAJ()
	{
		OIGDPENIAMH.INDFLIBKFDM(10714u, out var OCFEEOEPOME, out var _);
		if (IBAEECGFABM < OCFEEOEPOME && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= OCFEEOEPOME)
		{
			HGCGALODBDP.SetBool("Lock", value: false);
		}
		HNPDKPBBNJF.BOCNBCKMHOI(APBMNDJADMK, OIGDPENIAMH.ECHMCOFPAID());
	}

	private void LGBNJHKHIJO()
	{
		JMEKHJALDBL();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num == HMLCNEAJDIL)
		{
			return;
		}
		if (HMLCNEAJDIL == 0)
		{
			HMLCNEAJDIL = num;
			return;
		}
		BOFAFLDDIEA();
		bool flag = false;
		if (JMJMBJLAECI != null)
		{
			for (int i = 0; i < JMJMBJLAECI.Count; i++)
			{
				if (HMLCNEAJDIL < JMJMBJLAECI.get_Item(i) && num >= JMJMBJLAECI.get_Item(i))
				{
					flag = true;
				}
			}
		}
		HMLCNEAJDIL = num;
		if (flag)
		{
			HDEOFONAJPE();
			LoggerHelper.Info("cake anniversary auto refresh");
		}
	}

	private void ICMHALDMLIN()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		OIGDPENIAMH.INDFLIBKFDM(10702u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(DKHEHBCOINM, HAKHMKADMOO, KCILPHNJDNG, GBLNENDJJMM);
		}
	}

	private void CEOMNLAMHCO()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(AINONHKKCHO, OIGDPENIAMH.NKMLNKNHCPP());
		MHCKECCEIAH.DCCGIKDBLPO(KKONCCHEDLO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			PNODDPLHCIC(10712u, 0L, 0L, "{0}_Anniversary2nd_AnniversaryFirstPayFirstClick");
		};
	}

	[CompilerGenerated]
	private void BJLEGOFFLPA(GameObject PJIBLJBPEAO)
	{
		PNODDPLHCIC(10712u, 0L, 0L, "{0}_Anniversary2nd_AnniversaryFirstPayFirstClick");
	}

	protected override void FALCDMCOLAO()
	{
		KGMGGAKIALP();
		base.FALCDMCOLAO();
		OIGDPENIAMH.HKCHOIEFKMC(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		LMENDEHAAFE.onValueChanged.RemoveListener(PINGMKMJHLE);
		EFAIGMCHBIF?.OFCHJEBIIKP();
		LFJCBEKKDGD?.OFCHJEBIIKP();
	}

	private void HDEOFONAJPE(bool GAIJJOPAMIO = true, bool KHFCBHOHLFO = true)
	{
		LKJDMDFOAOA();
		GEDHGGEIFDB(KHFCBHOHLFO);
		KGJEJMJCACO(GAIJJOPAMIO);
		NBKJLKNBMFH();
	}

	[CompilerGenerated]
	private void FKFAHJMFBFN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private static string OOIIANCJLMP(uint DJBGJECPPLA)
	{
		return DKPKAKAEJLO.EEOAMDDGONL(DJBGJECPPLA).ToString("yyyy.MM.dd");
	}

	private void FGOGFOHAHFL()
	{
		LAAHOAKGLFL CS_0024_003C_003E8__locals13 = new LAAHOAKGLFL();
		CS_0024_003C_003E8__locals13.anniversaryCfg = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10705L);
		CS_0024_003C_003E8__locals13.act1 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(CS_0024_003C_003E8__locals13.anniversaryCfg.KIGFCKJIJIA[0]);
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(CS_0024_003C_003E8__locals13.anniversaryCfg.KIGFCKJIJIA[1]);
		CS_0024_003C_003E8__locals13.act3 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(CS_0024_003C_003E8__locals13.anniversaryCfg.KIGFCKJIJIA[2]);
		DDJJFNODHFI.SetBool("Finish", value: false);
		CKPBNPJLBOG.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals13.act1.PJGLDKEOBNI);
		PLENIOIPAMH.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals13.act3.DPNEGCDHJHI);
		LIDFCMFNGJA(CS_0024_003C_003E8__locals13.act1, dataById, CS_0024_003C_003E8__locals13.act3, CDHBKBHMLFN: false);
		MHCKECCEIAH.DCCGIKDBLPO(KKOKMDAEDGL).onClick = (GameObject go) =>
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num < CS_0024_003C_003E8__locals13.act1.PJGLDKEOBNI)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750070));
			}
			else if (num >= CS_0024_003C_003E8__locals13.act3.DPNEGCDHJHI)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750071));
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)CS_0024_003C_003E8__locals13.anniversaryCfg.KNEMMMIOCAB);
			}
		};
	}

	private void PDKAJFMIBLO()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(108L);
		_ = dataById.OLFFCCHBKAN;
		long num2 = dataById.JIPCEGJDGIF;
		if (IBAEECGFABM < num2 && num >= num2)
		{
			LDDFJLGJEOP(LJJDOBGMPLA, num2, PKGPHHIGOBI, EFHIKPBGMBH);
		}
	}

	private void JIAAHFGJPKO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HDEOFONAJPE();
		uint bBADBPKMNDA = BOFAFLDDIEA();
		uint pAPNJOHELJJ = Singleton<OCBCFICHHNP>.Instance.GBJDEAKKHOL(bBADBPKMNDA);
		NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(bBADBPKMNDA, pAPNJOHELJJ);
		if (nPAFHONJKKP != null)
		{
			PDOCNHDPILG.DBMKKEFBMDF(nPAFHONJKKP.DGHIOOJCBNJ.EFBNCCHMFCE);
		}
		MKIHFCAHHIM = true;
		LKJNOHAIHCN = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		PAFEGIPLCBN.blocksRaycasts = false;
	}

	private void KJLCOHBFNCH(GameObject PJIBLJBPEAO)
	{
		uint num = BOFAFLDDIEA();
		uint num2 = Singleton<OCBCFICHHNP>.Instance.GBJDEAKKHOL(num);
		if (num2 - 2 > 1)
		{
			return;
		}
		uint pAPNJOHELJJ = num2 - 1;
		uint pAPNJOHELJJ2 = num2 + 1;
		NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(num, pAPNJOHELJJ);
		NPAFHONJKKP nPAFHONJKKP2 = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(num, pAPNJOHELJJ2);
		if (nPAFHONJKKP == null || nPAFHONJKKP2 == null)
		{
			LoggerHelper.Error($"cur stage {num2} miss prev or next stage!");
			return;
		}
		uint num3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num3 < nPAFHONJKKP.EIDLLAIHCCC)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(nPAFHONJKKP2.GKPCJGDOJNN.EFBNCCHMFCE, NJLJGIPKOMP.GALPPFGJDPA(nPAFHONJKKP.EIDLLAIHCCC - num3)));
		}
		else
		{
			Singleton<OCBCFICHHNP>.Instance.ADJNJIHACEE(num, pAPNJOHELJJ2);
		}
	}

	private void EFHLLNFGOJN()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (NHDGNJKJFPC == 0)
		{
			NHDGNJKJFPC = num;
		}
		else
		{
			if (NHDGNJKJFPC == num)
			{
				return;
			}
			EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10705L);
			IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById.KIGFCKJIJIA[0]);
			IONLBPFBHCB dataById3 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById.KIGFCKJIJIA[1]);
			IONLBPFBHCB dataById4 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById.KIGFCKJIJIA[2]);
			long[] array = new long[4] { dataById2.PJGLDKEOBNI, dataById3.PJGLDKEOBNI, dataById4.PJGLDKEOBNI, dataById4.DPNEGCDHJHI };
			for (int i = 0; i < array.Length; i++)
			{
				if (NHDGNJKJFPC < array[i] && num >= array[i])
				{
					LIDFCMFNGJA(dataById2, dataById3, dataById4, CDHBKBHMLFN: true);
				}
			}
			NHDGNJKJFPC = num;
		}
	}

	private void KGJEJMJCACO(bool EOFGADOGOIJ)
	{
		uint bBADBPKMNDA = BOFAFLDDIEA();
		uint num = Singleton<OCBCFICHHNP>.Instance.GBJDEAKKHOL(bBADBPKMNDA);
		if (num == 0 || num > 5)
		{
			LoggerHelper.Error($"cur cake stage {num} invalid!!");
			return;
		}
		if (Singleton<OCBCFICHHNP>.Instance.LPPPICEANJO(bBADBPKMNDA))
		{
			if (EOFGADOGOIJ)
			{
				FJKMHMBCLKK.SetInteger("Lock", 1);
			}
			else
			{
				FJKMHMBCLKK.SetInteger("Lock", 0);
			}
			FJKMHMBCLKK.SetBool("Claim", value: true);
		}
		else
		{
			uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(bBADBPKMNDA, 3u);
			FJKMHMBCLKK.SetInteger("Lock", (num2 < nPAFHONJKKP.EIDLLAIHCCC) ? 2 : (EOFGADOGOIJ ? 1 : 0));
		}
		MHCKECCEIAH.DCCGIKDBLPO(ODMKPACJOOF).onClick = DEFIBEBCEDL;
	}

	private void FNLALCFBBPN()
	{
		HBENMHBMABH CS_0024_003C_003E8__locals9 = new HBENMHBMABH();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10713L);
		KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(dataById.IMBDBDFDNLH);
		CS_0024_003C_003E8__locals9.openTime = dataById2.MNHAHNPNCGH;
		CS_0024_003C_003E8__locals9.closeTime = dataById2.DPNEGCDHJHI;
		PHJDLOPLJHB.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.openTime);
		CMEGHCLKDPA.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(PODCNCJENDH, OIGDPENIAMH.HOEAHAOHELA());
		MHCKECCEIAH.DCCGIKDBLPO(CIEDMCHDBFN).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.PNODDPLHCIC(10713u, CS_0024_003C_003E8__locals9.openTime, CS_0024_003C_003E8__locals9.closeTime, "{0}_Anniversary2nd_AnniversaryGiftFirstClick");
		};
		LDDFJLGJEOP(OGIJJHPOGNO, CS_0024_003C_003E8__locals9.closeTime, PODCNCJENDH, CIEDMCHDBFN);
	}

	private void GLCJEBECJKN()
	{
		MKHPOAPFOFK CS_0024_003C_003E8__locals10 = new MKHPOAPFOFK();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		OIGDPENIAMH.INDFLIBKFDM(10702u, out CS_0024_003C_003E8__locals10.openTime, out CS_0024_003C_003E8__locals10.closeTime);
		DDDNAFJOACF.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.openTime);
		HLLGKKKIACO.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(KCILPHNJDNG, OIGDPENIAMH.DCPKIJPJKAD());
		MHCKECCEIAH.DCCGIKDBLPO(GBLNENDJJMM).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.PNODDPLHCIC(10702u, CS_0024_003C_003E8__locals10.openTime, CS_0024_003C_003E8__locals10.closeTime, "{0}_Anniversary2nd_AnniversarySign1FirstClick");
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10702L);
		LDDFJLGJEOP(DKHEHBCOINM, CS_0024_003C_003E8__locals10.closeTime, KCILPHNJDNG, GBLNENDJJMM, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals10.openTime && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH));
	}

	private void CGHCIMIIGKM()
	{
		NFOIHEGEAFK CS_0024_003C_003E8__locals11 = new NFOIHEGEAFK();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		OIGDPENIAMH.INDFLIBKFDM(10703u, out CS_0024_003C_003E8__locals11.openTime, out CS_0024_003C_003E8__locals11.closeTime);
		NPCIGHMFIBA.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.openTime);
		EODBAJDNLEM.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(BJCGNJMIAIE, OIGDPENIAMH.CGAKFKOBAMN());
		MHCKECCEIAH.DCCGIKDBLPO(KOCHONJJFPL).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.PNODDPLHCIC(10703u, CS_0024_003C_003E8__locals11.openTime, CS_0024_003C_003E8__locals11.closeTime, "{0}_Anniversary2nd_AnniversaryDelaySignFirstClick");
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10703L);
		bool flag = Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		LDDFJLGJEOP(MLPOLPEFNGP, CS_0024_003C_003E8__locals11.closeTime, BJCGNJMIAIE, KOCHONJJFPL, num >= CS_0024_003C_003E8__locals11.openTime && !flag);
		if (num < CS_0024_003C_003E8__locals11.openTime)
		{
			MLPOLPEFNGP.SetInteger("Lock", 2);
		}
		else
		{
			MLPOLPEFNGP.SetInteger("Lock", 0);
		}
		if (flag)
		{
			if (Singleton<LFKMGDBADNM>.Instance.KKEACBCCELD(dataById.IMBDBDFDNLH))
			{
				MLPOLPEFNGP.SetBool("Claim", value: true);
			}
			else
			{
				MLPOLPEFNGP.SetBool("Claim", value: false);
			}
		}
	}

	private void PNODDPLHCIC(uint NFDEICABPIG, long OCFEEOEPOME, long HAKHMKADMOO, string DAGKDNMBOKK)
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(NFDEICABPIG);
		uint bBADBPKMNDA = dataById.IMBDBDFDNLH;
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < OCFEEOEPOME)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750070));
			return;
		}
		if (HAKHMKADMOO != 0L && num >= HAKHMKADMOO)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750071));
			return;
		}
		if (dataById.PAPJDGEPNMB == 1 && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(bBADBPKMNDA))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750071));
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KNEMMMIOCAB);
		if (DAGKDNMBOKK != null && DAGKDNMBOKK != string.Empty)
		{
			OIGDPENIAMH.ADLLLHMNCIH(DAGKDNMBOKK);
		}
	}

	private void FEFOPEFIOBD()
	{
		CLLJILGHOFK CS_0024_003C_003E8__locals13 = new CLLJILGHOFK();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		if (ECONHHCAADL == null)
		{
			ECONHHCAADL = new RectTransform[4] { AFPADBOAHAO, IOKELHEMMNP, FGCCFFDBBJN, GHELCFBJOLL };
			NJGODCCABCI = new Animator[4] { FJKMHMBCLKK, MLPOLPEFNGP, DDJJFNODHFI, MHGNDEEPNOD };
			LAECBFFJPCB = new List<uint>(ECONHHCAADL.Length);
			EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10701L);
			NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(dataById.IMBDBDFDNLH, 5u);
			LAECBFFJPCB.Add((uint)nPAFHONJKKP.ACFFDNHHDGH);
			EDMDMPHADHM dataById2 = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10703L);
			IONLBPFBHCB dataById3 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById2.IMBDBDFDNLH);
			LAECBFFJPCB.Add((uint)dataById3.PJGLDKEOBNI);
			EDMDMPHADHM dataById4 = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10705L);
			IONLBPFBHCB dataById5 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById4.KIGFCKJIJIA[0]);
			LAECBFFJPCB.Add((uint)dataById5.PJGLDKEOBNI);
			EDMDMPHADHM dataById6 = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10706L);
			IONLBPFBHCB dataById7 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById6.IMBDBDFDNLH);
			LAECBFFJPCB.Add((uint)dataById7.PJGLDKEOBNI);
		}
		uint num = OIGDPENIAMH.BNDALANPANC();
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		PAFEGIPLCBN.blocksRaycasts = true;
		CS_0024_003C_003E8__locals13.targetAnimators = new List<Animator>();
		CS_0024_003C_003E8__locals13.contentOffsetX = 0f;
		for (int i = 0; i < LAECBFFJPCB.Count; i++)
		{
			if (num < LAECBFFJPCB.get_Item(i) && num2 >= LAECBFFJPCB.get_Item(i))
			{
				if (CS_0024_003C_003E8__locals13.targetAnimators.Count == 0)
				{
					Vector2 vector = LMENDEHAAFE.viewport.InverseTransformPoint(ECONHHCAADL[i].position);
					CS_0024_003C_003E8__locals13.contentOffsetX = LMENDEHAAFE.content.anchoredPosition.x - vector.x;
				}
				CS_0024_003C_003E8__locals13.targetAnimators.Add(NJGODCCABCI[i]);
			}
		}
		if (CS_0024_003C_003E8__locals13.targetAnimators.Count > 0)
		{
			PAFEGIPLCBN.blocksRaycasts = false;
			foreach (Animator item in CS_0024_003C_003E8__locals13.targetAnimators)
			{
				JJGLJGFBMAC(item);
			}
			EFAIGMCHBIF?.OFCHJEBIIKP();
			EFAIGMCHBIF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object go) =>
			{
				FLDPHCBCHLC.DHBIHLDFOFM(CS_0024_003C_003E8__locals13._003C_003E4__this.LMENDEHAAFE.content.GetComponent<RectTransform>(), CS_0024_003C_003E8__locals13.contentOffsetX, 0.75f);
			});
			LFJCBEKKDGD?.OFCHJEBIIKP();
			LFJCBEKKDGD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object go) =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.PAFEGIPLCBN.blocksRaycasts = true;
				foreach (Animator item2 in CS_0024_003C_003E8__locals13.targetAnimators)
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.JEKLMLHJLOH(item2);
				}
			});
		}
		OIGDPENIAMH.HKCHOIEFKMC(num2);
	}

	private void MDHLBODANBL()
	{
		HEPODFCJCKP CS_0024_003C_003E8__locals10 = new HEPODFCJCKP();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		OIGDPENIAMH.INDFLIBKFDM(10709u, out CS_0024_003C_003E8__locals10.openTime, out CS_0024_003C_003E8__locals10.closeTime);
		DOAFKGCMOIP.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.openTime);
		JDKPNCCIACM.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(FANIEPEECDF, OIGDPENIAMH.ACKKFCHAOJC());
		MHCKECCEIAH.DCCGIKDBLPO(HACJHOFGBCN).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.PNODDPLHCIC(10709u, CS_0024_003C_003E8__locals10.openTime, CS_0024_003C_003E8__locals10.closeTime, "{0}_Anniversary2nd_AnniversaryChrFirstClick");
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10709L);
		LDDFJLGJEOP(FMJKICAOABM, CS_0024_003C_003E8__locals10.closeTime, FANIEPEECDF, HACJHOFGBCN, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals10.openTime && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH));
	}

	private void IPHGBFHJKMG()
	{
		GGOPGDNKOGB CS_0024_003C_003E8__locals10 = new GGOPGDNKOGB();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		OIGDPENIAMH.INDFLIBKFDM(10708u, out CS_0024_003C_003E8__locals10.openTime, out CS_0024_003C_003E8__locals10.closeTime);
		CBFFEEDOGJC.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.openTime);
		AOGFODGBBBO.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(OJHKLEMNIHC, OIGDPENIAMH.GCDAPINEFLN());
		MHCKECCEIAH.DCCGIKDBLPO(LBEMLMCNEHC).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.PNODDPLHCIC(10708u, CS_0024_003C_003E8__locals10.openTime, CS_0024_003C_003E8__locals10.closeTime, string.Empty);
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10708L);
		bool flag = Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH);
		LDDFJLGJEOP(DOFJFEOHNID, CS_0024_003C_003E8__locals10.closeTime, OJHKLEMNIHC, LBEMLMCNEHC, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals10.openTime && !flag);
		if (flag)
		{
			if (Singleton<MLNAEGGEIGI>.Instance.KKEACBCCELD(dataById.IMBDBDFDNLH))
			{
				DOFJFEOHNID.SetBool("Claim", value: true);
			}
			else
			{
				DOFJFEOHNID.SetBool("Claim", value: false);
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void KGMGGAKIALP()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(42001u, JIAAHFGJPKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42002u, GFDDOEBKINI);
	}

	public IHEBBMBIAEA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void BINEJBMJCJG()
	{
		JHDCBAJLENP CS_0024_003C_003E8__locals9 = new JHDCBAJLENP();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10711L);
		_ = dataById.IMBDBDFDNLH;
		PPFOGGEBJNC dataById2 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(dataById.IMBDBDFDNLH);
		CS_0024_003C_003E8__locals9.openTime = dataById2.ACFFDNHHDGH;
		CS_0024_003C_003E8__locals9.closeTime = dataById2.GINCOJIAGKC;
		FCLEHNNJKBK.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.openTime);
		HKFLMOFDFCG.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(HFHOMLJFBOC, OIGDPENIAMH.NJBOAEMCFAO());
		MHCKECCEIAH.DCCGIKDBLPO(LJAKHEOKJEF).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.PNODDPLHCIC(10711u, CS_0024_003C_003E8__locals9.openTime, CS_0024_003C_003E8__locals9.closeTime, "{0}_Anniversary2nd_AnniversaryGachaFirstClick");
		};
		LDDFJLGJEOP(PHGNCFIBNIA, CS_0024_003C_003E8__locals9.closeTime, HFHOMLJFBOC, LJAKHEOKJEF);
	}

	private void GBDHDIGALJM()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(LHFGCONLPNM, OIGDPENIAMH.DLNHJDMLMDK());
		MHCKECCEIAH.DCCGIKDBLPO(AHBOPKJDIEK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OIGDPENIAMH.IHMFABCLMMA(!OIGDPENIAMH.DLNHJDMLMDK());
			HNPDKPBBNJF.BOCNBCKMHOI(LHFGCONLPNM, OIGDPENIAMH.DLNHJDMLMDK());
			PGCDLFJOLEL.JLMFMPLFJFL("DailyAnniversary", (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		};
		BEBNOIIDPLE();
		FEFOPEFIOBD();
	}

	private void ILIAFGBJKCO()
	{
		DFMDADJPANJ CS_0024_003C_003E8__locals9 = new DFMDADJPANJ();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(108L);
		CS_0024_003C_003E8__locals9.openTime = dataById.OLFFCCHBKAN;
		CS_0024_003C_003E8__locals9.closeTime = dataById.JIPCEGJDGIF;
		LBNGFKEOAEB.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.openTime);
		BLDKINLIOOF.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(PKGPHHIGOBI, OIGDPENIAMH.KCMJJLLADOJ());
		MHCKECCEIAH.DCCGIKDBLPO(EFHIKPBGMBH).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.PNODDPLHCIC(10710u, CS_0024_003C_003E8__locals9.openTime, CS_0024_003C_003E8__locals9.closeTime, "{0}_Anniversary2nd_AnniversarySkinFirstClick");
		};
		LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10710L);
		LDDFJLGJEOP(LJJDOBGMPLA, CS_0024_003C_003E8__locals9.closeTime, PKGPHHIGOBI, EFHIKPBGMBH);
	}

	private void ECIGPHDPBCN()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(42001u, JIAAHFGJPKO);
		Singleton<MessageSystemEx>.Instance.AddListener(42002u, GFDDOEBKINI);
		uint num = BOFAFLDDIEA();
		Singleton<OCBCFICHHNP>.Instance.GBJDEAKKHOL(num);
		JMJMBJLAECI = new List<uint>();
		INOIJJGCJOI dataById = LKPKEOCIFAI.BPIIDDJNMMF.GetDataById(num);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			NPAFHONJKKP dataById2 = LKPKEOCIFAI.IIIOBKMOLBK.GetDataById(dataById.BJHIGAPDGBP[i]);
			JMJMBJLAECI.Add((uint)dataById2.EIDLLAIHCCC);
		}
		MHCKECCEIAH.DCCGIKDBLPO(NEBDCLCDNGD).onClick = COKCHFFIBHE;
		NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(num, 5u);
		if (nPAFHONJKKP == null)
		{
			return;
		}
		KDIHCLMFDIP CS_0024_003C_003E8__locals6 = new KDIHCLMFDIP();
		CS_0024_003C_003E8__locals6.itemData1 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(nPAFHONJKKP.CGNEGFGMPNK);
		if (CS_0024_003C_003E8__locals6.itemData1 != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(MIDMMDNFMJN).onClick = (GameObject go) =>
			{
				NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals6.itemData1, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
			};
		}
		CS_0024_003C_003E8__locals6.itemData2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(nPAFHONJKKP.KEBOIADMGDG);
		if (CS_0024_003C_003E8__locals6.itemData2 != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(JHMNOABMMIF).onClick = (GameObject go) =>
			{
				NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals6.itemData2, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
			};
		}
	}

	private void PINGMKMJHLE(Vector2 OPADFCOKLIM)
	{
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object NAPOICNDPCB) =>
		{
			BEBNOIIDPLE();
		});
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		KDGIAPJPILI();
		BFINHOJDDMN();
		FGOGFOHAHFL();
		GBDHDIGALJM();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void JEKLMLHJLOH(Animator ACCGGGPIHAM)
	{
		if (!(ACCGGGPIHAM == null))
		{
			if (ACCGGGPIHAM == DDJJFNODHFI)
			{
				ACCGGGPIHAM.SetInteger("State", 1);
			}
			else
			{
				ACCGGGPIHAM.SetInteger("Lock", 1);
			}
		}
	}

	[CompilerGenerated]
	private void JAFDIHIPJMO()
	{
		GDDOOGEMAML = true;
		if (NDGADHNCFDH)
		{
			GNOJGKBAPPN();
		}
	}

	private void MDHDCHECCPG()
	{
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(107L);
		if (dataById != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.JIPCEGJDGIF)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAnniversary2ndWelfarePanel);
		}
	}

	private void AIEOBKDKPJB()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		OIGDPENIAMH.INDFLIBKFDM(10703u, out var OCFEEOEPOME, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(MLPOLPEFNGP, HAKHMKADMOO, BJCGNJMIAIE, KOCHONJJFPL);
		}
		if (IBAEECGFABM < OCFEEOEPOME && num >= OCFEEOEPOME)
		{
			MLPOLPEFNGP.SetInteger("Lock", 1);
		}
	}

	[CompilerGenerated]
	private void HCGFPAKEKOJ(GameObject PJIBLJBPEAO)
	{
		OIGDPENIAMH.IHMFABCLMMA(!OIGDPENIAMH.DLNHJDMLMDK());
		HNPDKPBBNJF.BOCNBCKMHOI(LHFGCONLPNM, OIGDPENIAMH.DLNHJDMLMDK());
		PGCDLFJOLEL.JLMFMPLFJFL("DailyAnniversary", (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	private void LKJDMDFOAOA()
	{
		uint num = BOFAFLDDIEA();
		uint num2 = Singleton<OCBCFICHHNP>.Instance.GBJDEAKKHOL(num);
		if (num2 == 0)
		{
			LoggerHelper.Error($"cur cake stage {num2} invalid!!");
			return;
		}
		NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(num, num2);
		if (nPAFHONJKKP == null)
		{
			LoggerHelper.Error($"cur cake stage {num2} invalid!");
			return;
		}
		HNPDKPBBNJF.BOCNBCKMHOI(LHCHMIEBCOK, DNCEFCPMDJO[num2 - 1]);
		if (num2 - 1 <= 2)
		{
			uint pAPNJOHELJJ = num2 + 1;
			NPAFHONJKKP nPAFHONJKKP2 = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(num, pAPNJOHELJJ);
			CFKJOIANIGK.text = OOIIANCJLMP((uint)nPAFHONJKKP2.ACFFDNHHDGH);
			GFOAODLOEFN.text = OOIIANCJLMP((uint)nPAFHONJKKP.EIDLLAIHCCC);
		}
		NPAFHONJKKP nPAFHONJKKP3 = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(num, 5u);
		if (nPAFHONJKKP3 == null)
		{
			LoggerHelper.Error($"cake act {num} miss draw reward stage!");
		}
		else
		{
			MIPKLGDIPKH.text = OOIIANCJLMP((uint)nPAFHONJKKP3.ACFFDNHHDGH);
		}
	}

	private void NABACAGKPHK()
	{
		CPOJBOHGKLF CS_0024_003C_003E8__locals11 = new CPOJBOHGKLF();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		OIGDPENIAMH.INDFLIBKFDM(10706u, out CS_0024_003C_003E8__locals11.openTime, out CS_0024_003C_003E8__locals11.closeTime);
		DCGGFHMEECK.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.openTime);
		HCBJHLDHPKK.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(JNKJEMLOGIJ, OIGDPENIAMH.CPOFDNCJKNJ());
		MHCKECCEIAH.DCCGIKDBLPO(HFLEEGINKEA).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.PNODDPLHCIC(10706u, CS_0024_003C_003E8__locals11.openTime, CS_0024_003C_003E8__locals11.closeTime, "{0}_Anniversary2nd_AnniversarySign2FirstClick");
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10706L);
		uint bBADBPKMNDA = dataById.IMBDBDFDNLH;
		if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(bBADBPKMNDA) || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals11.openTime)
		{
			MHGNDEEPNOD.SetInteger("Lock", 0);
		}
		else
		{
			MHGNDEEPNOD.SetInteger("Lock", 2);
		}
		LDDFJLGJEOP(MHGNDEEPNOD, CS_0024_003C_003E8__locals11.closeTime, JNKJEMLOGIJ, HFLEEGINKEA, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals11.openTime && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH));
	}

	private void AOINAAOFKPD()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		OIGDPENIAMH.INDFLIBKFDM(10707u, out var OCFEEOEPOME, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(LEKEMBBACLM, HAKHMKADMOO, KFFHBIKGEID, AOAMOBFHIBH);
		}
		if (IBAEECGFABM < OCFEEOEPOME && num >= OCFEEOEPOME)
		{
			LEKEMBBACLM.SetInteger("Lock", 1);
		}
	}

	private void DEFIBEBCEDL(GameObject PJIBLJBPEAO)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num == KOAJJBPJFHN || AGAGNBILOHN)
		{
			return;
		}
		KOAJJBPJFHN = num;
		uint num2 = BOFAFLDDIEA();
		NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(num2, 3u);
		NPAFHONJKKP nPAFHONJKKP2 = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(num2, 5u);
		if (nPAFHONJKKP == null || nPAFHONJKKP2 == null)
		{
			LoggerHelper.Error("miss stage 3 or 5 config!");
			return;
		}
		if (num < nPAFHONJKKP.EIDLLAIHCCC)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(nPAFHONJKKP2.GKPCJGDOJNN.EFBNCCHMFCE, NJLJGIPKOMP.GALPPFGJDPA(nPAFHONJKKP.EIDLLAIHCCC - num)));
			return;
		}
		if (Singleton<OCBCFICHHNP>.Instance.LPPPICEANJO(num2))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750072));
			return;
		}
		AGAGNBILOHN = true;
		Singleton<OCBCFICHHNP>.Instance.DOEEDPEBBEK(num2, 5u);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary2ndRewardDialog, new GKAPCAGJFMJ
		{
			GABHIJJKEOE = () =>
			{
				GDDOOGEMAML = true;
				if (NDGADHNCFDH)
				{
					GNOJGKBAPPN();
				}
			}
		});
	}

	private void BNLBBLFPHLD(GameObject PJIBLJBPEAO)
	{
		uint num = BOFAFLDDIEA();
		POMOKNGKBID lCHDHKPOFMB = new POMOKNGKBID
		{
			FCMKJABEDAA = Singleton<OCBCFICHHNP>.Instance.MCJEPPJMPPA(num),
			JDOAEINPJFL = num,
			OAGOCGIFFLP = 0u,
			OALOOBLNCEH = false
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary2ndWelfareDialog, lCHDHKPOFMB);
	}

	private void LIDFCMFNGJA(IONLBPFBHCB NOCOCKPEDIG, IONLBPFBHCB JMDMLEIFEEI, IONLBPFBHCB GGPAOBLADFB, bool CDHBKBHMLFN)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		KKOKMDAEDGL.interactable = true;
		if (num >= GGPAOBLADFB.DPNEGCDHJHI)
		{
			KKOKMDAEDGL.interactable = false;
			DDJJFNODHFI.SetBool("Finish", value: true);
			DDJJFNODHFI.SetInteger("State", 5);
			MCOIAFCHGGI.text = HOMJKCMHFCE.OEFJKLGKDEC(750041);
			HNPDKPBBNJF.BOCNBCKMHOI(MAKCMMFHBON, ECACABAAFDJ: false);
		}
		else if (num >= GGPAOBLADFB.PJGLDKEOBNI)
		{
			DDJJFNODHFI.SetInteger("State", 4);
			MCOIAFCHGGI.text = HOMJKCMHFCE.OEFJKLGKDEC(750040);
		}
		else if (num >= JMDMLEIFEEI.PJGLDKEOBNI)
		{
			DDJJFNODHFI.SetInteger("State", 3);
			MCOIAFCHGGI.text = HOMJKCMHFCE.OEFJKLGKDEC(750039);
		}
		else if (num >= NOCOCKPEDIG.PJGLDKEOBNI)
		{
			if (CDHBKBHMLFN)
			{
				DDJJFNODHFI.SetInteger("State", 1);
			}
			else
			{
				DDJJFNODHFI.SetInteger("State", 2);
			}
			MCOIAFCHGGI.text = HOMJKCMHFCE.OEFJKLGKDEC(750038);
		}
		else
		{
			DDJJFNODHFI.SetInteger("State", 0);
			MCOIAFCHGGI.text = HOMJKCMHFCE.OEFJKLGKDEC(750037);
		}
		HNPDKPBBNJF.BOCNBCKMHOI(CNJCMPOMEFC, OIGDPENIAMH.NOILPNJKCHE());
	}

	private bool ECFHPCFJMGF(Transform PMIPONOIJKN)
	{
		if (PMIPONOIJKN == null || !PMIPONOIJKN.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (LMENDEHAAFE == null || LMENDEHAAFE.viewport == null)
		{
			return false;
		}
		RectTransform viewport = LMENDEHAAFE.viewport;
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, PMIPONOIJKN);
		Rect rect = viewport.rect;
		return bounds.max.x - rect.min.x < 0f;
	}

	private void BFINHOJDDMN()
	{
		ENPGODLLIJF();
		GLCJEBECJKN();
		NABACAGKPHK();
		ILIAFGBJKCO();
		BINEJBMJCJG();
		FNLALCFBBPN();
		CEOMNLAMHCO();
		CGHCIMIIGKM();
		LJIOAHNHKGM();
		ENLMLAGPEBK();
		MDHLBODANBL();
		IPHGBFHJKMG();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		DBLPGCHHCGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Area");
		LMENDEHAAFE = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpContetnList");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
		CFKJOIANIGK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeCakeOpen");
		GFOAODLOEFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeCakeClose");
		MIPKLGDIPKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CakeDrawRewardDate");
		JPBMFGEAMGP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeTotalOpen");
		EPCMCNEONAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeTotalClose");
		LMPODLLMGGE = EBPOFLJGDIC.GMBACJEEACH<Component>("mImg_ImgCake");
		EIEFMOBPBKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CakeBtnRedPoint");
		NGJNPDJDPHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CakeBtn");
		DAMDHICLCPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CakeBtn");
		FJKMHMBCLKK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_CakeReward");
		ODMKPACJOOF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CakeReward");
		OOMAFCBPIMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CakeRewardLock");
		NCMKLJEBKHL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cake");
		JEANPEKGEHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CakeRewardRedPoint");
		LOMNDOGDNPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Review");
		PHHOOMCFILL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Review");
		NEBDCLCDNGD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCakeRewardDetail");
		FHFNFDEHAFG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CakeWishReward");
		EEHBHJBMIFD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CakeWishReward1");
		GGPKONCPDPA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CakeWishReward2");
		APGILCCMHOE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ActivityTheme1");
		BDMOONJHGLO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityTheme1Countdown");
		MIJEGKPIOBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityTheme1RedPoint");
		MHPCNJPLELB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityTheme1Time1");
		EJLPBKFODNH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityTheme1Time2");
		KCILPHNJDNG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sign1RedPoint");
		DDDNAFJOACF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign1OpenTime");
		HLLGKKKIACO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign1CloseTime");
		GBLNENDJJMM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sign1");
		HACJHOFGBCN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Chr");
		FANIEPEECDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrRedPoint");
		DOAFKGCMOIP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrOpenTime");
		JDKPNCCIACM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrCloseTime");
		HFLEEGINKEA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sign2");
		DCGGFHMEECK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign2OpenTime");
		HCBJHLDHPKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign2CloseTime");
		JNKJEMLOGIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sign2RedPoint");
		FMJKICAOABM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Chr");
		MHGNDEEPNOD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Sign2");
		EFHIKPBGMBH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Skin");
		LBNGFKEOAEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkinOpenTime");
		BLDKINLIOOF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkinCloseTime");
		PKGPHHIGOBI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkinRedPoint");
		FCLEHNNJKBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GachaOpenTime");
		HKFLMOFDFCG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GachaCloseTime");
		HFHOMLJFBOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GachaRedPoint");
		LJAKHEOKJEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Gacha");
		CIEDMCHDBFN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Gift");
		PHJDLOPLJHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GiftOpenTime");
		CMEGHCLKDPA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GiftCloseTime");
		PODCNCJENDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GiftRedPoint");
		KKONCCHEDLO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FirstPay");
		AINONHKKCHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FirstPayRedPoint");
		FDAMKEGJKFN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ActivityTheme1");
		DKHEHBCOINM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Sign1");
		PHGNCFIBNIA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Gacha");
		OGIJJHPOGNO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Gift");
		LJJDOBGMPLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Skin");
		KOCHONJJFPL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DelaySign");
		BJCGNJMIAIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DelaySignRedPoint");
		NPCIGHMFIBA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DelaySignOpenTime");
		EODBAJDNLEM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DelaySignCloseTime");
		MLPOLPEFNGP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_DelaySign");
		LBEMLMCNEHC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MeiLing");
		OJHKLEMNIHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MeiLingRedPoint");
		CBFFEEDOGJC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MeiLingOpenTime");
		AOGFODGBBBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MeiLingCloseTime");
		DOFJFEOHNID = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_MeiLing");
		LEKEMBBACLM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_AcGacha");
		JEBEDKKHFLI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AcGachaOpenTime");
		HEBPFHDNLEJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AcGachaCloseTime");
		KFFHBIKGEID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AcGachaRedPoint");
		AOAMOBFHIBH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AcGacha");
		LHFGCONLPNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AutoOpenSelected");
		AHBOPKJDIEK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AutoOpen");
		NKIPNGIMNAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointL");
		ENBLCMDFKPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointR");
		APBMNDJADMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AnniversaryReviewRedPoint");
		LOMGBCPBHJO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AnniversaryReview");
		DDJJFNODHFI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_WorldBoss");
		KKOKMDAEDGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WorldBoss");
		CKPBNPJLBOG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WorldBossOpenTime");
		PLENIOIPAMH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WorldBossCloseTime");
		CNJCMPOMEFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WorldBossRedPoint");
		MCOIAFCHGGI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WorldBossState");
		FGCCFFDBBJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WorldBoss");
		AFPADBOAHAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CakeReward");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
		GHELCFBJOLL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sign2");
		FDKKNBJMHKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AcGacha");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		LHCHMIEBCOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCakeTime");
		JJJNHCBCKDM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ImgCake");
		PFNGPLADBLO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityTheme1Countdown");
		MAKCMMFHBON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WorldBossReady");
		HGCGALODBDP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Review");
		FFDGFHNMNIL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ReviewOpenTime");
		PHEKMAKLCBG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ReviewCloseTime");
		IOKELHEMMNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DelaySign");
		MIDMMDNFMJN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CakeRewardItem1");
		JHMNOABMMIF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CakeRewardItem2");
	}

	private void GEDHGGEIFDB(bool KHFCBHOHLFO)
	{
		uint bBADBPKMNDA = BOFAFLDDIEA();
		uint num = Singleton<OCBCFICHHNP>.Instance.GBJDEAKKHOL(bBADBPKMNDA);
		if (num == 0 || num > 5)
		{
			LoggerHelper.Error($"cur cake stage {num} invalid!!");
			return;
		}
		HNPDKPBBNJF.BOCNBCKMHOI(NGJNPDJDPHB, DNCEFCPMDJO[num - 1]);
		bool flag = num == 2 && !Singleton<OCBCFICHHNP>.Instance.MODCOKHPAMP(bBADBPKMNDA);
		uint iPHIGCPAMGO = FIEGGFLKDLM[num - 1];
		if (flag)
		{
			iPHIGCPAMGO = FIEGGFLKDLM[0];
		}
		DAMDHICLCPB.text = HOMJKCMHFCE.OEFJKLGKDEC((int)iPHIGCPAMGO);
		if ((num == 1) | flag)
		{
			MHCKECCEIAH.DCCGIKDBLPO(NCMKLJEBKHL).onClick = PNMFKJDOMOK;
		}
		else
		{
			MHCKECCEIAH.DCCGIKDBLPO(NCMKLJEBKHL).onClick = KJLCOHBFNCH;
		}
		bool flag2 = LKKJGLEIGMJ[num - 1] && Singleton<OCBCFICHHNP>.Instance.MODCOKHPAMP(bBADBPKMNDA);
		if (flag)
		{
			flag2 = LKKJGLEIGMJ[0];
		}
		HNPDKPBBNJF.BOCNBCKMHOI(LOMNDOGDNPI, flag2);
		if (flag2)
		{
			MHCKECCEIAH.DCCGIKDBLPO(PHHOOMCFILL).onClick = BNLBBLFPHLD;
		}
		else
		{
			MHCKECCEIAH.DCCGIKDBLPO(PHHOOMCFILL).onClick = null;
		}
		bool flag3 = MLOOHIMPENJ != 0 && MLOOHIMPENJ == num;
		switch (num)
		{
		case 1u:
			JJJNHCBCKDM.SetInteger("stage", 0);
			break;
		case 2u:
			JJJNHCBCKDM.SetInteger("stage", (!flag3 && KHFCBHOHLFO) ? 1 : 2);
			break;
		case 3u:
			JJJNHCBCKDM.SetInteger("stage", (flag3 || !KHFCBHOHLFO) ? 4 : 3);
			break;
		case 4u:
			JJJNHCBCKDM.SetInteger("stage", (flag3 || !KHFCBHOHLFO) ? 6 : 5);
			break;
		case 5u:
			JJJNHCBCKDM.SetInteger("stage", (flag3 || !KHFCBHOHLFO) ? 8 : 7);
			break;
		}
		MLOOHIMPENJ = num;
		if (num < 5)
		{
			uint pAPNJOHELJJ = num + 1;
			NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(bBADBPKMNDA, pAPNJOHELJJ);
			if (nPAFHONJKKP.AGIAEBKPEIM == null || nPAFHONJKKP.AGIAEBKPEIM.OMLJOLDNBOE == null || nPAFHONJKKP.AGIAEBKPEIM.OMLJOLDNBOE.Count < 2)
			{
				HNPDKPBBNJF.BOCNBCKMHOI(FHFNFDEHAFG, ECACABAAFDJ: false);
				return;
			}
			KLKAEMCKOEG CS_0024_003C_003E8__locals4 = new KLKAEMCKOEG();
			uint num2 = nPAFHONJKKP.AGIAEBKPEIM.OMLJOLDNBOE[0];
			_ = nPAFHONJKKP.AGIAEBKPEIM.DNKINNAGKKE[0];
			uint num3 = nPAFHONJKKP.AGIAEBKPEIM.OMLJOLDNBOE[1];
			_ = nPAFHONJKKP.AGIAEBKPEIM.DNKINNAGKKE[1];
			CS_0024_003C_003E8__locals4.itemData1 = HOMJKCMHFCE.OMFPOKKFHHO(num2);
			CS_0024_003C_003E8__locals4.itemData2 = HOMJKCMHFCE.OMFPOKKFHHO(num3);
			MHCKECCEIAH.DCCGIKDBLPO(EEHBHJBMIFD).onClick = (GameObject go) =>
			{
				NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals4.itemData1, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
			};
			MHCKECCEIAH.DCCGIKDBLPO(GGPKONCPDPA).onClick = (GameObject go) =>
			{
				NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals4.itemData2, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
			};
		}
		else
		{
			HNPDKPBBNJF.BOCNBCKMHOI(FHFNFDEHAFG, ECACABAAFDJ: false);
		}
	}

	private void JJGLJGFBMAC(Animator ACCGGGPIHAM)
	{
		if (!(ACCGGGPIHAM == null))
		{
			if (ACCGGGPIHAM == DDJJFNODHFI)
			{
				ACCGGGPIHAM.SetInteger("State", 0);
			}
			else
			{
				ACCGGGPIHAM.SetInteger("Lock", 2);
			}
		}
	}

	private void MEDFHKJBFDK()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num != IBAEECGFABM)
		{
			if (IBAEECGFABM == 0)
			{
				IBAEECGFABM = num;
				return;
			}
			GPJACDFJMJL();
			ICMHALDMLIN();
			DFCJHJDFFKC();
			PDKAJFMIBLO();
			LMFOPNLJLOP();
			DDOBCDCBGIH();
			AIEOBKDKPJB();
			AOINAAOFKPD();
			DEGAJIAOEKL();
			DAGADGKLIGH();
			EOCLLONACAJ();
			MDHDCHECCPG();
			IBAEECGFABM = num;
		}
	}

	private void JMEKHJALDBL()
	{
		AnimatorStateInfo currentAnimatorStateInfo = JJJNHCBCKDM.GetCurrentAnimatorStateInfo(0);
		int shortNameHash = currentAnimatorStateInfo.shortNameHash;
		bool flag = false;
		int[] aBOFCFKKPLA = ABOFCFKKPLA;
		for (int i = 0; i < aBOFCFKKPLA.Length; i++)
		{
			if (aBOFCFKKPLA[i] == shortNameHash)
			{
				flag = true;
				break;
			}
		}
		if (MKIHFCAHHIM)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if ((flag && (double)currentAnimatorStateInfo.normalizedTime >= 0.99) || num - LKJNOHAIHCN >= 4)
			{
				MKIHFCAHHIM = false;
				LKJNOHAIHCN = 0u;
				PAFEGIPLCBN.blocksRaycasts = true;
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		}
	}

	private unsafe void LDDFJLGJEOP(Animator JODIKCJCEIP, long HAKHMKADMOO, RectTransform HPIHCFMCCNA, Button EOLJGDHCCMN, bool JODMHNJOKFA = false)
	{
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			if ((int)/*Error near IL_000a: Stack underflow*/ < 6)
			{
				if ((int)/*Error near IL_000f: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
				{
					if (/*Error near IL_0015: Stack underflow*/ > /*Error near IL_0011: ldloc 162 (out-of-bounds)*/)
					{
						if (/*Error near IL_0017: Stack underflow*/ <= /*Error near IL_0017: Stack underflow*/)
						{
							/*Error near IL_0017: Unknown opcode: 0xE6*/;
						}
						if (/*Error near IL_005f: Stack underflow*/ > /*Error near IL_005f: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_005f: Metadata token must be either a methoddef, memberref or methodspec*/;
					}
					if (/*Error near IL_004a: Stack underflow*/ != /*Error near IL_004a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_004c: Stack underflow*/ > /*Error near IL_004c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_004d: Stack underflow*/ = /*Error near IL_004d: Stack underflow*/;
					/*Error near IL_004d: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				if (/*Error near IL_0024: Stack underflow*/ > /*Error near IL_0024: Stack underflow*/)
				{
					if (/*Error near IL_004c: Stack underflow*/ > /*Error near IL_004c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_004d: Stack underflow*/ = /*Error near IL_004d: Stack underflow*/;
					/*Error near IL_004d: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				*(_003F*)(nint)/*Error near IL_0025: Stack underflow*/ = /*Error near IL_0025: Stack underflow*/;
				if ((int)/*Error near IL_0028: Stack underflow*/ <= (int)/*Error near IL_0026: Stack underflow*/)
				{
					goto IL_0028;
				}
			}
			else
			{
				*(_003F*)(nint)/*Error near IL_0025: Stack underflow*/ = /*Error near IL_0025: Stack underflow*/;
				if ((int)/*Error near IL_0028: Stack underflow*/ <= (int)/*Error near IL_0026: Stack underflow*/)
				{
					goto IL_0028;
				}
			}
			*(_003F*)(nint)/*Error near IL_0061: Stack underflow*/ = /*Error near IL_0061: Stack underflow*/;
			/*Error near IL_0061: Unknown opcode: 0xA9*/;
		}
		if (/*Error near IL_003b: Stack underflow*/ <= /*Error near IL_003b: Stack underflow*/)
		{
			if ((int)/*Error near IL_003f: Stack underflow*/ < 44)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_003f: Unknown opcode: 0xEE*/;
		}
		if (/*Error near IL_006d: Stack underflow*/ > /*Error near IL_006d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error: End of method reached without returning.*/;
		IL_0028:
		if (/*Error near IL_002a: Stack underflow*/ == /*Error near IL_002a: Stack underflow*/)
		{
			/*Error near IL_002a: starg 161 (out-of-bounds)*/;
			/*Error near IL_002c: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0043: Stack underflow*/;
		_ = /*Error near IL_0045: Stack underflow*/* /*Error near IL_0045: Stack underflow*/;
		/*Error near IL_0045: Unknown opcode: 0xAE*/;
	}

	private uint BOFAFLDDIEA()
	{
		return LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10701L).IMBDBDFDNLH;
	}

	private void DAGADGKLIGH()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10708L);
		if (!Singleton<MLNAEGGEIGI>.Instance.KKEACBCCELD(dataById.IMBDBDFDNLH))
		{
			IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById.IMBDBDFDNLH);
			if (IBAEECGFABM < dataById2.DPNEGCDHJHI && num >= dataById2.DPNEGCDHJHI)
			{
				LBEMLMCNEHC.interactable = false;
				DOFJFEOHNID.SetBool("Finish", value: true);
				HNPDKPBBNJF.BOCNBCKMHOI(OJHKLEMNIHC, ECACABAAFDJ: false);
			}
		}
	}

	private void ENPGODLLIJF()
	{
		EAMEBNNMOIL CS_0024_003C_003E8__locals9 = new EAMEBNNMOIL();
		OIGDPENIAMH.INDFLIBKFDM(10704u, out CS_0024_003C_003E8__locals9.openTime, out CS_0024_003C_003E8__locals9.closeTime);
		MHPCNJPLELB.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.openTime);
		EJLPBKFODNH.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.closeTime);
		BDMOONJHGLO.text = HOMJKCMHFCE.OEFJKLGKDEC(750069, NJLJGIPKOMP.DPNHHMCGAOC((uint)CS_0024_003C_003E8__locals9.closeTime));
		HNPDKPBBNJF.BOCNBCKMHOI(PFNGPLADBLO, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < CS_0024_003C_003E8__locals9.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(MIJEGKPIOBK, OIGDPENIAMH.DEDPHNPMMHC());
		LDDFJLGJEOP(FDAMKEGJKFN, CS_0024_003C_003E8__locals9.closeTime, MIJEGKPIOBK, APGILCCMHOE);
		MHCKECCEIAH.DCCGIKDBLPO(APGILCCMHOE).onClick = (GameObject go) =>
		{
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num < CS_0024_003C_003E8__locals9.openTime)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750070));
			}
			else if (num >= CS_0024_003C_003E8__locals9.closeTime)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750071));
			}
			else
			{
				OIGDPENIAMH.ADLLLHMNCIH("{0}_Anniversary2nd_AnniversaryThemeId1FirstClick");
				EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10704L);
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KNEMMMIOCAB);
			}
		};
	}

	private void GPJACDFJMJL()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		OIGDPENIAMH.INDFLIBKFDM(10704u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(FDAMKEGJKFN, HAKHMKADMOO, MIJEGKPIOBK, APGILCCMHOE);
		}
		HNPDKPBBNJF.BOCNBCKMHOI(PFNGPLADBLO, num < HAKHMKADMOO);
		BDMOONJHGLO.text = HOMJKCMHFCE.OEFJKLGKDEC(750069, NJLJGIPKOMP.DPNHHMCGAOC((uint)HAKHMKADMOO));
	}

	private void LMFOPNLJLOP()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		OIGDPENIAMH.INDFLIBKFDM(10711u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(PHGNCFIBNIA, HAKHMKADMOO, HFHOMLJFBOC, LJAKHEOKJEF);
		}
	}

	private void OCPANEDLPCK()
	{
		HDEOFONAJPE();
		uint bBADBPKMNDA = BOFAFLDDIEA();
		uint pAPNJOHELJJ = Singleton<OCBCFICHHNP>.Instance.GBJDEAKKHOL(bBADBPKMNDA);
		NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(bBADBPKMNDA, pAPNJOHELJJ);
		if (nPAFHONJKKP != null)
		{
			PDOCNHDPILG.DBMKKEFBMDF(nPAFHONJKKP.DGHIOOJCBNJ.EFBNCCHMFCE);
		}
	}

	private void PNMFKJDOMOK(GameObject PJIBLJBPEAO)
	{
		uint num = BOFAFLDDIEA();
		uint oAGOCGIFFLP = Singleton<OCBCFICHHNP>.Instance.GBJDEAKKHOL(num);
		POMOKNGKBID lCHDHKPOFMB = new POMOKNGKBID
		{
			FCMKJABEDAA = string.Empty,
			JDOAEINPJFL = num,
			OAGOCGIFFLP = oAGOCGIFFLP,
			OALOOBLNCEH = true,
			CAKAKIFAGDA = OCPANEDLPCK
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary2ndWelfareDialog, lCHDHKPOFMB);
		OIIOOCMHDAO.AMFGFCBLEDG(3u, num);
	}

	private void GNOJGKBAPPN()
	{
		AGAGNBILOHN = false;
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
		{
			HDEOFONAJPE(GAIJJOPAMIO: false);
			uint bBADBPKMNDA = BOFAFLDDIEA();
			uint pAPNJOHELJJ = Singleton<OCBCFICHHNP>.Instance.GBJDEAKKHOL(bBADBPKMNDA);
			NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(bBADBPKMNDA, pAPNJOHELJJ);
			if (nPAFHONJKKP != null)
			{
				PDOCNHDPILG.DBMKKEFBMDF(nPAFHONJKKP.DGHIOOJCBNJ.EFBNCCHMFCE);
			}
		}));
	}

	private void DEGAJIAOEKL()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		OIGDPENIAMH.INDFLIBKFDM(10709u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(FMJKICAOABM, HAKHMKADMOO, FANIEPEECDF, HACJHOFGBCN);
		}
	}

	private bool FFOFDAJMKEA(Transform PMIPONOIJKN)
	{
		if (PMIPONOIJKN == null || !PMIPONOIJKN.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (LMENDEHAAFE == null || LMENDEHAAFE.viewport == null)
		{
			return false;
		}
		RectTransform viewport = LMENDEHAAFE.viewport;
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, PMIPONOIJKN);
		Rect rect = viewport.rect;
		return bounds.min.x - rect.max.x > 0f;
	}

	private void ENLMLAGPEBK()
	{
		CLCGFENOJDA CS_0024_003C_003E8__locals6 = new CLCGFENOJDA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		HNPDKPBBNJF.BOCNBCKMHOI(APBMNDJADMK, OIGDPENIAMH.ECHMCOFPAID());
		OIGDPENIAMH.INDFLIBKFDM(10714u, out CS_0024_003C_003E8__locals6.openTime, out var HAKHMKADMOO);
		FFDGFHNMNIL.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals6.openTime);
		PHEKMAKLCBG.text = OOIIANCJLMP((uint)HAKHMKADMOO);
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < CS_0024_003C_003E8__locals6.openTime)
		{
			HGCGALODBDP.SetBool("Lock", value: true);
		}
		else
		{
			HGCGALODBDP.SetBool("Lock", value: false);
		}
		MHCKECCEIAH.DCCGIKDBLPO(LOMGBCPBHJO).onClick = (GameObject go) =>
		{
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < CS_0024_003C_003E8__locals6.openTime)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750070));
			}
			else
			{
				string platformUrl = ClientConfig.GetPlatformUrl("review_web_url");
				if (platformUrl == null)
				{
					LoggerHelper.Info("周年回顾的url为空！将尝试重新获取url");
					ClientConfig.TryRequireOssResUrl();
				}
				else
				{
					OIGDPENIAMH.ADLLLHMNCIH("{0}_Anniversary2nd_AnniversaryAnniversaryReviewFirstClick");
					platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
					if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
					{
						HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
					}
					HNPDKPBBNJF.BOCNBCKMHOI(CS_0024_003C_003E8__locals6._003C_003E4__this.APBMNDJADMK, ECACABAAFDJ: false);
				}
			}
		};
	}

	private void DDOBCDCBGIH()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		OIGDPENIAMH.INDFLIBKFDM(10713u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(OGIJJHPOGNO, HAKHMKADMOO, PODCNCJENDH, CIEDMCHDBFN);
		}
	}
}
