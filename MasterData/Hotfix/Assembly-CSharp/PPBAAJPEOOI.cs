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

public class PPBAAJPEOOI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum NNHAJBPMECG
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
	private sealed class CIBFOHAHIOO
	{
		public PPBAAJPEOOI _003C_003E4__this;

		public float contentOffsetX;

		public List<Animator> targetAnimators;

		internal void NALKHLJBFHM(object go)
		{
			FLDPHCBCHLC.DHBIHLDFOFM(_003C_003E4__this.LMENDEHAAFE.content.GetComponent<RectTransform>(), contentOffsetX, 0.75f);
		}

		public CIBFOHAHIOO()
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
	private sealed class PBBNJLHGGBK
	{
		public OIJFLKHENML itemData1;

		public OIJFLKHENML itemData2;

		internal void POGAGIEMDCD(GameObject go)
		{
			NLMJDPDDGON.JLKLAKGIIAK(itemData2, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}

		public PBBNJLHGGBK()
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

		internal void EKGCBPJABAF(GameObject go)
		{
			NLMJDPDDGON.JLKLAKGIIAK(itemData1, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	[CompilerGenerated]
	private sealed class ONBNNGEMDLN
	{
		public OIJFLKHENML itemData1;

		public OIJFLKHENML itemData2;

		internal void JBCGJBAANBL(GameObject go)
		{
			NLMJDPDDGON.JLKLAKGIIAK(itemData1, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}

		public ONBNNGEMDLN()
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
	}

	[CompilerGenerated]
	private sealed class BENKNOFIANI
	{
		public long openTime;

		public long closeTime;

		public BENKNOFIANI()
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
			DGBMPNDDDLK.ADLLLHMNCIH("{0}_OverSeaAnniversary1st_AnniversaryThemeId1FirstClick");
			EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10602L);
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KNEMMMIOCAB);
		}
	}

	[CompilerGenerated]
	private sealed class IFDIOFNIOPF
	{
		public long openTime;

		public long closeTime;

		public IFDIOFNIOPF()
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

		internal void COIBANGAODI(GameObject go)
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
			DGBMPNDDDLK.ADLLLHMNCIH("{0}_OverSeaAnniversary1st_AnniversaryThemeId2FirstClick");
			EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10603L);
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KNEMMMIOCAB);
		}
	}

	[CompilerGenerated]
	private sealed class FLIHPIGAIHH
	{
		public PPBAAJPEOOI _003C_003E4__this;

		public long openTime;

		public long closeTime;

		public FLIHPIGAIHH()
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
			_003C_003E4__this.PNODDPLHCIC(10605u, openTime, closeTime, "{0}_OverSeaAnniversary1st_AnniversarySign1FirstClick");
		}
	}

	[CompilerGenerated]
	private sealed class FCJAOFBOIMF
	{
		public PPBAAJPEOOI _003C_003E4__this;

		public long openTime;

		public long closeTime;

		public FCJAOFBOIMF()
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

		internal void BMBLPCOAMPD(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10611u, openTime, closeTime, "{0}_OverSeaAnniversary1st_AnniversarySign2FirstClick");
		}
	}

	[CompilerGenerated]
	private sealed class PKOMAEHDKMN
	{
		public PPBAAJPEOOI _003C_003E4__this;

		public long openTime;

		public long closeTime;

		public PKOMAEHDKMN()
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

		internal void KIMLABEODLO(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10614u, openTime, closeTime, "{0}_OverSeaAnniversary1st_AnniversarySign3FirstClick");
		}
	}

	[CompilerGenerated]
	private sealed class KFJELEAMAJP
	{
		public PPBAAJPEOOI _003C_003E4__this;

		public long openTime;

		public long closeTime;

		internal void PMNBCHOFOPK(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10608u, openTime, closeTime, "{0}_OverSeaAnniversary1st_AnniversarySkinFirstClick");
		}

		public KFJELEAMAJP()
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
	private sealed class BEDBAPOLDAA
	{
		public PPBAAJPEOOI _003C_003E4__this;

		public long openTime;

		public long closeTime;

		public BEDBAPOLDAA()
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
			_003C_003E4__this.PNODDPLHCIC(10612u, openTime, closeTime, "{0}_OverSeaAnniversary1st_AnniversaryGachaFirstClick");
		}
	}

	[CompilerGenerated]
	private sealed class DOMKGMHCPNL
	{
		public PPBAAJPEOOI _003C_003E4__this;

		public long openTime;

		public long closeTime;

		public DOMKGMHCPNL()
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

		internal void LAKGOOAHFPL(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10613u, openTime, closeTime, "{0}_OverSeaAnniversary1st_AnniversaryGiftFirstClick");
		}
	}

	[CompilerGenerated]
	private sealed class CFJMEMAHELP
	{
		public PPBAAJPEOOI _003C_003E4__this;

		public long openTime;

		public long closeTime;

		internal void CMNNONIAGOF(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10606u, openTime, closeTime, "{0}_OverSeaAnniversary1st_AnniversaryDelaySignFirstClick");
		}

		public CFJMEMAHELP()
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
	private sealed class BNGFBBIAPHI
	{
		public PPBAAJPEOOI _003C_003E4__this;

		public long openTime;

		public long closeTime;

		internal void CAEMNJICMDD(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10610u, openTime, closeTime, "{0}_OverSeaAnniversary1st_AnniversaryAcGachaFirstClick");
		}

		public BNGFBBIAPHI()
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
	private sealed class ANANCBHGNNL
	{
		public PPBAAJPEOOI _003C_003E4__this;

		public long openTime;

		public long closeTime;

		internal void FOLOAEGAHPK(GameObject go)
		{
			_003C_003E4__this.PNODDPLHCIC(10609u, openTime, closeTime, string.Empty);
		}

		public ANANCBHGNNL()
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
	private sealed class OBEGGMPGIJG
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

		public OBEGGMPGIJG()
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

	private Image LMPODLLMGGE;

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

	private GFButton MMCFKFKPLKB;

	private RectTransform CHELGBKAGEL;

	private Text PEDPFLKMHED;

	private Text MKGBLPDCLLB;

	private Text GEIHHFHELHH;

	private RectTransform JKGAKPPGBNM;

	private GFButton HNOHBEDLLNO;

	private RectTransform KCILPHNJDNG;

	private Text DDDNAFJOACF;

	private Text HLLGKKKIACO;

	private GFButton GBLNENDJJMM;

	private GFButton HFLEEGINKEA;

	private RectTransform JNKJEMLOGIJ;

	private Text DCGGFHMEECK;

	private Text HCBJHLDHPKK;

	private GFButton JLEJDDBBKLL;

	private Text MLEACAOAGMP;

	private Text LANOBFJCOAM;

	private RectTransform PCCIJIGIKCN;

	private Animator MHGNDEEPNOD;

	private Animator JIALBOPOMBI;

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

	private Animator IOCPFEOMLMA;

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

	private GFButton JJDLBKCAEEG;

	private RectTransform HCCKIPLBONA;

	private Text LEKPALILKAC;

	private Text DOEPDIANMHN;

	private Animator BGKPIHNBECF;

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

	private RectTransform GHELCFBJOLL;

	private RectTransform BGKJNDILDAD;

	private RectTransform FDKKNBJMHKG;

	private CanvasGroup PAFEGIPLCBN;

	private RectTransform LHCHMIEBCOK;

	private Animator JJJNHCBCKDM;

	private RectTransform PFNGPLADBLO;

	private RectTransform IPLAIBMEFLP;

	private RectTransform MAKCMMFHBON;

	private GFButton MIDMMDNFMJN;

	private GFButton JHMNOABMMIF;

	private uint KEOKLDLCFAG;

	private uint IBAEECGFABM;

	private uint NHDGNJKJFPC;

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

	private void GGIOIEDLLBF()
	{
		PKOMAEHDKMN CS_0024_003C_003E8__locals11 = new PKOMAEHDKMN();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		DGBMPNDDDLK.INDFLIBKFDM(10614u, out CS_0024_003C_003E8__locals11.openTime, out CS_0024_003C_003E8__locals11.closeTime);
		MLEACAOAGMP.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.openTime);
		LANOBFJCOAM.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(PCCIJIGIKCN, DGBMPNDDDLK.EGAEMGEDLPM());
		MHCKECCEIAH.DCCGIKDBLPO(JLEJDDBBKLL).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.PNODDPLHCIC(10614u, CS_0024_003C_003E8__locals11.openTime, CS_0024_003C_003E8__locals11.closeTime, "{0}_OverSeaAnniversary1st_AnniversarySign3FirstClick");
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10614L);
		uint bBADBPKMNDA = dataById.IMBDBDFDNLH;
		if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(bBADBPKMNDA) || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals11.openTime)
		{
			JIALBOPOMBI.SetInteger("Lock", 0);
		}
		else
		{
			JIALBOPOMBI.SetInteger("Lock", 2);
		}
		LDDFJLGJEOP(JIALBOPOMBI, CS_0024_003C_003E8__locals11.closeTime, PCCIJIGIKCN, JLEJDDBBKLL, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals11.openTime && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH));
	}

	private void BNLBBLFPHLD(GameObject PJIBLJBPEAO)
	{
		uint num = BOFAFLDDIEA();
		EGPKPOGKHLC lCHDHKPOFMB = new EGPKPOGKHLC
		{
			FCMKJABEDAA = Singleton<OCBCFICHHNP>.Instance.MCJEPPJMPPA(num),
			JDOAEINPJFL = num,
			OAGOCGIFFLP = 0u,
			OALOOBLNCEH = false
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversaryGlobal1stWelfareDialog, lCHDHKPOFMB);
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
			EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10607L);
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

	private void KHDPDFNKAGP()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (KEOKLDLCFAG == 0)
		{
			KEOKLDLCFAG = num;
			return;
		}
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10616L);
		if (!Singleton<MLNAEGGEIGI>.Instance.KKEACBCCELD(dataById.IMBDBDFDNLH))
		{
			IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById.IMBDBDFDNLH);
			if (KEOKLDLCFAG < dataById2.DPNEGCDHJHI && num >= dataById2.DPNEGCDHJHI)
			{
				LBEMLMCNEHC.interactable = false;
				DOFJFEOHNID.SetBool("Finish", value: true);
				HNPDKPBBNJF.BOCNBCKMHOI(OJHKLEMNIHC, ECACABAAFDJ: false);
			}
		}
	}

	private void FGHMCEPMLJM()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(JKGAKPPGBNM, DGBMPNDDDLK.MJDLKEBPNPB());
		MHCKECCEIAH.DCCGIKDBLPO(HNOHBEDLLNO).onClick = (GameObject go) =>
		{
			if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
			{
				string text = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.Lobby);
				if (text != null)
				{
					PDOCNHDPILG.DLPJCGHFIBL(text);
				}
			}
			DGBMPNDDDLK.ADLLLHMNCIH("{0}_OverSeaAnniversary1st_AnniversaryLobbyJumpFirstClick");
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF();
		};
	}

	private void NABACAGKPHK()
	{
		FCJAOFBOIMF CS_0024_003C_003E8__locals11 = new FCJAOFBOIMF();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		DGBMPNDDDLK.INDFLIBKFDM(10611u, out CS_0024_003C_003E8__locals11.openTime, out CS_0024_003C_003E8__locals11.closeTime);
		DCGGFHMEECK.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.openTime);
		HCBJHLDHPKK.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(JNKJEMLOGIJ, DGBMPNDDDLK.CPOFDNCJKNJ());
		MHCKECCEIAH.DCCGIKDBLPO(HFLEEGINKEA).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.PNODDPLHCIC(10611u, CS_0024_003C_003E8__locals11.openTime, CS_0024_003C_003E8__locals11.closeTime, "{0}_OverSeaAnniversary1st_AnniversarySign2FirstClick");
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10611L);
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

	private void MOBGCOBLHAD()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DGBMPNDDDLK.INDFLIBKFDM(10603u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(IOCPFEOMLMA, HAKHMKADMOO, CHELGBKAGEL, MMCFKFKPLKB);
		}
		HNPDKPBBNJF.BOCNBCKMHOI(IPLAIBMEFLP, num < HAKHMKADMOO);
		PEDPFLKMHED.text = HOMJKCMHFCE.OEFJKLGKDEC(750069, NJLJGIPKOMP.DPNHHMCGAOC((uint)HAKHMKADMOO));
	}

	private void OMGHKHIHNEC()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DGBMPNDDDLK.INDFLIBKFDM(10614u, out var OCFEEOEPOME, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(JIALBOPOMBI, HAKHMKADMOO, PCCIJIGIKCN, JLEJDDBBKLL);
		}
		if (IBAEECGFABM < OCFEEOEPOME && num >= OCFEEOEPOME)
		{
			JIALBOPOMBI.SetInteger("Lock", 1);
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
			DGBMPNDDDLK.ADLLLHMNCIH(DAGKDNMBOKK);
		}
	}

	private static string OOIIANCJLMP(uint DJBGJECPPLA)
	{
		return DKPKAKAEJLO.EEOAMDDGONL(DJBGJECPPLA).ToString("yyyy.MM.dd");
	}

	private void BHODLNFOIBP()
	{
		long num = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(105L).EIDLLAIHCCC;
		long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (IBAEECGFABM < num && num2 >= num)
		{
			LDDFJLGJEOP(BGKPIHNBECF, num, HCCKIPLBONA, JJDLBKCAEEG);
		}
	}

	private void DDOBCDCBGIH()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DGBMPNDDDLK.INDFLIBKFDM(10613u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(OGIJJHPOGNO, HAKHMKADMOO, PODCNCJENDH, CIEDMCHDBFN);
		}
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
		PBBNJLHGGBK CS_0024_003C_003E8__locals6 = new PBBNJLHGGBK();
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

	private void FNLALCFBBPN()
	{
		DOMKGMHCPNL CS_0024_003C_003E8__locals9 = new DOMKGMHCPNL();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10613L);
		KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(dataById.IMBDBDFDNLH);
		CS_0024_003C_003E8__locals9.openTime = dataById2.MNHAHNPNCGH;
		CS_0024_003C_003E8__locals9.closeTime = dataById2.DPNEGCDHJHI;
		PHJDLOPLJHB.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.openTime);
		CMEGHCLKDPA.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(PODCNCJENDH, DGBMPNDDDLK.HOEAHAOHELA());
		MHCKECCEIAH.DCCGIKDBLPO(CIEDMCHDBFN).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.PNODDPLHCIC(10613u, CS_0024_003C_003E8__locals9.openTime, CS_0024_003C_003E8__locals9.closeTime, "{0}_OverSeaAnniversary1st_AnniversaryGiftFirstClick");
		};
		LDDFJLGJEOP(OGIJJHPOGNO, CS_0024_003C_003E8__locals9.closeTime, PODCNCJENDH, CIEDMCHDBFN);
	}

	[CompilerGenerated]
	private void IAENDHJMAMO(object NAPOICNDPCB)
	{
		BEBNOIIDPLE();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void GLCJEBECJKN()
	{
		FLIHPIGAIHH CS_0024_003C_003E8__locals10 = new FLIHPIGAIHH();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		DGBMPNDDDLK.INDFLIBKFDM(10605u, out CS_0024_003C_003E8__locals10.openTime, out CS_0024_003C_003E8__locals10.closeTime);
		DDDNAFJOACF.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.openTime);
		HLLGKKKIACO.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(KCILPHNJDNG, DGBMPNDDDLK.DCPKIJPJKAD());
		MHCKECCEIAH.DCCGIKDBLPO(GBLNENDJJMM).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.PNODDPLHCIC(10605u, CS_0024_003C_003E8__locals10.openTime, CS_0024_003C_003E8__locals10.closeTime, "{0}_OverSeaAnniversary1st_AnniversarySign1FirstClick");
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10605L);
		LDDFJLGJEOP(DKHEHBCOINM, CS_0024_003C_003E8__locals10.closeTime, KCILPHNJDNG, GBLNENDJJMM, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals10.openTime && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH));
	}

	private void AOINAAOFKPD()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DGBMPNDDDLK.INDFLIBKFDM(10610u, out var OCFEEOEPOME, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(LEKEMBBACLM, HAKHMKADMOO, KFFHBIKGEID, AOAMOBFHIBH);
		}
		if (IBAEECGFABM < OCFEEOEPOME && num >= OCFEEOEPOME)
		{
			LEKEMBBACLM.SetInteger("Lock", 1);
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

	private void BEBNOIIDPLE()
	{
		if (ABGLHKBAILG == null)
		{
			ABGLHKBAILG = new RectTransform[18]
			{
				EIEFMOBPBKI, JEANPEKGEHE, MIJEGKPIOBK, CHELGBKAGEL, JKGAKPPGBNM, KCILPHNJDNG, JNKJEMLOGIJ, PCCIJIGIKCN, PKGPHHIGOBI, HFHOMLJFBOC,
				PODCNCJENDH, AINONHKKCHO, BJCGNJMIAIE, OJHKLEMNIHC, KFFHBIKGEID, HCCKIPLBONA, APBMNDJADMK, CNJCMPOMEFC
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

	private void BINEJBMJCJG()
	{
		BEDBAPOLDAA CS_0024_003C_003E8__locals9 = new BEDBAPOLDAA();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10612L);
		_ = dataById.IMBDBDFDNLH;
		PPFOGGEBJNC dataById2 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(dataById.IMBDBDFDNLH);
		CS_0024_003C_003E8__locals9.openTime = dataById2.ACFFDNHHDGH;
		CS_0024_003C_003E8__locals9.closeTime = dataById2.GINCOJIAGKC;
		FCLEHNNJKBK.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.openTime);
		HKFLMOFDFCG.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(HFHOMLJFBOC, DGBMPNDDDLK.NJBOAEMCFAO());
		MHCKECCEIAH.DCCGIKDBLPO(LJAKHEOKJEF).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.PNODDPLHCIC(10612u, CS_0024_003C_003E8__locals9.openTime, CS_0024_003C_003E8__locals9.closeTime, "{0}_OverSeaAnniversary1st_AnniversaryGachaFirstClick");
		};
		LDDFJLGJEOP(PHGNCFIBNIA, CS_0024_003C_003E8__locals9.closeTime, HFHOMLJFBOC, LJAKHEOKJEF);
	}

	[CompilerGenerated]
	private void DMBCBHINKHJ(GameObject PJIBLJBPEAO)
	{
		string platformUrl = ClientConfig.GetPlatformUrl("review_web_url");
		if (platformUrl == null)
		{
			LoggerHelper.Info("周年回顾的url为空！将尝试重新获取url");
			ClientConfig.TryRequireOssResUrl();
			return;
		}
		DGBMPNDDDLK.ADLLLHMNCIH("{0}_OverSeaAnniversary1st_AnniversaryAnniversaryReviewFirstClick");
		platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
		{
			HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
		}
		HNPDKPBBNJF.BOCNBCKMHOI(APBMNDJADMK, ECACABAAFDJ: false);
	}

	private void FEFOPEFIOBD()
	{
		CIBFOHAHIOO CS_0024_003C_003E8__locals13 = new CIBFOHAHIOO();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		if (ECONHHCAADL == null)
		{
			ECONHHCAADL = new RectTransform[5] { AFPADBOAHAO, FGCCFFDBBJN, FDKKNBJMHKG, GHELCFBJOLL, BGKJNDILDAD };
			NJGODCCABCI = new Animator[5] { FJKMHMBCLKK, DDJJFNODHFI, LEKEMBBACLM, MHGNDEEPNOD, JIALBOPOMBI };
			LAECBFFJPCB = new List<uint>(ECONHHCAADL.Length);
			EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10601L);
			NPAFHONJKKP nPAFHONJKKP = Singleton<OCBCFICHHNP>.Instance.ILGOFOHGOJN(dataById.IMBDBDFDNLH, 5u);
			LAECBFFJPCB.Add((uint)nPAFHONJKKP.ACFFDNHHDGH);
			EDMDMPHADHM dataById2 = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10607L);
			IONLBPFBHCB dataById3 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById2.KIGFCKJIJIA[0]);
			LAECBFFJPCB.Add((uint)dataById3.PJGLDKEOBNI);
			EDMDMPHADHM dataById4 = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10610L);
			IONLBPFBHCB dataById5 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById4.IMBDBDFDNLH);
			LAECBFFJPCB.Add((uint)dataById5.PJGLDKEOBNI);
			EDMDMPHADHM dataById6 = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10611L);
			IONLBPFBHCB dataById7 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById6.IMBDBDFDNLH);
			LAECBFFJPCB.Add((uint)dataById7.PJGLDKEOBNI);
			EDMDMPHADHM dataById8 = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10614L);
			IONLBPFBHCB dataById9 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById8.IMBDBDFDNLH);
			LAECBFFJPCB.Add((uint)dataById9.PJGLDKEOBNI);
		}
		uint num = DGBMPNDDDLK.BNDALANPANC();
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
		DGBMPNDDDLK.HKCHOIEFKMC(num2);
	}

	private void DFCJHJDFFKC()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DGBMPNDDDLK.INDFLIBKFDM(10611u, out var OCFEEOEPOME, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(MHGNDEEPNOD, HAKHMKADMOO, JNKJEMLOGIJ, HFLEEGINKEA);
		}
		if (IBAEECGFABM < OCFEEOEPOME && num >= OCFEEOEPOME)
		{
			MHGNDEEPNOD.SetInteger("Lock", 1);
		}
	}

	private void CEOMNLAMHCO()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(AINONHKKCHO, DGBMPNDDDLK.NKMLNKNHCPP());
		MHCKECCEIAH.DCCGIKDBLPO(KKONCCHEDLO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			PNODDPLHCIC(10615u, 0L, 0L, "{0}_OverSeaAnniversary1st_AnniversaryFirstPayFirstClick");
		};
	}

	private void OJIAGLAOIIC()
	{
		ANANCBHGNNL CS_0024_003C_003E8__locals9 = new ANANCBHGNNL();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(105L);
		CS_0024_003C_003E8__locals9.openTime = dataById.ACFFDNHHDGH;
		CS_0024_003C_003E8__locals9.closeTime = dataById.EIDLLAIHCCC;
		LEKPALILKAC.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.openTime);
		DOEPDIANMHN.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(HCCKIPLBONA, DGBMPNDDDLK.DNAIICBDGGK());
		MHCKECCEIAH.DCCGIKDBLPO(JJDLBKCAEEG).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.PNODDPLHCIC(10609u, CS_0024_003C_003E8__locals9.openTime, CS_0024_003C_003E8__locals9.closeTime, string.Empty);
		};
		LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10609L);
		LDDFJLGJEOP(BGKPIHNBECF, CS_0024_003C_003E8__locals9.closeTime, HCCKIPLBONA, JJDLBKCAEEG);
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

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		KDGIAPJPILI();
		BFINHOJDDMN();
		EKAJBBBHJBL();
		FGOGFOHAHFL();
		GBDHDIGALJM();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		LGBNJHKHIJO();
		MEDFHKJBFDK();
		KHDPDFNKAGP();
		EFHLLNFGOJN();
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

	private void MDHDCHECCPG()
	{
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(106L);
		if (dataById != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.JIPCEGJDGIF)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAnniversaryGlobal1stWelfarePanel);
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

	private void NBKJLKNBMFH()
	{
		uint oMBILOIJOBB = BOFAFLDDIEA();
		HNPDKPBBNJF.BOCNBCKMHOI(EIEFMOBPBKI, Singleton<OCBCFICHHNP>.Instance.PPMGLENPLHL(oMBILOIJOBB));
		HNPDKPBBNJF.BOCNBCKMHOI(JEANPEKGEHE, Singleton<OCBCFICHHNP>.Instance.OHBOILPDENG(oMBILOIJOBB));
	}

	private void JDJGKKHIGAK()
	{
		IFDIOFNIOPF CS_0024_003C_003E8__locals9 = new IFDIOFNIOPF();
		DGBMPNDDDLK.INDFLIBKFDM(10603u, out CS_0024_003C_003E8__locals9.openTime, out CS_0024_003C_003E8__locals9.closeTime);
		MKGBLPDCLLB.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.openTime);
		GEIHHFHELHH.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.closeTime);
		PEDPFLKMHED.text = HOMJKCMHFCE.OEFJKLGKDEC(750069, NJLJGIPKOMP.DPNHHMCGAOC((uint)CS_0024_003C_003E8__locals9.closeTime));
		HNPDKPBBNJF.BOCNBCKMHOI(IPLAIBMEFLP, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < CS_0024_003C_003E8__locals9.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(CHELGBKAGEL, DGBMPNDDDLK.KCBOKMAHHPG());
		LDDFJLGJEOP(IOCPFEOMLMA, CS_0024_003C_003E8__locals9.closeTime, CHELGBKAGEL, MMCFKFKPLKB);
		MHCKECCEIAH.DCCGIKDBLPO(MMCFKFKPLKB).onClick = (GameObject go) =>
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
				DGBMPNDDDLK.ADLLLHMNCIH("{0}_OverSeaAnniversary1st_AnniversaryThemeId2FirstClick");
				EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10603L);
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KNEMMMIOCAB);
			}
		};
	}

	private void HDEOFONAJPE(bool GAIJJOPAMIO = true, bool KHFCBHOHLFO = true)
	{
		LKJDMDFOAOA();
		GEDHGGEIFDB(KHFCBHOHLFO);
		KGJEJMJCACO(GAIJJOPAMIO);
		NBKJLKNBMFH();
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
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversaryGlobal1stRewardDialog, new JKPHNDMHIMP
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

	[CompilerGenerated]
	private void FKFAHJMFBFN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public PPBAAJPEOOI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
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

	private void PINGMKMJHLE(Vector2 OPADFCOKLIM)
	{
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object NAPOICNDPCB) =>
		{
			BEBNOIIDPLE();
		});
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

	private void PNMFKJDOMOK(GameObject PJIBLJBPEAO)
	{
		uint num = BOFAFLDDIEA();
		uint oAGOCGIFFLP = Singleton<OCBCFICHHNP>.Instance.GBJDEAKKHOL(num);
		EGPKPOGKHLC lCHDHKPOFMB = new EGPKPOGKHLC
		{
			FCMKJABEDAA = string.Empty,
			JDOAEINPJFL = num,
			OAGOCGIFFLP = oAGOCGIFFLP,
			OALOOBLNCEH = true,
			CAKAKIFAGDA = OCPANEDLPCK
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversaryGlobal1stWelfareDialog, lCHDHKPOFMB);
		OIIOOCMHDAO.AMFGFCBLEDG(3u, num);
	}

	private uint BOFAFLDDIEA()
	{
		return LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10601L).IMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void CGPCFLPEFCK(GameObject PJIBLJBPEAO)
	{
		PNODDPLHCIC(10615u, 0L, 0L, "{0}_OverSeaAnniversary1st_AnniversaryFirstPayFirstClick");
	}

	private void AIEOBKDKPJB()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DGBMPNDDDLK.INDFLIBKFDM(10606u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(MLPOLPEFNGP, HAKHMKADMOO, BJCGNJMIAIE, KOCHONJJFPL);
		}
	}

	private void LMFOPNLJLOP()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DGBMPNDDDLK.INDFLIBKFDM(10612u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(PHGNCFIBNIA, HAKHMKADMOO, HFHOMLJFBOC, LJAKHEOKJEF);
		}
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

	[CompilerGenerated]
	private void HCGFPAKEKOJ(GameObject PJIBLJBPEAO)
	{
		DGBMPNDDDLK.IHMFABCLMMA(!DGBMPNDDDLK.DLNHJDMLMDK());
		HNPDKPBBNJF.BOCNBCKMHOI(LHFGCONLPNM, DGBMPNDDDLK.DLNHJDMLMDK());
		PGCDLFJOLEL.JLMFMPLFJFL("DailyAnniversary", (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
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

	private void GBDHDIGALJM()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(LHFGCONLPNM, DGBMPNDDDLK.DLNHJDMLMDK());
		MHCKECCEIAH.DCCGIKDBLPO(AHBOPKJDIEK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DGBMPNDDDLK.IHMFABCLMMA(!DGBMPNDDDLK.DLNHJDMLMDK());
			HNPDKPBBNJF.BOCNBCKMHOI(LHFGCONLPNM, DGBMPNDDDLK.DLNHJDMLMDK());
			PGCDLFJOLEL.JLMFMPLFJFL("DailyAnniversary", (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		};
		BEBNOIIDPLE();
		FEFOPEFIOBD();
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
		HNPDKPBBNJF.BOCNBCKMHOI(CNJCMPOMEFC, DGBMPNDDDLK.NOILPNJKCHE());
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

	private void ILIAFGBJKCO()
	{
		KFJELEAMAJP CS_0024_003C_003E8__locals10 = new KFJELEAMAJP();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		DGBMPNDDDLK.INDFLIBKFDM(10608u, out CS_0024_003C_003E8__locals10.openTime, out CS_0024_003C_003E8__locals10.closeTime);
		LBNGFKEOAEB.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.openTime);
		BLDKINLIOOF.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(PKGPHHIGOBI, DGBMPNDDDLK.KCMJJLLADOJ());
		MHCKECCEIAH.DCCGIKDBLPO(EFHIKPBGMBH).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.PNODDPLHCIC(10608u, CS_0024_003C_003E8__locals10.openTime, CS_0024_003C_003E8__locals10.closeTime, "{0}_OverSeaAnniversary1st_AnniversarySkinFirstClick");
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10608L);
		LDDFJLGJEOP(LJJDOBGMPLA, CS_0024_003C_003E8__locals10.closeTime, PKGPHHIGOBI, EFHIKPBGMBH, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals10.openTime && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH));
	}

	private void GPJACDFJMJL()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DGBMPNDDDLK.INDFLIBKFDM(10602u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(FDAMKEGJKFN, HAKHMKADMOO, MIJEGKPIOBK, APGILCCMHOE);
		}
		HNPDKPBBNJF.BOCNBCKMHOI(PFNGPLADBLO, num < HAKHMKADMOO);
		BDMOONJHGLO.text = HOMJKCMHFCE.OEFJKLGKDEC(750069, NJLJGIPKOMP.DPNHHMCGAOC((uint)HAKHMKADMOO));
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
		LMPODLLMGGE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgCake");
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
		MMCFKFKPLKB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ActivityTheme2");
		CHELGBKAGEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityTheme2RedPoint");
		PEDPFLKMHED = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityTheme2Countdown");
		MKGBLPDCLLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityTheme2Time1");
		GEIHHFHELHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityTheme2Time2");
		JKGAKPPGBNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LobbyJumpRedPoint");
		HNOHBEDLLNO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyJump");
		KCILPHNJDNG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sign1RedPoint");
		DDDNAFJOACF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign1OpenTime");
		HLLGKKKIACO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign1CloseTime");
		GBLNENDJJMM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sign1");
		HFLEEGINKEA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sign2");
		JNKJEMLOGIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sign2RedPoint");
		DCGGFHMEECK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign2OpenTime");
		HCBJHLDHPKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign2CloseTime");
		JLEJDDBBKLL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sign3");
		MLEACAOAGMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign3OpenTime");
		LANOBFJCOAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign3CloseTime");
		PCCIJIGIKCN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sign3RedPoint");
		MHGNDEEPNOD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Sign2");
		JIALBOPOMBI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Sign3");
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
		IOCPFEOMLMA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ActivityTheme2");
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
		JJDLBKCAEEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Lobby");
		HCCKIPLBONA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LobbyRedPoint");
		LEKPALILKAC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LobbyOpenTime");
		DOEPDIANMHN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LobbyCloseTime");
		BGKPIHNBECF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Lobby");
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
		GHELCFBJOLL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sign2");
		BGKJNDILDAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sign3");
		FDKKNBJMHKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AcGacha");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		LHCHMIEBCOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCakeTime");
		JJJNHCBCKDM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ImgCake");
		PFNGPLADBLO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityTheme1Countdown");
		IPLAIBMEFLP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityTheme2Countdown");
		MAKCMMFHBON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WorldBossReady");
		MIDMMDNFMJN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CakeRewardItem1");
		JHMNOABMMIF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CakeRewardItem2");
	}

	private void ENLMLAGPEBK()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(APBMNDJADMK, DGBMPNDDDLK.ECHMCOFPAID());
		MHCKECCEIAH.DCCGIKDBLPO(LOMGBCPBHJO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			string platformUrl = ClientConfig.GetPlatformUrl("review_web_url");
			if (platformUrl == null)
			{
				LoggerHelper.Info("周年回顾的url为空！将尝试重新获取url");
				ClientConfig.TryRequireOssResUrl();
			}
			else
			{
				DGBMPNDDDLK.ADLLLHMNCIH("{0}_OverSeaAnniversary1st_AnniversaryAnniversaryReviewFirstClick");
				platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
				if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
				{
					HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
				}
				HNPDKPBBNJF.BOCNBCKMHOI(APBMNDJADMK, ECACABAAFDJ: false);
			}
		};
	}

	private void ENPGODLLIJF()
	{
		BENKNOFIANI CS_0024_003C_003E8__locals9 = new BENKNOFIANI();
		DGBMPNDDDLK.INDFLIBKFDM(10602u, out CS_0024_003C_003E8__locals9.openTime, out CS_0024_003C_003E8__locals9.closeTime);
		MHPCNJPLELB.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.openTime);
		EJLPBKFODNH.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals9.closeTime);
		BDMOONJHGLO.text = HOMJKCMHFCE.OEFJKLGKDEC(750069, NJLJGIPKOMP.DPNHHMCGAOC((uint)CS_0024_003C_003E8__locals9.closeTime));
		HNPDKPBBNJF.BOCNBCKMHOI(PFNGPLADBLO, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < CS_0024_003C_003E8__locals9.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(MIJEGKPIOBK, DGBMPNDDDLK.DEDPHNPMMHC());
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
				DGBMPNDDDLK.ADLLLHMNCIH("{0}_OverSeaAnniversary1st_AnniversaryThemeId1FirstClick");
				EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10602L);
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KNEMMMIOCAB);
			}
		};
	}

	private void KGMGGAKIALP()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(42001u, JIAAHFGJPKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42002u, GFDDOEBKINI);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(106L);
		JPBMFGEAMGP.text = OOIIANCJLMP((uint)dataById.ACFFDNHHDGH);
		EPCMCNEONAM.text = OOIIANCJLMP((uint)dataById.EIDLLAIHCCC);
		LMENDEHAAFE.content.anchoredPosition = Vector2.zero;
		LMENDEHAAFE.onValueChanged.AddListener(PINGMKMJHLE);
		ECIGPHDPBCN();
	}

	private void COKCHFFIBHE(GameObject PJIBLJBPEAO)
	{
		if (!float.IsFinite(null))
		{
			throw new ArithmeticException();
		}
		/*Error near IL_0002: Unknown opcode: 0xC8*/;
	}

	private void CGHCIMIIGKM()
	{
		CFJMEMAHELP CS_0024_003C_003E8__locals10 = new CFJMEMAHELP();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		DGBMPNDDDLK.INDFLIBKFDM(10606u, out CS_0024_003C_003E8__locals10.openTime, out CS_0024_003C_003E8__locals10.closeTime);
		NPCIGHMFIBA.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.openTime);
		EODBAJDNLEM.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals10.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(BJCGNJMIAIE, DGBMPNDDDLK.CGAKFKOBAMN());
		MHCKECCEIAH.DCCGIKDBLPO(KOCHONJJFPL).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.PNODDPLHCIC(10606u, CS_0024_003C_003E8__locals10.openTime, CS_0024_003C_003E8__locals10.closeTime, "{0}_OverSeaAnniversary1st_AnniversaryDelaySignFirstClick");
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10606L);
		bool flag = Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH);
		LDDFJLGJEOP(MLPOLPEFNGP, CS_0024_003C_003E8__locals10.closeTime, BJCGNJMIAIE, KOCHONJJFPL, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals10.openTime && !flag);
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
			ONBNNGEMDLN CS_0024_003C_003E8__locals4 = new ONBNNGEMDLN();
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

	private void KDGIAPJPILI()
	{
		HDEOFONAJPE(GAIJJOPAMIO: false, KHFCBHOHLFO: false);
	}

	private void PMMBFAJFIIB(GameObject PJIBLJBPEAO)
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10616L);
		if (Singleton<MLNAEGGEIGI>.Instance.KKEACBCCELD(dataById.IMBDBDFDNLH))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(990006));
			return;
		}
		IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById.IMBDBDFDNLH);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById2.PJGLDKEOBNI)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750070));
			return;
		}
		if (num >= dataById2.DPNEGCDHJHI)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(750071));
			return;
		}
		HELKEILIGGJ hELKEILIGGJ = new HELKEILIGGJ();
		hELKEILIGGJ.EGMMPPMFOHG = dataById.IMBDBDFDNLH;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hELKEILIGGJ, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, EKAJBBBHJBL);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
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
			MOBGCOBLHAD();
			ICMHALDMLIN();
			DFCJHJDFFKC();
			OMGHKHIHNEC();
			PDKAJFMIBLO();
			LMFOPNLJLOP();
			DDOBCDCBGIH();
			AIEOBKDKPJB();
			AOINAAOFKPD();
			BHODLNFOIBP();
			MDHDCHECCPG();
			IBAEECGFABM = num;
		}
	}

	protected override void FALCDMCOLAO()
	{
		KGMGGAKIALP();
		base.FALCDMCOLAO();
		DGBMPNDDDLK.HKCHOIEFKMC(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		LMENDEHAAFE.onValueChanged.RemoveListener(PINGMKMJHLE);
		EFAIGMCHBIF?.OFCHJEBIIKP();
		LFJCBEKKDGD?.OFCHJEBIIKP();
	}

	private void FGOGFOHAHFL()
	{
		OBEGGMPGIJG CS_0024_003C_003E8__locals13 = new OBEGGMPGIJG();
		CS_0024_003C_003E8__locals13.anniversaryCfg = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10607L);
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
		DGBMPNDDDLK.INDFLIBKFDM(10608u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(LJJDOBGMPLA, HAKHMKADMOO, PKGPHHIGOBI, EFHIKPBGMBH);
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

	private void BFINHOJDDMN()
	{
		ENPGODLLIJF();
		JDJGKKHIGAK();
		FGHMCEPMLJM();
		GLCJEBECJKN();
		NABACAGKPHK();
		GGIOIEDLLBF();
		ILIAFGBJKCO();
		BINEJBMJCJG();
		FNLALCFBBPN();
		CEOMNLAMHCO();
		CGHCIMIIGKM();
		LJIOAHNHKGM();
		OJIAGLAOIIC();
		ENLMLAGPEBK();
	}

	[CompilerGenerated]
	private void IAJDEAKBEJM(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, EKAJBBBHJBL);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private void ICMHALDMLIN()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DGBMPNDDDLK.INDFLIBKFDM(10605u, out var _, out var HAKHMKADMOO);
		if (IBAEECGFABM < HAKHMKADMOO && num >= HAKHMKADMOO)
		{
			LDDFJLGJEOP(DKHEHBCOINM, HAKHMKADMOO, KCILPHNJDNG, GBLNENDJJMM);
		}
	}

	private void EKAJBBBHJBL()
	{
		DGBMPNDDDLK.INDFLIBKFDM(10616u, out var OCFEEOEPOME, out var HAKHMKADMOO);
		CBFFEEDOGJC.text = OOIIANCJLMP((uint)OCFEEOEPOME);
		AOGFODGBBBO.text = OOIIANCJLMP((uint)HAKHMKADMOO);
		HNPDKPBBNJF.BOCNBCKMHOI(OJHKLEMNIHC, DGBMPNDDDLK.CFBBINCLJOF());
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10616L);
		if (Singleton<MLNAEGGEIGI>.Instance.KKEACBCCELD(dataById.IMBDBDFDNLH))
		{
			DOFJFEOHNID.SetBool("Claim", value: true);
		}
		else
		{
			DOFJFEOHNID.SetBool("Claim", value: false);
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= HAKHMKADMOO)
			{
				LBEMLMCNEHC.interactable = false;
				DOFJFEOHNID.SetBool("Finish", value: true);
			}
			else
			{
				LBEMLMCNEHC.interactable = true;
				DOFJFEOHNID.SetBool("Finish", value: false);
			}
		}
		MHCKECCEIAH.DCCGIKDBLPO(LBEMLMCNEHC).onClick = PMMBFAJFIIB;
	}

	private void LJIOAHNHKGM()
	{
		BNGFBBIAPHI CS_0024_003C_003E8__locals11 = new BNGFBBIAPHI();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		DGBMPNDDDLK.INDFLIBKFDM(10610u, out CS_0024_003C_003E8__locals11.openTime, out CS_0024_003C_003E8__locals11.closeTime);
		JEBEDKKHFLI.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.openTime);
		HEBPFHDNLEJ.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals11.closeTime);
		HNPDKPBBNJF.BOCNBCKMHOI(KFFHBIKGEID, DGBMPNDDDLK.GJHNCHELCEF());
		MHCKECCEIAH.DCCGIKDBLPO(AOAMOBFHIBH).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.PNODDPLHCIC(10610u, CS_0024_003C_003E8__locals11.openTime, CS_0024_003C_003E8__locals11.closeTime, "{0}_OverSeaAnniversary1st_AnniversaryAcGachaFirstClick");
		};
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10610L);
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		DGBMPNDDDLK.HKCHOIEFKMC(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	private void GFDDOEBKINI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NDGADHNCFDH = true;
		if (GDDOOGEMAML)
		{
			GNOJGKBAPPN();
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
}
