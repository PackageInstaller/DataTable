using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Sirenix.Utilities;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MHOBOHLHCGA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class AOHPPDKLCAH
	{
		public KPNNKECJIHH sheetItem;

		public MHOBOHLHCGA _003C_003E4__this;

		internal void BDLIEIKCLEK(GameObject go)
		{
			_003C_003E4__this.NIIPPPBGOBK(sheetItem.KOKKEMABOMA);
		}

		public AOHPPDKLCAH()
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
	private sealed class AAODODOHEJG
	{
		public int index;

		public MHOBOHLHCGA _003C_003E4__this;

		public Transform prefab;

		public KJGJNJCAAPF data;

		public Action<object> _003C_003E9__1;

		internal void EHCJLNFPEIC(object o)
		{
			if (index >= _003C_003E4__this.KENJPPOGHAN.Count)
			{
				MAJKOGEDMKP CS_0024_003C_003E8__locals8 = new MAJKOGEDMKP();
				CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1 = this;
				Transform transform = UnityEngine.Object.Instantiate(prefab, _003C_003E4__this.MPLFOKIMHHN.transform);
				CS_0024_003C_003E8__locals8.item = new PDEAFPOPEHD(transform.transform);
				CS_0024_003C_003E8__locals8.item.MHCBHMHCEJC(data.IHCHOJFOAAJ, data.FGEANDDHBBM.EFBNCCHMFCE);
				CS_0024_003C_003E8__locals8.item.GJAAJCJAKJJ(data.IDHNKHMOEHN);
				CS_0024_003C_003E8__locals8.item.JOPOBCPDHCB((GameObject go) =>
				{
					CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals8.item.DLLNHEHNJLO);
				});
				_003C_003E4__this.KENJPPOGHAN.Add(CS_0024_003C_003E8__locals8.item);
			}
			if (index == _003C_003E4__this.KNJKHLBABDD.Count - 1)
			{
				_003C_003E4__this.JANJCJEIHJC(_003C_003E4__this.KNJPONDCHPI);
				_003C_003E4__this.HJFOIOKPJOL = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(_003C_003E4__this.NFFDMICKFJH, (object obj) =>
				{
					_003C_003E4__this.JMIMJLGFKGJ();
				});
			}
			else
			{
				_003C_003E4__this.IKFPPIGDEEL(index + 1, prefab);
			}
		}

		internal void DPKFBDEMJJA(object o1)
		{
			_003C_003E4__this.JMIMJLGFKGJ();
		}

		public AAODODOHEJG()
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
	private sealed class MAJKOGEDMKP
	{
		public PDEAFPOPEHD item;

		public AAODODOHEJG CS_0024_003C_003E8__locals1;

		internal void EAJKKAMPAMH(GameObject go)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.JANJCJEIHJC(item.DLLNHEHNJLO);
		}

		public MAJKOGEDMKP()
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
	private sealed class PDINDLCAJBD
	{
		public Action action;

		public PDINDLCAJBD()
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

		internal void HMKEJLAHEPE()
		{
			action?.Invoke();
		}
	}

	public uint EAKNNIGAPIP = 1u;

	private int NFFDMICKFJH = 1;

	private uint KNJPONDCHPI;

	private uint NNOKBMLDDJG;

	private uint GIDJNFJGPDJ;

	private ELFHGMIKNKC KMPKOHMBMDN;

	private ELFHGMIKNKC HJFOIOKPJOL;

	private RectTransform EPKGJKOCCHB;

	private List<KPNNKECJIHH> EJBIGDCKJMA = new List<KPNNKECJIHH>();

	private Dictionary<uint, RectTransform> MFEODMOIOGL = new Dictionary<uint, RectTransform>();

	private List<PDEAFPOPEHD> KENJPPOGHAN = new List<PDEAFPOPEHD>();

	private List<KJGJNJCAAPF> KNJKHLBABDD = new List<KJGJNJCAAPF>();

	private Dictionary<uint, OGCELHEDEOL> JMMOILKCJAJ = new Dictionary<uint, OGCELHEDEOL>();

	private Dictionary<uint, FJEFNFEBJGF> KCEMDDNLMBM = new Dictionary<uint, FJEFNFEBJGF>();

	private LuaBindingNew EBPOFLJGDIC;

	private Animator EOBHELMIIEL;

	private Button FHLOAEECOAM;

	private Button KEMBODFIGIC;

	private VerticalLayoutGroup PNCGHFIDPEC;

	private VerticalLayoutGroup MPLFOKIMHHN;

	private RectTransform ELNIFPGLPPO;

	private RectTransform HJACHMMDFAL;

	private RectTransform KDFOMLPDHHC;

	private RectTransform BBFDEMKFCGN;

	private RectTransform ANLLEKIDLMO;

	private SuperGridScrollerController GOHHAFLNAGG;

	private RectTransform HFGHFMJGDEH;

	private Text CNEMNLLFAKK;

	private Text ALECGJNLLNK;

	private RectTransform EKAHKLJGJJD;

	private RectTransform GCAAJDMBIIJ;

	private RectTransform JBDKODENGBH;

	private RectTransform PMHJJPOIMJG;

	private Text OCCBMGHNOMO;

	private CanvasGroup EDENNFNIDMH;

	private CanvasGroup KBBJIFDPGGI;

	private CanvasGroup KHEDHHGPHFE;

	private LayoutElement DMDBMNKNEBE;

	private MonoScrollerFadeManager KKNIDHHIFGI;

	private RectTransform NOPLOGOJCOJ;

	private RectTransform CDLLMMIIILF;

	private RectTransform GOLNEOABJBA;

	private RectTransform APLNLJJMNLF;

	private GFButton FFMKDNNFBBH;

	private RectTransform GFENHIMBNPI;

	private Button HBGJGFFBIHF;

	private RectTransform PBOEFEJFKNJ;

	private Button HKPLDKGHDFM;

	private AutoScrollFade APFKKCIFIAE;

	private RectTransform NDEOEFIFHPK;

	private RectTransform HBJOOEGJGMF;

	private RectTransform BGENOGDDJCD;

	private RectTransform BBEHELNDNFD;

	private RectTransform HKBALBGAEGG;

	private CanvasGroup CDCKKBAGCJH;

	private CanvasGroup AEDADPPOBEK;

	private Button JMNPACAMFPH;

	private RectTransform JOCLBMIICHJ;

	private ScrollRect PGAKGONCCPB;

	private Text CELEOBIMJCP;

	private RectTransform LKKHCMIMDJF;

	private RectTransform DFDNNPEIOIG;

	public void LEAFIDEGJOA(bool KGLHBNLBMMA)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(OCCBMGHNOMO, KGLHBNLBMMA);
	}

	private void KBCEJAALPKC(GameObject LLJMDMEOLKJ)
	{
		if (!JMMOILKCJAJ.TryGetValue(GIDJNFJGPDJ, out var value))
		{
			return;
		}
		if (value is HKKFAGAKEHK)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ModAutoLock))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryWeaponPartsLockingPanel);
				return;
			}
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(33004L);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById));
			}
		}
		else
		{
			if (!(value is KDHFDJANAPP))
			{
				return;
			}
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.StorageRemouldingPattern))
			{
				Singleton<LIKELBFEHGG>.Instance.NINBJDBCCKI();
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryRemouldChipLockingPanel);
				return;
			}
			MLKDHFOFLBM dataById2 = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(17009L);
			if (dataById2 != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById2));
			}
		}
	}

	public void NFFCHAAKGHF(bool KGLHBNLBMMA)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(GOLNEOABJBA, KGLHBNLBMMA);
		HNPDKPBBNJF.BOCNBCKMHOI(GFENHIMBNPI, KGLHBNLBMMA);
	}

	public PDEAFPOPEHD NPLJOKKGMOH(uint DLLNHEHNJLO)
	{
		foreach (PDEAFPOPEHD item in KENJPPOGHAN)
		{
			if (item.DLLNHEHNJLO == DLLNHEHNJLO)
			{
				return item;
			}
		}
		return null;
	}

	public Transform JKJIPOOHDMK(out Transform NMMILDIJDLE)
	{
		NMMILDIJDLE = PNCGHFIDPEC.transform;
		return PNCGHFIDPEC.GetComponent<ScrollListChild>().childItem;
	}

	public void EEGAJKHOFHG(bool KGLHBNLBMMA)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(ANLLEKIDLMO, ECACABAAFDJ: true);
		ANLLEKIDLMO.localPosition = (KGLHBNLBMMA ? Vector3.zero : new Vector3(0f, 3000f, 0f));
	}

	public Transform FKLCNELGPAG(out Transform NMMILDIJDLE)
	{
		NMMILDIJDLE = HKBALBGAEGG.transform;
		return HKBALBGAEGG.GetComponent<ScrollListChild>().childItem;
	}

	private FJEFNFEBJGF NFANCPCDMEK(uint IECNHDFLHMK)
	{
		FJEFNFEBJGF fJEFNFEBJGF = null;
		if (IECNHDFLHMK != 1 && IECNHDFLHMK == 3)
		{
			fJEFNFEBJGF = new HHPKLCPINJO(this, IECNHDFLHMK, AEDADPPOBEK);
		}
		KCEMDDNLMBM.Add(IECNHDFLHMK, fJEFNFEBJGF);
		return fJEFNFEBJGF;
	}

	public void NCJLKIDMCGP(ulong EICKOKPLAJM)
	{
	}

	public KPNNKECJIHH KHIMPDDNLJL(uint IHCHOJFOAAJ)
	{
		foreach (KPNNKECJIHH item in EJBIGDCKJMA)
		{
			if (item.KOKKEMABOMA == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	public void EGDMNGCHBJI(ulong CJJKMPMJOGB)
	{
	}

	public void JNGLCPPIGOE()
	{
		GOHHAFLNAGG.NDHGHLJMJKB = 0;
	}

	protected override void HEKGDJBHLCE()
	{
		CADMIGPKNIM();
		JMIMJLGFKGJ();
	}

	private void IKFPPIGDEEL(int JFDBEBMJNEE, Transform JOKHGFMKLHL)
	{
		AAODODOHEJG CS_0024_003C_003E8__locals34 = new AAODODOHEJG();
		CS_0024_003C_003E8__locals34.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals34._003C_003E4__this = this;
		CS_0024_003C_003E8__locals34.prefab = JOKHGFMKLHL;
		CS_0024_003C_003E8__locals34.data = KNJKHLBABDD.get_Item(CS_0024_003C_003E8__locals34.index);
		if (CS_0024_003C_003E8__locals34.data == null)
		{
			return;
		}
		KMPKOHMBMDN = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(NFFDMICKFJH, (object o) =>
		{
			if (CS_0024_003C_003E8__locals34.index >= CS_0024_003C_003E8__locals34._003C_003E4__this.KENJPPOGHAN.Count)
			{
				MAJKOGEDMKP CS_0024_003C_003E8__locals33 = new MAJKOGEDMKP();
				CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals34;
				Transform transform = UnityEngine.Object.Instantiate(CS_0024_003C_003E8__locals34.prefab, CS_0024_003C_003E8__locals34._003C_003E4__this.MPLFOKIMHHN.transform);
				CS_0024_003C_003E8__locals33.item = new PDEAFPOPEHD(transform.transform);
				CS_0024_003C_003E8__locals33.item.MHCBHMHCEJC(CS_0024_003C_003E8__locals34.data.IHCHOJFOAAJ, CS_0024_003C_003E8__locals34.data.FGEANDDHBBM.EFBNCCHMFCE);
				CS_0024_003C_003E8__locals33.item.GJAAJCJAKJJ(CS_0024_003C_003E8__locals34.data.IDHNKHMOEHN);
				CS_0024_003C_003E8__locals33.item.JOPOBCPDHCB((GameObject go) =>
				{
					CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals1._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals33.item.DLLNHEHNJLO);
				});
				CS_0024_003C_003E8__locals34._003C_003E4__this.KENJPPOGHAN.Add(CS_0024_003C_003E8__locals33.item);
			}
			if (CS_0024_003C_003E8__locals34.index == CS_0024_003C_003E8__locals34._003C_003E4__this.KNJKHLBABDD.Count - 1)
			{
				CS_0024_003C_003E8__locals34._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals34._003C_003E4__this.KNJPONDCHPI);
				CS_0024_003C_003E8__locals34._003C_003E4__this.HJFOIOKPJOL = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(CS_0024_003C_003E8__locals34._003C_003E4__this.NFFDMICKFJH, (object obj) =>
				{
					CS_0024_003C_003E8__locals34._003C_003E4__this.JMIMJLGFKGJ();
				});
			}
			else
			{
				CS_0024_003C_003E8__locals34._003C_003E4__this.IKFPPIGDEEL(CS_0024_003C_003E8__locals34.index + 1, CS_0024_003C_003E8__locals34.prefab);
			}
		});
	}

	public void NFOJOEBOLNA(int JFDBEBMJNEE, bool IBNEEGGFFAD = true, Action ECEEOMFCHKE = null, KKGKDMCGNMO LCBOIIFIONF = KKGKDMCGNMO.Start)
	{
		GOHHAFLNAGG.CHMBEHKCGJE(JFDBEBMJNEE, IBNEEGGFFAD, ECEEOMFCHKE, LCBOIIFIONF);
	}

	private void NIIPPPBGOBK(uint IECNHDFLHMK)
	{
		if ((long)MGGCPEDCKBF.BAMEBCGDEFN != IECNHDFLHMK && IECNHDFLHMK != 0 && LKPKEOCIFAI.DKGLBPPPLLO.GetDataById(IECNHDFLHMK) != null)
		{
			GOHHAFLNAGG.JDMHGECDCBO();
			GOHHAFLNAGG.ACJOBJIEFBO();
			if (MGGCPEDCKBF.BAMEBCGDEFN > (MGGCPEDCKBF.HMDAGDOLPAP)0)
			{
				KHIMPDDNLJL((uint)MGGCPEDCKBF.BAMEBCGDEFN)?.GHFBIPNAGJM(NGADOECMJMP: true);
			}
			KPNNKECJIHH kPNNKECJIHH = KHIMPDDNLJL(IECNHDFLHMK);
			if (kPNNKECJIHH != null)
			{
				MGGCPEDCKBF.BAMEBCGDEFN = (MGGCPEDCKBF.HMDAGDOLPAP)IECNHDFLHMK;
				kPNNKECJIHH.GHFBIPNAGJM(NGADOECMJMP: false);
				AMBLAMNADHO(IECNHDFLHMK);
			}
		}
	}

	public void JMHDNEKCGIL(string EFAOABPGIJN)
	{
		OCCBMGHNOMO.text = EFAOABPGIJN;
	}

	public MHOBOHLHCGA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM is uint[])
		{
			uint[] array = BLBAOLKJKLI.CEGOMBCLFEM as uint[];
			KNJPONDCHPI = array[0];
		}
		else
		{
			KNJPONDCHPI = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
		}
	}

	public void IJLCPDBIFMK(Action<LoopGridViewItem> FNDPOPNPFMI, Action<int, LoopGridViewItem> PLPAJEHLGFB)
	{
		GOHHAFLNAGG.FNDPOPNPFMI = FNDPOPNPFMI;
		GOHHAFLNAGG.PLPAJEHLGFB = PLPAJEHLGFB;
	}

	public void LAKNIAHDNPB(string EFAOABPGIJN)
	{
		CELEOBIMJCP.text = EFAOABPGIJN;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		JMIMJLGFKGJ();
		if (JMMOILKCJAJ.TryGetValue(GIDJNFJGPDJ, out var value))
		{
			value?.LCLBPPALKCI();
			ACEEMPMBICI(value);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HNPDKPBBNJF.BOCNBCKMHOI(JBDKODENGBH, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(GCAAJDMBIIJ, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(PMHJJPOIMJG, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(APLNLJJMNLF, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(CDLLMMIIILF, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(GOLNEOABJBA, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(GFENHIMBNPI, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(ANLLEKIDLMO, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(HBGJGFFBIHF, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(JOCLBMIICHJ, ECACABAAFDJ: false);
		LuaBindingNew component = JMNPACAMFPH.GetComponent<LuaBindingNew>();
		EPKGJKOCCHB = component.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HJOMJBKODMC();
		MFEODMOIOGL.Add(1u, NDEOEFIFHPK);
		MFEODMOIOGL.Add(3u, HBJOOEGJGMF);
		OOJOBKNMLJM();
		uint kNJPONDCHPI = 1u;
		if (LKPKEOCIFAI.NKKBHFIHHPH.Count > 0)
		{
			kNJPONDCHPI = LKPKEOCIFAI.NKKBHFIHHPH.GetDataByIndex(0).IHCHOJFOAAJ;
		}
		if (KNJPONDCHPI == 0)
		{
			KNJPONDCHPI = kNJPONDCHPI;
		}
		NGIKAGBBJMJ();
	}

	public void LEIOLHOIMBN()
	{
		KKNIDHHIFGI.NFJLLNCJIPI();
	}

	public void JMIMJLGFKGJ()
	{
		for (int i = 0; i < KENJPPOGHAN.Count; i++)
		{
			KENJPPOGHAN.get_Item(i).LIECKMJFODD((KENJPPOGHAN.get_Item(i).DLLNHEHNJLO == 4 && Singleton<EEDEOLNDCFF>.Instance.EMPEKMKALPI() != 0) || (KENJPPOGHAN.get_Item(i).DLLNHEHNJLO == 9 && Singleton<EEDEOLNDCFF>.Instance.CNLLMEHHMLG() != 0) || (KENJPPOGHAN.get_Item(i).DLLNHEHNJLO == 6 && Singleton<PCJKIFLOMPO>.Instance.FIHBBJAHPIM()) || (KENJPPOGHAN.get_Item(i).DLLNHEHNJLO == 11 && Singleton<OCOKBDONLOK>.Instance.ANDGHMIDOBB()) || (KENJPPOGHAN.get_Item(i).DLLNHEHNJLO == 12 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.RemouldingPattern) && Singleton<LIKELBFEHGG>.Instance.LCBEODAECNI()));
		}
	}

	public void BDIBGPCBLAC(bool KGLHBNLBMMA)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(HJACHMMDFAL, ECACABAAFDJ: true);
		HJACHMMDFAL.localPosition = (KGLHBNLBMMA ? Vector3.zero : new Vector3(0f, 3000f, 0f));
	}

	public void JIEDEFFGOIN(bool KGLHBNLBMMA)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(CELEOBIMJCP, KGLHBNLBMMA);
	}

	public void CPOPOICFLFE(bool NMBFAHLNFFF, Action EKKHGACDHMG)
	{
		PDINDLCAJBD CS_0024_003C_003E8__locals2 = new PDINDLCAJBD();
		CS_0024_003C_003E8__locals2.action = EKKHGACDHMG;
		if (NMBFAHLNFFF)
		{
			KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
			KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, () =>
			{
				CS_0024_003C_003E8__locals2.action?.Invoke();
			});
		}
		else
		{
			KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
			KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, FHLOAEECOAM);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (KMPKOHMBMDN != null)
		{
			KMPKOHMBMDN.OFCHJEBIIKP();
			KMPKOHMBMDN = null;
		}
		if (HJFOIOKPJOL != null)
		{
			HJFOIOKPJOL.OFCHJEBIIKP();
			HJFOIOKPJOL = null;
		}
		for (int i = 0; i < KENJPPOGHAN.Count; i++)
		{
			KENJPPOGHAN.get_Item(i).MHEEICBDOEE();
			KENJPPOGHAN.set_Item(i, (PDEAFPOPEHD)null);
		}
		for (int j = 0; j < EJBIGDCKJMA.Count; j++)
		{
			EJBIGDCKJMA.get_Item(j).MHEEICBDOEE();
			EJBIGDCKJMA.set_Item(j, (KPNNKECJIHH)null);
		}
		MFEODMOIOGL.Clear();
		KCEMDDNLMBM.ForEach((KeyValuePair<uint, FJEFNFEBJGF> item) =>
		{
			item.Value?.MHEEICBDOEE();
		});
		KCEMDDNLMBM.Clear();
		JMMOILKCJAJ.TryGetValue(GIDJNFJGPDJ, out var value);
		value?.ENGADFKMDHK();
		JMMOILKCJAJ.ForEach((KeyValuePair<uint, OGCELHEDEOL> item) =>
		{
			item.Value?.MHEEICBDOEE();
		});
		JMMOILKCJAJ.Clear();
		JNGLCPPIGOE();
	}

	private void NGIKAGBBJMJ()
	{
		ScrollListChild component = MPLFOKIMHHN.GetComponent<ScrollListChild>();
		KNJKHLBABDD = LKPKEOCIFAI.NKKBHFIHHPH.GetList();
		KNJKHLBABDD.Sort((KJGJNJCAAPF a, KJGJNJCAAPF b) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xB0*/;
		});
		IKFPPIGDEEL(0, component.childItem);
		HNPDKPBBNJF.BOCNBCKMHOI(KDFOMLPDHHC, ECACABAAFDJ: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		FHLOAEECOAM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BackItem");
		KEMBODFIGIC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_HomeItem");
		PNCGHFIDPEC = EBPOFLJGDIC.GMBACJEEACH<VerticalLayoutGroup>("mContent_Item");
		MPLFOKIMHHN = EBPOFLJGDIC.GMBACJEEACH<VerticalLayoutGroup>("mContent_Tab");
		ELNIFPGLPPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mList_Item");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
		KDFOMLPDHHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftMobile");
		BBFDEMKFCGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftPC");
		ANLLEKIDLMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Other");
		GOHHAFLNAGG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualListEx_List");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		CNEMNLLFAKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Total");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EKAHKLJGJJD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnScreenOther");
		GCAAJDMBIIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DecomposeRoot");
		JBDKODENGBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BottomOther");
		PMHJJPOIMJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OwnNumRoot");
		OCCBMGHNOMO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EmptyOther");
		EDENNFNIDMH = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_List");
		KBBJIFDPGGI = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Other");
		KHEDHHGPHFE = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Item");
		DMDBMNKNEBE = EBPOFLJGDIC.GMBACJEEACH<LayoutElement>("mLayoutElement_List");
		KKNIDHHIFGI = EBPOFLJGDIC.GMBACJEEACH<MonoScrollerFadeManager>("mFade_ItemContent");
		NOPLOGOJCOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPartsType");
		CDLLMMIIILF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPartsSuit");
		GOLNEOABJBA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrTalentList");
		APLNLJJMNLF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartsTypeRoot");
		FFMKDNNFBBH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Decompose");
		GFENHIMBNPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TalentImgLine");
		HBGJGFFBIHF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Compose");
		PBOEFEJFKNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPartsType");
		HKPLDKGHDFM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Desc");
		APFKKCIFIAE = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade");
		NDEOEFIFHPK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRepository");
		HBJOOEGJGMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCompose");
		BGENOGDDJCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TabModeList");
		BBEHELNDNFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SheetItemContent");
		HKBALBGAEGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ComposeContent");
		CDCKKBAGCJH = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GrpRepository");
		AEDADPPOBEK = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GrpCompose");
		JMNPACAMFPH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Locking");
		JOCLBMIICHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnCompose");
		PGAKGONCCPB = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_TabList");
		CELEOBIMJCP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EmptyItem");
		LKKHCMIMDJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BottomItem");
		DFDNNPEIOIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnScreenItem");
	}

	private void OOJOBKNMLJM()
	{
		EJBIGDCKJMA.Clear();
		ScrollListChild component = BBEHELNDNFD.GetComponent<ScrollListChild>();
		List<IMGPMIBBOPL> list = LKPKEOCIFAI.DKGLBPPPLLO.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			AOHPPDKLCAH CS_0024_003C_003E8__locals10 = new AOHPPDKLCAH();
			CS_0024_003C_003E8__locals10._003C_003E4__this = this;
			Transform iIHMKDNGOAA = UnityEngine.Object.Instantiate(component.childItem, BBEHELNDNFD.transform);
			CS_0024_003C_003E8__locals10.sheetItem = new KPNNKECJIHH(iIHMKDNGOAA, list.get_Item(i).BJHIGAPDGBP);
			CS_0024_003C_003E8__locals10.sheetItem.MHCBHMHCEJC(list.get_Item(i).GOLAOIABNFD.EFBNCCHMFCE);
			CS_0024_003C_003E8__locals10.sheetItem.JOPOBCPDHCB((GameObject go) =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.NIIPPPBGOBK(CS_0024_003C_003E8__locals10.sheetItem.KOKKEMABOMA);
			});
			CS_0024_003C_003E8__locals10.sheetItem.FPNPPHIPMGF(ECACABAAFDJ: true);
			EJBIGDCKJMA.Add(CS_0024_003C_003E8__locals10.sheetItem);
			if (CS_0024_003C_003E8__locals10.sheetItem.KOKKEMABOMA == EAKNNIGAPIP)
			{
				NIIPPPBGOBK(CS_0024_003C_003E8__locals10.sheetItem.KOKKEMABOMA);
			}
		}
		KHIMPDDNLJL(EAKNNIGAPIP)?.GHFBIPNAGJM(NGADOECMJMP: false);
		HNPDKPBBNJF.BOCNBCKMHOI(BGENOGDDJCD, ECACABAAFDJ: true);
	}

	public void EHIPDIGOGID(bool KGLHBNLBMMA)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(JBDKODENGBH, KGLHBNLBMMA);
	}

	private void JANJCJEIHJC(uint HNDJFLMBJMI)
	{
		if (NNOKBMLDDJG == HNDJFLMBJMI || HNDJFLMBJMI == 0)
		{
			return;
		}
		KJGJNJCAAPF dataById = LKPKEOCIFAI.NKKBHFIHHPH.GetDataById(HNDJFLMBJMI);
		if (dataById == null)
		{
			return;
		}
		int pAPJDGEPNMB = 0;
		if (dataById != null && dataById.AKJFLNJEBCF > 0)
		{
			pAPJDGEPNMB = dataById.AKJFLNJEBCF;
		}
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(pAPJDGEPNMB))
		{
			GOHHAFLNAGG.JDMHGECDCBO();
			GOHHAFLNAGG.ACJOBJIEFBO();
			if (NNOKBMLDDJG != 0)
			{
				NPLJOKKGMOH(NNOKBMLDDJG)?.APHONHMEMJG(JJBLGHEKMCD: false);
			}
			PDEAFPOPEHD pDEAFPOPEHD = NPLJOKKGMOH(HNDJFLMBJMI);
			if (pDEAFPOPEHD != null)
			{
				pDEAFPOPEHD.APHONHMEMJG(JJBLGHEKMCD: true);
				PGAKGONCCPB.StopMovement();
				Singleton<NNHAJKKJGGJ>.Instance.MAOKHGLOKKB(pDEAFPOPEHD.IIOABMACGMK.gameObject, PGAKGONCCPB.gameObject);
				NNOKBMLDDJG = HNDJFLMBJMI;
				KFNMFAEAJIO(HNDJFLMBJMI);
			}
		}
	}

	public GameObject GHJAPALCBLL()
	{
		return DFDNNPEIOIG.gameObject;
	}

	public void HALBLDBLPBA(bool KGLHBNLBMMA)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(PMHJJPOIMJG, KGLHBNLBMMA);
	}

	public void EHMENBBMPBH(bool KGLHBNLBMMA)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(LKKHCMIMDJF, KGLHBNLBMMA);
	}

	public void NNOHFBDHPGI(uint KOKKEMABOMA)
	{
	}

	public Transform EILPIMBDOMK(out Transform NMMILDIJDLE)
	{
		NMMILDIJDLE = GOLNEOABJBA.transform;
		return GOLNEOABJBA.GetComponent<ScrollListChild>().childItem;
	}

	public void GGOEBFCCNDI(bool KGLHBNLBMMA)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(GCAAJDMBIIJ, KGLHBNLBMMA);
	}

	public void ACEEMPMBICI(OGCELHEDEOL DOOKDDOEPED)
	{
		if (DOOKDDOEPED != null)
		{
			bool flag = Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100018) == 1;
			JMNPACAMFPH.KJKHOEOBEPE(((DOOKDDOEPED is HKKFAGAKEHK) & flag) || ((DOOKDDOEPED is KDHFDJANAPP) & flag));
			EPKGJKOCCHB.KJKHOEOBEPE((((DOOKDDOEPED is HKKFAGAKEHK) & flag) && Singleton<PCJKIFLOMPO>.Instance.FIHBBJAHPIM()) || (((DOOKDDOEPED is KDHFDJANAPP) & flag) && Singleton<LIKELBFEHGG>.Instance.LCBEODAECNI()));
		}
	}

	public void GNKHACPHJAH(int CCFNJIAIHMB)
	{
		GOHHAFLNAGG.NDHGHLJMJKB = CCFNJIAIHMB;
		GOHHAFLNAGG.OOBMAFNFHCM();
	}

	private void HJOMJBKODMC()
	{
		ButtonEventTriggerListener.GMBACJEEACH(FFMKDNNFBBH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryDecomposePanel, GIDJNFJGPDJ);
		};
		ButtonEventTriggerListener.GMBACJEEACH(FHLOAEECOAM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.CommandCenter);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		ButtonEventTriggerListener.GMBACJEEACH(KEMBODFIGIC).onClick = (GameObject go) =>
		{
			//IL_0001: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0006: Stack underflow*/ >= 5)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: stloc 2 (out-of-bounds)*/;
			/*Error near IL_0009: stloc 1 (out-of-bounds)*/;
			if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error near IL_000d: Unknown opcode: 0xED*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(JMNPACAMFPH).onClick = KBCEJAALPKC;
	}

	private void AMBLAMNADHO(uint IECNHDFLHMK)
	{
		foreach (KeyValuePair<uint, RectTransform> item in MFEODMOIOGL)
		{
			if (IECNHDFLHMK == item.Key)
			{
				HNPDKPBBNJF.BOCNBCKMHOI(item.Value, ECACABAAFDJ: true);
				item.Value.localPosition = Vector3.zero;
			}
			else
			{
				item.Value.localPosition = new Vector3(0f, 3000f, 0f);
			}
		}
		if (!KCEMDDNLMBM.TryGetValue(IECNHDFLHMK, out var value))
		{
			value = NFANCPCDMEK(IECNHDFLHMK);
		}
		if (value != null)
		{
			value.FJCKNDEFDKB();
			value.OOBMAFNFHCM();
		}
	}

	[CompilerGenerated]
	private void BNJGMPAAPJN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryDecomposePanel, GIDJNFJGPDJ);
	}

	public void EJOBBEIIKCP(int PKBBDPBFJNI, int ELCOJKGKIPH)
	{
		ALECGJNLLNK.text = PKBBDPBFJNI.ToString();
		CNEMNLLFAKK.text = ELCOJKGKIPH.ToString();
	}

	public SuperGridScrollerController ENDPJDEKBAC()
	{
		return GOHHAFLNAGG;
	}

	private void KFNMFAEAJIO(uint ONMOPBIIKHF)
	{
		if (JMMOILKCJAJ.TryGetValue(GIDJNFJGPDJ, out var value))
		{
			value?.ENGADFKMDHK();
		}
		if (!JMMOILKCJAJ.TryGetValue(ONMOPBIIKHF, out var value2))
		{
			value2 = LMHMBJKGJAJ(ONMOPBIIKHF);
		}
		GIDJNFJGPDJ = ONMOPBIIKHF;
		value2?.FJCKNDEFDKB();
		value2?.OOBMAFNFHCM();
		ACEEMPMBICI(value2);
	}

	public GameObject ADOAMOFNPGJ()
	{
		return EKAHKLJGJJD.gameObject;
	}

	private OGCELHEDEOL LMHMBJKGJAJ(uint ONMOPBIIKHF)
	{
		if (JMMOILKCJAJ.ContainsKey(ONMOPBIIKHF))
		{
			return JMMOILKCJAJ.get_Item(ONMOPBIIKHF);
		}
		OGCELHEDEOL oGCELHEDEOL = null;
		switch ((MGGCPEDCKBF.CJOJHEIJOHG)ONMOPBIIKHF)
		{
		case MGGCPEDCKBF.CJOJHEIJOHG.ItemPanel:
			oGCELHEDEOL = new MAHBKIIFDLK(this, ONMOPBIIKHF, KHEDHHGPHFE);
			break;
		case MGGCPEDCKBF.CJOJHEIJOHG.WeaponPanel:
			oGCELHEDEOL = new ECGFDMKBGOO(this, ONMOPBIIKHF, KBBJIFDPGGI);
			break;
		case MGGCPEDCKBF.CJOJHEIJOHG.GunCore:
			oGCELHEDEOL = new BMKGGOIJIDC(this, ONMOPBIIKHF, KBBJIFDPGGI);
			oGCELHEDEOL.PMPBHIOBFJA(HBGJGFFBIHF);
			break;
		case MGGCPEDCKBF.CJOJHEIJOHG.WeaponParts:
			oGCELHEDEOL = new HKKFAGAKEHK(this, ONMOPBIIKHF, KBBJIFDPGGI);
			break;
		case MGGCPEDCKBF.CJOJHEIJOHG.PublicSkill:
			oGCELHEDEOL = new DBBCPJDMBCC(this, ONMOPBIIKHF, KBBJIFDPGGI);
			break;
		case MGGCPEDCKBF.CJOJHEIJOHG.UAVMaterial:
			oGCELHEDEOL = new BPEKMACKHJD(this, ONMOPBIIKHF, KBBJIFDPGGI);
			oGCELHEDEOL.PMPBHIOBFJA(HBGJGFFBIHF);
			break;
		case MGGCPEDCKBF.CJOJHEIJOHG.Souvenir:
			oGCELHEDEOL = new EJDBFJJAKCN(this, ONMOPBIIKHF, KHEDHHGPHFE);
			break;
		case MGGCPEDCKBF.CJOJHEIJOHG.Handmade:
			oGCELHEDEOL = new LLHDLFGNPJO(this, ONMOPBIIKHF, KBBJIFDPGGI);
			break;
		case MGGCPEDCKBF.CJOJHEIJOHG.RemouldingPlugin:
			oGCELHEDEOL = new KDHFDJANAPP(this, ONMOPBIIKHF, KBBJIFDPGGI);
			break;
		}
		if (oGCELHEDEOL != null)
		{
			JMMOILKCJAJ.Add(ONMOPBIIKHF, oGCELHEDEOL);
		}
		return oGCELHEDEOL;
	}

	[CompilerGenerated]
	private void BBDILJKGNLN(GameObject PJIBLJBPEAO)
	{
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.CommandCenter);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
