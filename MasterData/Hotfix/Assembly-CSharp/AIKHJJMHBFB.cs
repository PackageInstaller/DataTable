using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class AIKHJJMHBFB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private sealed class FLPIPCIEOLD
	{
		public BBGFFOMGPPD GNFCOGGNDKE;

		public GameObject EFDKONBCKGP;

		public Image LNCMKOJFEGA;

		public Text NKOBCFACOEC;

		public NHAGLADGJAC HFHHKHIGFJG;

		public GameObject JHGOKDCENEF;

		public bool HEIAOFDCNIN;

		public FLPIPCIEOLD()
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
	private sealed class IBODJFOCMEC
	{
		public AIKHJJMHBFB _003C_003E4__this;

		public FLPIPCIEOLD entry;

		internal void AFDEKDAEKCA()
		{
			_003C_003E4__this.HNFDMIENHJF(_003C_003E4__this.HGIHBCLMEKB.IndexOf(entry));
		}

		public IBODJFOCMEC()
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
	private sealed class NGMOBGJFDEJ
	{
		public AIKHJJMHBFB _003C_003E4__this;

		public string instruction;

		public NGMOBGJFDEJ()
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

		internal void LBBPNEAABKC(int errorCode)
		{
			_003C_003E4__this.EILHCMHKCCG(instruction, errorCode);
		}
	}

	private static readonly Color OMGNINDBMKJ = new Color(0.235f, 0.784f, 0.651f, 1f);

	private static readonly Color DFEHDLEOECF = new Color(0.176f, 0.204f, 0.231f, 1f);

	private static readonly Color PGDIBPNOEKA = new Color(0.04f, 0.09f, 0.08f, 1f);

	private static readonly Color HFOICHAGMJG = new Color(0.902f, 0.922f, 0.937f, 1f);

	private static readonly Color DMINBNBOAPM = new Color(0.6f, 0.66f, 0.7f, 1f);

	private static readonly Color EHJBIOKEEPI = new Color(0.94f, 0.42f, 0.38f, 1f);

	private const string JAINPCOEGJJ = "复制结果";

	private const float PNOOCKMEDKP = 1.2f;

	private static string BBHDNEFFMMM;

	private readonly List<FLPIPCIEOLD> HGIHBCLMEKB = new List<FLPIPCIEOLD>();

	private PBCFAPHFBNK LBAGFFMFJLC;

	private FLPIPCIEOLD CMJJCEBAMGA;

	private List<string> IDIBKOMGKDE = new List<string>();

	private int HOEKOOLBPHL = -1;

	private string OAKIOFBDGOB = string.Empty;

	private string DPCHLLKEMOG = string.Empty;

	private AJKNCHEJGEA FBJILNCGMMD;

	private InputField IMDDOBGKIAJ;

	private Button BJDPBHMGDGL;

	private GFButton KFGELPEANCL;

	private GFButton MLGBLBNFBKH;

	private Text JIDOMEAIHNK;

	private GFButton FGLCMBMGMEK;

	private Text CMEFJODJFAG;

	private Text NAFBMIICAMD;

	private RectTransform ALMCFDOBJNP;

	private GFButton KFDNMPIJCJF;

	private RectTransform JBJFPIFFFDD;

	private void PILINIBOIND(string EFAOABPGIJN)
	{
		IMDDOBGKIAJ.text = EFAOABPGIJN ?? string.Empty;
		IMDDOBGKIAJ.MoveTextEnd(shift: false);
	}

	private void HNFDMIENHJF(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < HGIHBCLMEKB.Count)
		{
			if (CMJJCEBAMGA != null)
			{
				CMJJCEBAMGA.HFHHKHIGFJG.BNMIMODLHDJ();
				FGDJINIJCOC(CMJJCEBAMGA, ECACABAAFDJ: false);
			}
			CMJJCEBAMGA = HGIHBCLMEKB.get_Item(JFDBEBMJNEE);
			BBHDNEFFMMM = CMJJCEBAMGA.GNFCOGGNDKE.OMLJOLDNBOE;
			FGDJINIJCOC(CMJJCEBAMGA, ECACABAAFDJ: true);
			CMJJCEBAMGA.HFHHKHIGFJG.FJCKNDEFDKB();
		}
	}

	private void PGADJMCPHLD(string AJMIBANPAAJ)
	{
		NGMOBGJFDEJ CS_0024_003C_003E8__locals11 = new NGMOBGJFDEJ();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.instruction = AJMIBANPAAJ;
		bool flag = LMPEDABGEMK.DGFCIHCNDKP(CS_0024_003C_003E8__locals11.instruction, out var DKMPBDOFJNA, (int errorCode) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.EILHCMHKCCG(CS_0024_003C_003E8__locals11.instruction, errorCode);
		});
		if (!string.IsNullOrEmpty(DKMPBDOFJNA))
		{
			HDNPOEMFEEJ(CS_0024_003C_003E8__locals11.instruction, DKMPBDOFJNA, flag);
		}
		else if (flag)
		{
			HDNPOEMFEEJ(CS_0024_003C_003E8__locals11.instruction, "已发送：" + CS_0024_003C_003E8__locals11.instruction, JDJIODCJCFL: true);
		}
		else
		{
			HDNPOEMFEEJ(CS_0024_003C_003E8__locals11.instruction, "执行失败：" + CS_0024_003C_003E8__locals11.instruction + "（原因见 [DarKovGm] / 各 GM 工具日志）", JDJIODCJCFL: false);
		}
		if (flag)
		{
			NIGAPDCMHBN.CIKOOPJAGOH(CS_0024_003C_003E8__locals11.instruction.Trim());
			IDIBKOMGKDE = NIGAPDCMHBN.GFHGJMJPGJL();
			HOEKOOLBPHL = -1;
		}
		CMJJCEBAMGA?.HFHHKHIGFJG.AICMOAGMDPG();
	}

	private void GJHDOHMMPHD(FLPIPCIEOLD AKOPIEPIMGE)
	{
		IBODJFOCMEC CS_0024_003C_003E8__locals10 = new IBODJFOCMEC();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.entry = AKOPIEPIMGE;
		GameObject gameObject = Object.Instantiate(KFDNMPIJCJF.gameObject, ALMCFDOBJNP);
		LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
		CS_0024_003C_003E8__locals10.entry.EFDKONBCKGP = gameObject;
		CS_0024_003C_003E8__locals10.entry.NKOBCFACOEC = component.GMBACJEEACH<Text>("mText_TabName");
		CS_0024_003C_003E8__locals10.entry.NKOBCFACOEC.text = CS_0024_003C_003E8__locals10.entry.GNFCOGGNDKE.GOLAOIABNFD;
		GFButton gFButton = component.GMBACJEEACH<GFButton>("mBtn_TabTemplete");
		CS_0024_003C_003E8__locals10.entry.LNCMKOJFEGA = gFButton.targetGraphic as Image;
		gFButton.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.HNFDMIENHJF(CS_0024_003C_003E8__locals10._003C_003E4__this.HGIHBCLMEKB.IndexOf(CS_0024_003C_003E8__locals10.entry));
		});
		gameObject.SetActive(value: true);
	}

	protected override void FALCDMCOLAO()
	{
		BJDPBHMGDGL.onClick.RemoveListener(EBKHBDLNBLG);
		KFGELPEANCL.onClick.RemoveListener(FODKFOOJCCD);
		MLGBLBNFBKH?.onClick.RemoveListener(FADKALDEMCP);
		EGIGPEIEOAJ();
		FGLCMBMGMEK.onClick.RemoveListener(KDAGHAAGNHM);
		IMDDOBGKIAJ.onEndEdit.RemoveListener(FMLGAMFLDPK);
		DMAIBPDOCDD.LCCKJLDEKND?.KBDIDMBGECK(this);
		JGHBAICNNJL();
		base.FALCDMCOLAO();
	}

	private void EILHCMHKCCG(string AJMIBANPAAJ, int JENJHNLHGFO)
	{
		if (JENJHNLHGFO != -1000001)
		{
			LoggerHelper.Error($"[DarKovGm] server command failed code={JENJHNLHGFO}");
			HDNPOEMFEEJ(AJMIBANPAAJ, $"执行GM命令失败！错误码 {JENJHNLHGFO}（{(OOBABDMOAKP)JENJHNLHGFO}）", JDJIODCJCFL: false);
		}
		else
		{
			HDNPOEMFEEJ(AJMIBANPAAJ, "执行GM命令成功！", JDJIODCJCFL: true);
		}
	}

	private int JKFCAIOPPFA(string JJHIEGJDPCP)
	{
		for (int i = 0; i < HGIHBCLMEKB.Count; i++)
		{
			if (HGIHBCLMEKB.get_Item(i).GNFCOGGNDKE.OMLJOLDNBOE == JJHIEGJDPCP)
			{
				return i;
			}
		}
		return 0;
	}

	private void HDJFEHEIBIF(string EFAOABPGIJN, bool JDJIODCJCFL)
	{
		NAFBMIICAMD.text = EFAOABPGIJN ?? string.Empty;
		NAFBMIICAMD.color = (JDJIODCJCFL ? DMINBNBOAPM : EHJBIOKEEPI);
	}

	private void FMLGAMFLDPK(string EFAOABPGIJN)
	{
		if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
		{
			PGADJMCPHLD(MKKBGFEOMCK());
			IMDDOBGKIAJ.ActivateInputField();
		}
	}

	private void EBKHBDLNBLG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarKovCommandGMDialog, HFAKLOGEFPC);
	}

	private void DCMBELGHFHC(object DMLAAAJAFLL)
	{
		FBJILNCGMMD = null;
		JIDOMEAIHNK.text = "复制结果";
	}

	private void LNNHENODLCG()
	{
		JGHBAICNNJL();
		foreach (BBGFFOMGPPD item in DNLLEOJCEGD.NAOOIJHOLAF)
		{
			Transform transform = CPJJOLOHEMJ(item, out var NGDLKOIDFGM);
			if (!(transform == null))
			{
				FLPIPCIEOLD fLPIPCIEOLD = new FLPIPCIEOLD
				{
					GNFCOGGNDKE = item,
					JHGOKDCENEF = transform.gameObject,
					HEIAOFDCNIN = NGDLKOIDFGM,
					HFHHKHIGFJG = item.MFHHEHLIIOA()
				};
				transform.gameObject.SetActive(value: false);
				fLPIPCIEOLD.HFHHKHIGFJG.EGHPPCJIHKA(transform, LBAGFFMFJLC);
				GJHDOHMMPHD(fLPIPCIEOLD);
				HGIHBCLMEKB.Add(fLPIPCIEOLD);
			}
		}
	}

	private void FADKALDEMCP()
	{
		if (OAKIOFBDGOB.Length == 0 && DPCHLLKEMOG.Length == 0)
		{
			HDJFEHEIBIF("还没有执行过指令，没有可复制的结果", JDJIODCJCFL: false);
			return;
		}
		COIELHJGFJF.CFNAOEAFCEB(OAKIOFBDGOB + "\n" + DPCHLLKEMOG);
		EGIGPEIEOAJ();
		JIDOMEAIHNK.text = "已复制";
		FBJILNCGMMD = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(1.2f, DCMBELGHFHC);
	}

	private void MAKLDMGHDBF(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < IDIBKOMGKDE.Count)
		{
			HOEKOOLBPHL = JFDBEBMJNEE;
			PILINIBOIND(IDIBKOMGKDE.get_Item(JFDBEBMJNEE));
		}
	}

	private void IFJKPNDDCJM()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IMDDOBGKIAJ = componentInChildren.GMBACJEEACH<Text>("mText_InputArgs").transform.parent.GetComponent<InputField>();
		BJDPBHMGDGL = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnClose");
		KFGELPEANCL = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Execute");
		if (componentInChildren.DEEGNNPPAOH<GFButton>("mBtn_CopyResult", out MLGBLBNFBKH, GFNKLLBLKLK: false))
		{
			JIDOMEAIHNK = MLGBLBNFBKH.GetComponentInChildren<Text>(includeInactive: true);
		}
		FGLCMBMGMEK = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Density");
		CMEFJODJFAG = componentInChildren.GMBACJEEACH<Text>("mText_Density");
		NAFBMIICAMD = componentInChildren.GMBACJEEACH<Text>("mText_Result");
		ALMCFDOBJNP = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_TabBar");
		KFDNMPIJCJF = componentInChildren.GMBACJEEACH<GFButton>("mBtn_TabTemplete");
		JBJFPIFFFDD = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_TabRoot");
	}

	private void HDNPOEMFEEJ(string AJMIBANPAAJ, string EFAOABPGIJN, bool JDJIODCJCFL)
	{
		OAKIOFBDGOB = AJMIBANPAAJ ?? string.Empty;
		DPCHLLKEMOG = EFAOABPGIJN ?? string.Empty;
		HDJFEHEIBIF(EFAOABPGIJN, JDJIODCJCFL);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!(IMDDOBGKIAJ == null) && IMDDOBGKIAJ.isFocused && IDIBKOMGKDE.Count != 0)
		{
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				MAKLDMGHDBF(HOEKOOLBPHL + 1);
			}
			else if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				MAKLDMGHDBF(HOEKOOLBPHL - 1);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		IFJKPNDDCJM();
		LBAGFFMFJLC = new PBCFAPHFBNK
		{
			MKKBGFEOMCK = MKKBGFEOMCK,
			PILINIBOIND = PILINIBOIND,
			HDJFEHEIBIF = HDJFEHEIBIF,
			DGFCIHCNDKP = PGADJMCPHLD
		};
	}

	private void JGHBAICNNJL()
	{
		foreach (FLPIPCIEOLD item in HGIHBCLMEKB)
		{
			item.HFHHKHIGFJG.MHMNHHGDGPL();
			if (item.HEIAOFDCNIN)
			{
				Object.DestroyImmediate(item.JHGOKDCENEF);
			}
			Object.DestroyImmediate(item.EFDKONBCKGP);
		}
		HGIHBCLMEKB.Clear();
		CMJJCEBAMGA = null;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BJDPBHMGDGL.onClick.AddListener(EBKHBDLNBLG);
		KFGELPEANCL.onClick.AddListener(FODKFOOJCCD);
		if (MLGBLBNFBKH != null)
		{
			MLGBLBNFBKH.onClick.AddListener(FADKALDEMCP);
			MLGBLBNFBKH.gameObject.SetActive(value: true);
			JIDOMEAIHNK.text = "复制结果";
		}
		FGLCMBMGMEK.onClick.AddListener(KDAGHAAGNHM);
		IMDDOBGKIAJ.onEndEdit.AddListener(FMLGAMFLDPK);
		DMAIBPDOCDD.LCCKJLDEKND?.OCGOJPKHKCH(this, null, DGDIOEGPNOP: true);
		IDIBKOMGKDE = NIGAPDCMHBN.GFHGJMJPGJL();
		HOEKOOLBPHL = -1;
		OAKIOFBDGOB = string.Empty;
		DPCHLLKEMOG = string.Empty;
		CCMBEBIFEPM();
		HDJFEHEIBIF(string.Empty, JDJIODCJCFL: true);
		LNNHENODLCG();
		HNFDMIENHJF(JKFCAIOPPFA(BBHDNEFFMMM));
	}

	private void CCMBEBIFEPM()
	{
		CMEFJODJFAG.text = (NIGAPDCMHBN.IBMNCOLFALP ? "舒适" : "紧凑");
	}

	private void EGIGPEIEOAJ()
	{
		if (FBJILNCGMMD != null)
		{
			FBJILNCGMMD.OFCHJEBIIKP();
			FBJILNCGMMD = null;
		}
	}

	private string MKKBGFEOMCK()
	{
		if (IMDDOBGKIAJ.text != null)
		{
			return IMDDOBGKIAJ.text.Trim();
		}
		return string.Empty;
	}

	private void KDAGHAAGNHM()
	{
		NIGAPDCMHBN.IBMNCOLFALP = !NIGAPDCMHBN.IBMNCOLFALP;
		CCMBEBIFEPM();
		if (CMJJCEBAMGA != null)
		{
			CMJJCEBAMGA.HFHHKHIGFJG.BNMIMODLHDJ();
			CMJJCEBAMGA.HFHHKHIGFJG.FJCKNDEFDKB();
		}
	}

	private static void FGDJINIJCOC(FLPIPCIEOLD AKOPIEPIMGE, bool ECACABAAFDJ)
	{
		if (AKOPIEPIMGE.LNCMKOJFEGA != null)
		{
			AKOPIEPIMGE.LNCMKOJFEGA.color = (ECACABAAFDJ ? OMGNINDBMKJ : DFEHDLEOECF);
		}
		AKOPIEPIMGE.NKOBCFACOEC.color = (ECACABAAFDJ ? PGDIBPNOEKA : HFOICHAGMJG);
	}

	private void FODKFOOJCCD()
	{
		PGADJMCPHLD(MKKBGFEOMCK());
	}

	private Transform CPJJOLOHEMJ(BBGFFOMGPPD CBJNHMPKKCN, out bool NGDLKOIDFGM)
	{
		NGDLKOIDFGM = false;
		if (!string.IsNullOrEmpty(CBJNHMPKKCN.LOGDKFALKIG))
		{
			Transform transform = JBJFPIFFFDD.Find(CBJNHMPKKCN.LOGDKFALKIG);
			if (transform != null)
			{
				return transform;
			}
			return null;
		}
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(CBJNHMPKKCN.MKOAPFHOOAG);
		if (gameObject == null)
		{
			LoggerHelper.Error("[DarKovGm] page prefab not found key=" + CBJNHMPKKCN.OMLJOLDNBOE + " path=" + CBJNHMPKKCN.MKOAPFHOOAG);
			return null;
		}
		NGDLKOIDFGM = true;
		GameObject gameObject2 = Object.Instantiate(gameObject, JBJFPIFFFDD);
		gameObject2.name = CBJNHMPKKCN.OMLJOLDNBOE;
		RectTransform component = gameObject2.GetComponent<RectTransform>();
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.one;
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		return gameObject2.transform;
	}

	public AIKHJJMHBFB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}
}
