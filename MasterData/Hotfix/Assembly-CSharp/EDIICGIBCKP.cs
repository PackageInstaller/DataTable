using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EDIICGIBCKP
{
	public interface JNOIBDOLKEE
	{
		RectTransform MJNHLHOIFMD { get; }

		void NNGOFICJPIM(bool NMBFAHLNFFF);
	}

	public enum FBLNNMLMMHE
	{
		None,
		Downloaded,
		Downloading,
		Deleting
	}

	public enum JDJKGABBNBB
	{
		Barrack,
		Language,
		Chapter,
		PreDownloadRes
	}

	public class HNJFLOMDKDF
	{
		public int IHCHOJFOAAJ;

		public string LOFOELMBDBM;

		public JDJKGABBNBB CDIPFANGEPI;

		public DMKMMCGGAKC GGJODPLAGIM;

		public OKEHCODINGJ BFPGEPIOIEP;

		public FBLNNMLMMHE DCNCKLOKFJM;

		public Action<int> GJJBFMLAMEN;

		public Action<int> JOJFEOHCCDE;

		public HNJFLOMDKDF()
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

	public class GINMHBNMMHC
	{
		private GameObject PDPDNNHGBML;

		private EDIICGIBCKP MPAEEPBKAFK;

		[CompilerGenerated]
		private HNJFLOMDKDF FMDPGLEGGOJ__BackingField;

		[CompilerGenerated]
		private Action EJMAHMPPBFG__BackingField;

		public HNJFLOMDKDF DMLAAAJAFLL
		{
			[CompilerGenerated]
			get
			{
				return FMDPGLEGGOJ__BackingField;
			}
			[CompilerGenerated]
			set
			{
				FMDPGLEGGOJ__BackingField = value;
			}
		}

		public Action EOHCEFFDNDH
		{
			[CompilerGenerated]
			get
			{
				return EJMAHMPPBFG__BackingField;
			}
			[CompilerGenerated]
			set
			{
				EJMAHMPPBFG__BackingField = value;
			}
		}

		private void BAPLPIKFMKH()
		{
			MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.KLHKJPHBDJO).onClick = BDIDNDFIIDG;
			MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.GAIIGLBEGJC).onClick = IAPJGGJEOAP;
		}

		private void IAPJGGJEOAP(GameObject ILBHDFODPJI)
		{
			if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Barrack)
			{
				Singleton<GLPNLDJOLPF>.Instance.MDDIKBMGHLK(BKOFBLEKMEJ);
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Language)
			{
				Singleton<GLPNLDJOLPF>.Instance.KGGHDKFCOEP(DMLAAAJAFLL.GGJODPLAGIM, BKOFBLEKMEJ);
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Chapter)
			{
				List<OKEHCODINGJ> oHNGHIGIEDA = new List<OKEHCODINGJ> { DMLAAAJAFLL.BFPGEPIOIEP };
				Singleton<GLPNLDJOLPF>.Instance.ICBAFEPAPAP(oHNGHIGIEDA, BKOFBLEKMEJ);
			}
		}

		public void GCOIBHGFMOC()
		{
			GIJKHKOKNJF();
			if (PDPDNNHGBML != null)
			{
				HNPDKPBBNJF.BGEOHDGJPOC(MPAEEPBKAFK.IIOABMACGMK.gameObject);
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(PDPDNNHGBML);
			}
		}

		public void FCHGPGONDMM(bool KGLHBNLBMMA)
		{
			if (MPAEEPBKAFK != null && MPAEEPBKAFK.IIOABMACGMK != null)
			{
				MPAEEPBKAFK.IIOABMACGMK.gameObject.KJKHOEOBEPE(KGLHBNLBMMA);
			}
		}

		public void PKBKGFGNFBL(HNJFLOMDKDF DMLAAAJAFLL)
		{
			this.DMLAAAJAFLL = DMLAAAJAFLL;
			MPAEEPBKAFK.DCLHIBHKHKB.text = DMLAAAJAFLL.LOFOELMBDBM;
			if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Barrack)
			{
				JOCPFDCDDLG();
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Language)
			{
				GPDHAGFMKBD();
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Chapter)
			{
				PANLFNGJNJG();
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.PreDownloadRes)
			{
				IKJEEHPHJOI();
			}
		}

		private void HPGGOMOLEPJ()
		{
			MPAEEPBKAFK.EIPNIIOPMDA.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPAEEPBKAFK.FGPPPHHFMNE.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPAEEPBKAFK.GEIHECJIBPA.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPAEEPBKAFK.OJKMNMKOLMB.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPAEEPBKAFK.GEIHECJIBPA.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPAEEPBKAFK.KPCKEDONDFO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		public void BECGLGNGOJH(Transform IIHMKDNGOAA)
		{
			PDPDNNHGBML = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab", MOAEJIFDJCF: false);
			GameObject gameObject = UnityEngine.Object.Instantiate(PDPDNNHGBML);
			if (IIHMKDNGOAA != null)
			{
				gameObject.transform.SetParent(IIHMKDNGOAA, worldPositionStays: false);
			}
			GLLCDOCFDFD(gameObject.transform);
		}

		public GINMHBNMMHC()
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

		private void GIJKHKOKNJF()
		{
			MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.KLHKJPHBDJO).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.GAIIGLBEGJC).onClick = null;
		}

		private void GPDHAGFMKBD()
		{
			ResUtils.HALJBLCHNNH hALJBLCHNNH = ResUtils.NFDOFMFDMBG((int)DMLAAAJAFLL.GGJODPLAGIM);
			bool flag = false;
			switch (hALJBLCHNNH)
			{
			case ResUtils.HALJBLCHNNH.Deleted:
				flag = true;
				break;
			case ResUtils.HALJBLCHNNH.None:
				if (ResUtils.HMHAHCPCAGL((int)DMLAAAJAFLL.GGJODPLAGIM) == ResUtils.APJHBOLHAGN.SkipDownload)
				{
					flag = true;
				}
				break;
			}
			MPAEEPBKAFK.GAIIGLBEGJC.KJKHOEOBEPE(!flag);
			MPAEEPBKAFK.KLHKJPHBDJO.KJKHOEOBEPE(flag);
			MPAEEPBKAFK.MONILJJGPHA.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (MPAEEPBKAFK.GKDDENBLEGI != null)
			{
				MPAEEPBKAFK.GKDDENBLEGI.KJKHOEOBEPE(!flag);
			}
		}

		private void BDIDNDFIIDG(GameObject ILBHDFODPJI)
		{
			if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Barrack)
			{
				Singleton<GLPNLDJOLPF>.Instance.MOHGDHFBNFL(JNANNJNHAPD);
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Language)
			{
				Singleton<GLPNLDJOLPF>.Instance.PALHMDLGKCB(DMLAAAJAFLL.GGJODPLAGIM, JNANNJNHAPD);
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Chapter)
			{
				List<OKEHCODINGJ> oHNGHIGIEDA = new List<OKEHCODINGJ> { DMLAAAJAFLL.BFPGEPIOIEP };
				Singleton<GLPNLDJOLPF>.Instance.LMCFOKBMDBB(oHNGHIGIEDA, JNANNJNHAPD);
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.PreDownloadRes)
			{
				Singleton<GLPNLDJOLPF>.Instance.HLHAADMFFII(JNANNJNHAPD);
			}
		}

		private void JOCPFDCDDLG()
		{
			bool flag = ResUtils.CFFKNBEKIKM() == ResUtils.HALJBLCHNNH.Deleted;
			MPAEEPBKAFK.GAIIGLBEGJC.KJKHOEOBEPE(!flag);
			MPAEEPBKAFK.KLHKJPHBDJO.KJKHOEOBEPE(flag);
			MPAEEPBKAFK.MONILJJGPHA.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (MPAEEPBKAFK.GKDDENBLEGI != null)
			{
				MPAEEPBKAFK.GKDDENBLEGI.KJKHOEOBEPE(!flag);
			}
		}

		private void JNANNJNHAPD()
		{
			if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Barrack)
			{
				JOCPFDCDDLG();
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Language)
			{
				GPDHAGFMKBD();
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Chapter)
			{
				PANLFNGJNJG();
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.PreDownloadRes)
			{
				IKJEEHPHJOI();
			}
			EOHCEFFDNDH?.Invoke();
		}

		private void BKOFBLEKMEJ()
		{
			if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Barrack)
			{
				JOCPFDCDDLG();
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Language)
			{
				GPDHAGFMKBD();
			}
			else if (DMLAAAJAFLL.CDIPFANGEPI == JDJKGABBNBB.Chapter)
			{
				PANLFNGJNJG();
			}
			EOHCEFFDNDH?.Invoke();
		}

		public void IKJEEHPHJOI()
		{
			bool flag = true;
			MPAEEPBKAFK.GAIIGLBEGJC.KJKHOEOBEPE(!flag);
			MPAEEPBKAFK.KLHKJPHBDJO.KJKHOEOBEPE(flag);
			MPAEEPBKAFK.MONILJJGPHA.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (MPAEEPBKAFK.GKDDENBLEGI != null)
			{
				MPAEEPBKAFK.GKDDENBLEGI.KJKHOEOBEPE(!flag);
			}
		}

		public void PANLFNGJNJG()
		{
			bool flag = ResUtils.JBFDNHAOHCH(DMLAAAJAFLL.BFPGEPIOIEP) == ResUtils.HALJBLCHNNH.Deleted;
			MPAEEPBKAFK.GAIIGLBEGJC.KJKHOEOBEPE(!flag);
			MPAEEPBKAFK.KLHKJPHBDJO.KJKHOEOBEPE(flag);
			MPAEEPBKAFK.MONILJJGPHA.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (MPAEEPBKAFK.GKDDENBLEGI != null)
			{
				MPAEEPBKAFK.GKDDENBLEGI.KJKHOEOBEPE(!flag);
			}
		}

		public void GLLCDOCFDFD(Transform IIHMKDNGOAA)
		{
			if (MPAEEPBKAFK != null)
			{
				LoggerHelper.Error("重复绑定资源");
				return;
			}
			MPAEEPBKAFK = new EDIICGIBCKP();
			MPAEEPBKAFK.CABFAEFNFJI(IIHMKDNGOAA);
			BAPLPIKFMKH();
			HPGGOMOLEPJ();
		}
	}

	[CompilerGenerated]
	private sealed class MMDFOOAHGCN
	{
		public Action callback;

		public MMDFOOAHGCN()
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

		internal void LGDMDGOEGFB(GameObject o)
		{
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class PFCJGEMBEMD
	{
		public Action callback;

		internal void LGGBKDNAFML(GameObject o)
		{
			callback?.Invoke();
		}

		public PFCJGEMBEMD()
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
	private sealed class GIAADDHBDNF
	{
		public EDIICGIBCKP _003C_003E4__this;

		public MIPGMOJKKFA.GJLHJGOCJNJ data;

		internal void IONALCKIEOG(float v)
		{
			_003C_003E4__this.HEFNMPNECFI(v);
			data.FGNENDIPBHM?.Invoke(v);
		}

		public GIAADDHBDNF()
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

		internal void AHJGIHDPLNG()
		{
			data.FGNENDIPBHM(data.IHCHOJFOAAJ);
		}
	}

	[CompilerGenerated]
	private sealed class HMEBCIHKAOG
	{
		public EDIICGIBCKP _003C_003E4__this;

		public MIPGMOJKKFA.GJLHJGOCJNJ data;

		public HMEBCIHKAOG()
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

		internal void GCEJKMIAHNJ()
		{
			_003C_003E4__this.FCFMIALNAJC.ANIEKKJCACJ();
			_003C_003E4__this.AEOFMODDEPI.transform.parent = _003C_003E4__this.FGPPPHHFMNE;
			_003C_003E4__this.FABIHALAFFP();
			_003C_003E4__this.EOBHELMIIEL.SetTrigger("Normal");
		}
	}

	[CompilerGenerated]
	private sealed class GCGHMFGBMCG
	{
		public PKGKMBPCLHH item;

		public HMEBCIHKAOG CS_0024_003C_003E8__locals1;

		internal void HADLCEIJCMN(GameObject go)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.KIDPAOEFEMC(item.IHCHOJFOAAJ);
			CS_0024_003C_003E8__locals1.data.FGNENDIPBHM(item.IHCHOJFOAAJ);
		}

		public GCGHMFGBMCG()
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

	private JNOIBDOLKEE NMMILDIJDLE;

	private List<string> JPFCMHEDDEJ;

	private MIPGMOJKKFA.GJLHJGOCJNJ JPCDKDEOKMG;

	private UIBlockHepler FCFMIALNAJC;

	public bool CLKBCAIIGDC;

	private Transform GFMFPCNNDGK;

	private List<GameObject> FEKAPJHKKIN = new List<GameObject>();

	private List<Image> AMEJFABJEFI = new List<Image>();

	private List<Text> CEBCAFMAIGB = new List<Text>();

	private List<PKGKMBPCLHH> EDLDNKBLILM = new List<PKGKMBPCLHH>();

	private int AEGBDPPNNHC;

	private bool JJGCJDLBELD;

	private PMBHEAFCHGP PAPJDGEPNMB;

	private bool BOEJPJCABHB;

	private bool HLIDMLIAMGM;

	private GameObject PDPDNNHGBML;

	private GameObject OHLJFIENDFC;

	private bool DNMDHIOECHI;

	private bool PAOEFMELPPA;

	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	public Animator EOBHELMIIEL;

	public Slider CLABLAFDPMP;

	public Text DCLHIBHKHKB;

	public Text ALECGJNLLNK;

	public RectTransform FGPPPHHFMNE;

	public RectTransform EIPNIIOPMDA;

	public RectTransform AJCPPGBMDJO;

	public RectTransform GEIHECJIBPA;

	public RectTransform FECMPPPLEEI;

	public RectTransform KBLNGHNAPPD;

	public Button GNDFPJKMCKC;

	public RectTransform FCFDGLNPJPN;

	public Button NKNOLIPPHIB;

	public RectTransform BKIDOOJCIDP;

	public Button IKEPEGMNMKD;

	public RectTransform HCHHJBPFGBF;

	public RectTransform CKBPBFCBIMD;

	public RectTransform OJKMNMKOLMB;

	public RectTransform JDHAFLHKGGF;

	public RectTransform ILKHBLLPJIE;

	public Image BKGEGBMAKHK;

	public Button BHMBNPHKLKN;

	public Button MBGMHOLKPKH;

	public RectTransform MKLLFHOCHEB;

	private GameObject AEOFMODDEPI;

	public LuaBindingNew MEIGAPJAFPA;

	private Transform HDFLPLPOAOM;

	public Text DFKOAKFKADK;

	private RectTransform KPCKEDONDFO;

	private Text MONILJJGPHA;

	private Button GAIIGLBEGJC;

	private Button KLHKJPHBDJO;

	private RectTransform GKDDENBLEGI;

	public MIPGMOJKKFA.GJLHJGOCJNJ MDOEPDEILIN => JPCDKDEOKMG;

	public bool LGKMGHNLNHA => DNMDHIOECHI;

	public void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		CLABLAFDPMP = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FGPPPHHFMNE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Screen");
		EIPNIIOPMDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Slider");
		AJCPPGBMDJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("rectTransform");
		GEIHECJIBPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Voice");
		FECMPPPLEEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_Screen");
		KBLNGHNAPPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Delete");
		GNDFPJKMCKC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Delete");
		FCFDGLNPJPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Download");
		NKNOLIPPHIB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Download");
		BKIDOOJCIDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Use");
		IKEPEGMNMKD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Use");
		MBGMHOLKPKH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Screen");
		HCHHJBPFGBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_VoiceName");
		CKBPBFCBIMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnScreen");
		OJKMNMKOLMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_KeyPreview");
		JDHAFLHKGGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_KeyBoard");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
		ILKHBLLPJIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_KeyAdd");
		BKGEGBMAKHK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_KeyIcon");
		DFKOAKFKADK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Screen");
		KPCKEDONDFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Resource");
		MONILJJGPHA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ResourceState");
		GAIIGLBEGJC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ResourceDelete");
		KLHKJPHBDJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ResourceDownload");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		if (GKDDENBLEGI == null)
		{
			GKDDENBLEGI = DCLHIBHKHKB.transform.parent.transform.Find("ImgComplete").GetComponent<RectTransform>();
		}
	}

	public void OBKHDLGFFCF()
	{
		if (AEOFMODDEPI != null)
		{
			if (CLKBCAIIGDC)
			{
				KIHKIFDOBCA(IDJOLHPECMD: false);
			}
			if (AEOFMODDEPI.transform.parent != CKBPBFCBIMD)
			{
				AEOFMODDEPI.transform.SetParent(CKBPBFCBIMD, worldPositionStays: false);
			}
			FCFMIALNAJC?.ANIEKKJCACJ();
		}
		CLKBCAIIGDC = false;
		CLABLAFDPMP.onValueChanged.RemoveAllListeners();
		IKEPEGMNMKD.onClick.RemoveAllListeners();
		EOBHELMIIEL.Rebind();
		EOBHELMIIEL.Update(0f);
	}

	public void KIHKIFDOBCA(bool IDJOLHPECMD)
	{
		AEOFMODDEPI?.SetActive(IDJOLHPECMD);
		if (IDJOLHPECMD)
		{
			CGBMGEDJEOK.HOJGFFBKCPA(1020030);
		}
		CLKBCAIIGDC = IDJOLHPECMD;
	}

	public void KCKMOHCANIL(bool JMIBAFKJDJF)
	{
		MKLLFHOCHEB.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void LCBKBBFDMCE()
	{
		HCHHJBPFGBF.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL == JPCDKDEOKMG.IHCHOJFOAAJ);
		KBLNGHNAPPD.KJKHOEOBEPE(JLDANEKNAAH: false);
		FCFDGLNPJPN.KJKHOEOBEPE(JLDANEKNAAH: false);
		BKIDOOJCIDP.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL != JPCDKDEOKMG.IHCHOJFOAAJ);
	}

	public void NIHLNPHCEMD(Transform IIHMKDNGOAA)
	{
		MEIGAPJAFPA = AEOFMODDEPI.GetComponent<LuaBindingNew>();
		HDFLPLPOAOM = MEIGAPJAFPA.GMBACJEEACH<Transform>("mContent_Screen");
	}

	public void MGCEIPDIHLE()
	{
		HCHHJBPFGBF.KJKHOEOBEPE(JLDANEKNAAH: false);
		KBLNGHNAPPD.KJKHOEOBEPE(JLDANEKNAAH: false);
		FCFDGLNPJPN.KJKHOEOBEPE(JLDANEKNAAH: false);
		BKIDOOJCIDP.KJKHOEOBEPE(JLDANEKNAAH: true);
		string iEMBGKKIHJK = ((JPFCMHEDDEJ != null && JPFCMHEDDEJ.Count > 0) ? JPFCMHEDDEJ.get_Item(0) : string.Empty);
		BKIDOOJCIDP.GetComponent<UIContainer>().MHLFEFBFICI(JPFCMHEDDEJ.PIDHLKAKPIE((int)JPCDKDEOKMG.IMBDBDFDNLH, iEMBGKKIHJK, EDAIPNMLICD: true));
	}

	public void HPDBDPIAAIJ()
	{
		if (JPCDKDEOKMG.IHCHOJFOAAJ != 21)
		{
			RectTransform component = AEOFMODDEPI.GetComponent<RectTransform>();
			bool pHHEFGADGBK = !JJGCJDLBELD;
			Singleton<NNHAJKKJGGJ>.Instance.HBCFHNNOPBK(CKBPBFCBIMD, component, pHHEFGADGBK);
		}
	}

	public void IBBDPILIEEM(CDJCMGNOEGP DMLAAAJAFLL)
	{
		int num = 0;
		int num2 = 0;
		Transform oJKMNMKOLMB = OJKMNMKOLMB;
		int count = DMLAAAJAFLL.IMBDBDFDNLH.Count;
		for (int i = 0; i < count; i++)
		{
			string text = DMLAAAJAFLL.IMBDBDFDNLH[i];
			if (i > 0)
			{
				int num3 = i;
				if (FEKAPJHKKIN.Count <= num3)
				{
					GameObject item = UnityEngine.Object.Instantiate(ILKHBLLPJIE.gameObject, oJKMNMKOLMB);
					FEKAPJHKKIN.Add(item);
				}
				FEKAPJHKKIN.get_Item(num3)?.SetActive(value: true);
			}
			if (!string.IsNullOrEmpty(Regex.Match(text, "Mouse").Value))
			{
				num2++;
				if (AMEJFABJEFI.Count <= num2)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(BKGEGBMAKHK.gameObject, oJKMNMKOLMB);
					AMEJFABJEFI.Add(gameObject.GetComponent<Image>());
				}
				Image image = AMEJFABJEFI.get_Item(num2 - 1);
				image.sprite = APCFNMEIDEM.IDCLFCHCJHK("KeyIcon", "Icon_KeyPC_" + text);
				image.gameObject.SetActive(value: true);
				continue;
			}
			num++;
			if (CEBCAFMAIGB.Count <= num)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(JDHAFLHKGGF.gameObject, oJKMNMKOLMB);
				gameObject2.SetActive(value: true);
				Text component = gameObject2.transform.Find("Text").GetComponent<Text>();
				CEBCAFMAIGB.Add(component);
			}
			Text text2 = CEBCAFMAIGB.get_Item(num - 1);
			text2.text = text;
			text2.gameObject.SetActive(value: true);
		}
	}

	public void MBFIAFJCOAO()
	{
		if (AEOFMODDEPI != null)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(AEOFMODDEPI);
			AEOFMODDEPI = null;
		}
		EDLDNKBLILM.Clear();
		FCFMIALNAJC = null;
		HDFLPLPOAOM = null;
		MEIGAPJAFPA = null;
		PAOEFMELPPA = false;
		if (OHLJFIENDFC != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OHLJFIENDFC);
			OHLJFIENDFC = null;
		}
	}

	private void GNJFAEHBAJM()
	{
		if (JPFCMHEDDEJ != null && JPFCMHEDDEJ.Count != 0 && JPCDKDEOKMG != null)
		{
			int num = ((int)JPCDKDEOKMG.IMBDBDFDNLH + 1) % JPFCMHEDDEJ.Count;
			JPCDKDEOKMG.IMBDBDFDNLH = num;
			MGCEIPDIHLE();
			JPCDKDEOKMG.FGNENDIPBHM?.Invoke(num);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GHIJHNBBEBK(MIPGMOJKKFA.GJLHJGOCJNJ DMLAAAJAFLL)
	{
		HMEBCIHKAOG CS_0024_003C_003E8__locals24 = new HMEBCIHKAOG();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		CS_0024_003C_003E8__locals24.data = DMLAAAJAFLL;
		JPFCMHEDDEJ = CS_0024_003C_003E8__locals24.data.JPFCMHEDDEJ;
		JPCDKDEOKMG = CS_0024_003C_003E8__locals24.data;
		bool flag = CS_0024_003C_003E8__locals24.data.IHCHOJFOAAJ == 21;
		if (AEOFMODDEPI == null || PAOEFMELPPA != flag)
		{
			if (AEOFMODDEPI != null)
			{
				HNPDKPBBNJF.BGEOHDGJPOC(AEOFMODDEPI);
				EDLDNKBLILM.Clear();
				FCFMIALNAJC = null;
				HDFLPLPOAOM = null;
				if (OHLJFIENDFC != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OHLJFIENDFC);
					OHLJFIENDFC = null;
				}
			}
			OHLJFIENDFC = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(flag ? "UICommonFramework/ComSettingViewModeDropDownListItemV2.prefab" : "UICommonFramework/ComSettingDropDownListItemV2.prefab", MOAEJIFDJCF: false);
			AEOFMODDEPI = UnityEngine.Object.Instantiate(OHLJFIENDFC, CKBPBFCBIMD);
			PAOEFMELPPA = flag;
			NIHLNPHCEMD(AEOFMODDEPI.transform);
		}
		FCFMIALNAJC = MHCKECCEIAH.KHEEFADOJEE(NMMILDIJDLE.MJNHLHOIFMD, AEOFMODDEPI.GetComponent<RectTransform>(), () =>
		{
			CS_0024_003C_003E8__locals24._003C_003E4__this.FCFMIALNAJC.ANIEKKJCACJ();
			CS_0024_003C_003E8__locals24._003C_003E4__this.AEOFMODDEPI.transform.parent = CS_0024_003C_003E8__locals24._003C_003E4__this.FGPPPHHFMNE;
			CS_0024_003C_003E8__locals24._003C_003E4__this.FABIHALAFFP();
			CS_0024_003C_003E8__locals24._003C_003E4__this.EOBHELMIIEL.SetTrigger("Normal");
		});
		KIHKIFDOBCA(IDJOLHPECMD: false);
		for (int num = 0; num < CS_0024_003C_003E8__locals24.data.JPFCMHEDDEJ.Count; num++)
		{
			GCGHMFGBMCG CS_0024_003C_003E8__locals28 = new GCGHMFGBMCG();
			CS_0024_003C_003E8__locals28.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals24;
			if (EDLDNKBLILM.Count <= num)
			{
				CS_0024_003C_003E8__locals28.item = new PKGKMBPCLHH(HDFLPLPOAOM);
				EDLDNKBLILM.Add(CS_0024_003C_003E8__locals28.item);
			}
			else
			{
				CS_0024_003C_003E8__locals28.item = EDLDNKBLILM.get_Item(num);
			}
			CS_0024_003C_003E8__locals28.item.AGHHMENBCAK(IDJOLHPECMD: true);
			CS_0024_003C_003E8__locals28.item.PKBKGFGNFBL(new MIPGMOJKKFA.GJLHJGOCJNJ
			{
				IHCHOJFOAAJ = num,
				LOFOELMBDBM = CS_0024_003C_003E8__locals28.CS_0024_003C_003E8__locals1.data.JPFCMHEDDEJ.get_Item(num)
			}, null);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals28.item.IBLKJPFNKJE.gameObject).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals28.CS_0024_003C_003E8__locals1._003C_003E4__this.KIDPAOEFEMC(CS_0024_003C_003E8__locals28.item.IHCHOJFOAAJ);
				CS_0024_003C_003E8__locals28.CS_0024_003C_003E8__locals1.data.FGNENDIPBHM(CS_0024_003C_003E8__locals28.item.IHCHOJFOAAJ);
			};
			CS_0024_003C_003E8__locals28.item.OCJHPGDFPFE((float)num == CS_0024_003C_003E8__locals28.CS_0024_003C_003E8__locals1.data.IMBDBDFDNLH);
		}
		for (int num2 = CS_0024_003C_003E8__locals24.data.JPFCMHEDDEJ.Count; num2 < EDLDNKBLILM.Count; num2++)
		{
			EDLDNKBLILM.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void HEFNMPNECFI(float IMBDBDFDNLH)
	{
		CLABLAFDPMP.value = IMBDBDFDNLH;
		if (BOEJPJCABHB)
		{
			if (HLIDMLIAMGM)
			{
				ALECGJNLLNK.text = HNPDKPBBNJF.NJMILNDFLHO(IMBDBDFDNLH).ToString();
			}
			else
			{
				ALECGJNLLNK.text = $"{CLABLAFDPMP.value:F2}";
			}
		}
		else
		{
			ALECGJNLLNK.text = HNPDKPBBNJF.NJMILNDFLHO(Mathf.Min(100f, Mathf.Floor(IMBDBDFDNLH * 100f))).ToString();
		}
	}

	public void FABIHALAFFP()
	{
		KIHKIFDOBCA(!CLKBCAIIGDC);
		if (CLKBCAIIGDC)
		{
			HPDBDPIAAIJ();
		}
	}

	public void DBIEDJHJIDI(int IMBDBDFDNLH)
	{
		AEGBDPPNNHC = IMBDBDFDNLH;
		string iEMBGKKIHJK = ((JPFCMHEDDEJ.Count > 0) ? JPFCMHEDDEJ.get_Item(0) : string.Empty);
		DFKOAKFKADK.text = JPFCMHEDDEJ.PIDHLKAKPIE(AEGBDPPNNHC, iEMBGKKIHJK, EDAIPNMLICD: true);
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			if (AEGBDPPNNHC == i)
			{
				EDLDNKBLILM.get_Item(i).OCJHPGDFPFE(AEGBDPPNNHC: true);
			}
			else
			{
				EDLDNKBLILM.get_Item(i).OCJHPGDFPFE(AEGBDPPNNHC: false);
			}
		}
	}

	public void MHEEICBDOEE()
	{
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK.gameObject);
		HNPDKPBBNJF.BGEOHDGJPOC(AEOFMODDEPI);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(PDPDNNHGBML);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OHLJFIENDFC);
	}

	public void KIDPAOEFEMC(int JFDBEBMJNEE)
	{
		AEGBDPPNNHC = JFDBEBMJNEE;
		string iEMBGKKIHJK = ((JPFCMHEDDEJ.Count > 0) ? JPFCMHEDDEJ.get_Item(0) : string.Empty);
		DFKOAKFKADK.text = JPFCMHEDDEJ.PIDHLKAKPIE(JFDBEBMJNEE, iEMBGKKIHJK, EDAIPNMLICD: true);
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			if (JFDBEBMJNEE == i)
			{
				EDLDNKBLILM.get_Item(i).OCJHPGDFPFE(AEGBDPPNNHC: true);
			}
			else
			{
				EDLDNKBLILM.get_Item(i).OCJHPGDFPFE(AEGBDPPNNHC: false);
			}
		}
		FABIHALAFFP();
	}

	public void BIPHEMFGAFD(Transform NMMILDIJDLE, Action JJKNCOLEFOO, bool CFMLCFCLMDO, int LMOJOLOLOCJ = 0)
	{
		MMDFOOAHGCN CS_0024_003C_003E8__locals2 = new MMDFOOAHGCN();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		PDPDNNHGBML = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingItemV2.prefab", MOAEJIFDJCF: false);
		GameObject gameObject = UnityEngine.Object.Instantiate(PDPDNNHGBML);
		if (NMMILDIJDLE != null)
		{
			gameObject.transform.SetParent(NMMILDIJDLE.transform, worldPositionStays: false);
			if (CFMLCFCLMDO)
			{
				gameObject.transform.SetAsFirstSibling();
			}
		}
		CABFAEFNFJI(gameObject.transform);
		BHMBNPHKLKN = gameObject.GetComponent<Button>();
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
		CLKBCAIIGDC = false;
		MHCKECCEIAH.DCCGIKDBLPO(MBGMHOLKPKH.gameObject).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
	}

	public void JFGDMKINGFK()
	{
		switch ((PMBHEAFCHGP)JPCDKDEOKMG.PAPJDGEPNMB)
		{
		case PMBHEAFCHGP.Slider:
			HEFNMPNECFI(JPCDKDEOKMG.IMBDBDFDNLH);
			break;
		case PMBHEAFCHGP.DropDown:
			DBIEDJHJIDI((int)JPCDKDEOKMG.IMBDBDFDNLH);
			break;
		case PMBHEAFCHGP.Voice:
			LCBKBBFDMCE();
			break;
		case PMBHEAFCHGP.KeyPreview:
			IBBDPILIEEM(JPCDKDEOKMG.CHMBFLCLILL);
			break;
		case PMBHEAFCHGP.ButtonToggle:
			MGCEIPDIHLE();
			break;
		}
	}

	public void PKBKGFGNFBL(MIPGMOJKKFA.GJLHJGOCJNJ DMLAAAJAFLL, JNOIBDOLKEE NMMILDIJDLE)
	{
		GIAADDHBDNF CS_0024_003C_003E8__locals17 = new GIAADDHBDNF();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.data = DMLAAAJAFLL;
		JPCDKDEOKMG = CS_0024_003C_003E8__locals17.data;
		this.NMMILDIJDLE = NMMILDIJDLE;
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals17.data.LOFOELMBDBM;
		PAPJDGEPNMB = (PMBHEAFCHGP)CS_0024_003C_003E8__locals17.data.PAPJDGEPNMB;
		JJGCJDLBELD = CS_0024_003C_003E8__locals17.data.JJGCJDLBELD;
		EIPNIIOPMDA.KJKHOEOBEPE(PAPJDGEPNMB == PMBHEAFCHGP.Slider);
		FGPPPHHFMNE.KJKHOEOBEPE(PAPJDGEPNMB == PMBHEAFCHGP.DropDown);
		GEIHECJIBPA.KJKHOEOBEPE(PAPJDGEPNMB == PMBHEAFCHGP.Voice || PAPJDGEPNMB == PMBHEAFCHGP.ButtonToggle);
		OJKMNMKOLMB.KJKHOEOBEPE(PAPJDGEPNMB == PMBHEAFCHGP.KeyPreview);
		if (PAPJDGEPNMB == PMBHEAFCHGP.Slider)
		{
			BOEJPJCABHB = CS_0024_003C_003E8__locals17.data.EAJIPJILKPG;
			HLIDMLIAMGM = CS_0024_003C_003E8__locals17.data.PEDOICDBAGD;
			if (DNMDHIOECHI)
			{
				CLABLAFDPMP.onValueChanged.RemoveAllListeners();
			}
			CLABLAFDPMP.wholeNumbers = CS_0024_003C_003E8__locals17.data.PEDOICDBAGD;
			if (BOEJPJCABHB)
			{
				CLABLAFDPMP.minValue = CS_0024_003C_003E8__locals17.data.OOCLKNAEDCK;
				CLABLAFDPMP.maxValue = CS_0024_003C_003E8__locals17.data.ILDEBEKHMED;
			}
			else
			{
				CLABLAFDPMP.minValue = 0f;
				CLABLAFDPMP.maxValue = 1f;
			}
			if (DNMDHIOECHI)
			{
				HEFNMPNECFI(CS_0024_003C_003E8__locals17.data.IMBDBDFDNLH);
			}
			CLABLAFDPMP.onValueChanged.AddListener((float v) =>
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.HEFNMPNECFI(v);
				CS_0024_003C_003E8__locals17.data.FGNENDIPBHM?.Invoke(v);
			});
		}
		else if (PAPJDGEPNMB == PMBHEAFCHGP.DropDown)
		{
			GHIJHNBBEBK(CS_0024_003C_003E8__locals17.data);
		}
		else if (PAPJDGEPNMB == PMBHEAFCHGP.Voice)
		{
			if (DNMDHIOECHI)
			{
				IKEPEGMNMKD.onClick.RemoveAllListeners();
			}
			IKEPEGMNMKD.onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals17.data.FGNENDIPBHM(CS_0024_003C_003E8__locals17.data.IHCHOJFOAAJ);
			});
		}
		else if (PAPJDGEPNMB == PMBHEAFCHGP.ButtonToggle)
		{
			if (DNMDHIOECHI)
			{
				IKEPEGMNMKD.onClick.RemoveAllListeners();
			}
			IKEPEGMNMKD.onClick.AddListener(GNJFAEHBAJM);
		}
		JFGDMKINGFK();
	}

	public void GHFBIPNAGJM(bool LIGNLLAANKI)
	{
		MBGMHOLKPKH.interactable = LIGNLLAANKI;
		EOBHELMIIEL.SetBool("Bool", !LIGNLLAANKI);
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			GFGamepadButton component = MBGMHOLKPKH.GetComponent<GFGamepadButton>();
			if (component != null)
			{
				component.enabled = LIGNLLAANKI;
			}
		}
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		IIOABMACGMK.gameObject.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	public void CCHKDJLOIGI()
	{
		if (JPCDKDEOKMG.IHCHOJFOAAJ == 21)
		{
			AEOFMODDEPI.GetComponent<RectTransform>().offsetMax = new Vector2(0f, -55f);
			AEOFMODDEPI.GetComponent<RectTransform>().offsetMin = new Vector2(0f, -545f);
		}
	}

	public void GBHJFAEGNBF(Transform AKBMCAKCGJG, Action JJKNCOLEFOO)
	{
		PFCJGEMBEMD CS_0024_003C_003E8__locals2 = new PFCJGEMBEMD();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		CABFAEFNFJI(AKBMCAKCGJG);
		BHMBNPHKLKN = AKBMCAKCGJG.GetComponent<Button>();
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
		CLKBCAIIGDC = false;
		MHCKECCEIAH.DCCGIKDBLPO(MBGMHOLKPKH.gameObject).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
		DNMDHIOECHI = true;
	}
}
