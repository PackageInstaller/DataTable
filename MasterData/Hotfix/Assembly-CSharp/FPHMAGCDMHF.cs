using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FPHMAGCDMHF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint BBADBPKMNDA;

	private ComScreenItemV2 DEHEFBAMMLN;

	private ComScreenItemV2EndlessTower.BKKKEDAOCII MCMPKMCBMHH = new ComScreenItemV2EndlessTower.BKKKEDAOCII();

	private bool LAHCLKJCICF;

	private bool KLEMKELAGJD;

	private List<PMFDKBNEPMJ> NJLFDEFJCHJ = new List<PMFDKBNEPMJ>();

	private List<MFGDPCEMNDN> HFIOGLBBPNA = new List<MFGDPCEMNDN>();

	private List<MFGDPCEMNDN> DCACLEOAGON = new List<MFGDPCEMNDN>();

	private HashSet<uint> KHCIOABMCFN = new HashSet<uint>();

	private Dictionary<uint, MFGDPCEMNDN> GKBIOBMGPNC = new Dictionary<uint, MFGDPCEMNDN>();

	private Dictionary<uint, EOICOPLMKAL> IELACJBELFP = new Dictionary<uint, EOICOPLMKAL>();

	private uint KOBNNKNOIDA;

	private List<PJNPACGBAKN> IAOKGBOPDJI = new List<PJNPACGBAKN>();

	private AJKNCHEJGEA EFAIGMCHBIF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button AHPKDCHMMLK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild CJFBPBMPGCO;

	private ScrollListChild KKNFAEHGLGF;

	private ScrollListChild GJIAMNBDIPO;

	private RectTransform LNPBCLBBDPO;

	private RectTransform CKEHCPPCBJE;

	private RectTransform JCDGPOOAJIK;

	private Text ALECGJNLLNK;

	private Button BPHMLOGBGNI;

	private RectTransform EAKMIDEBFMN;

	private Text IHKJOAGKNNM;

	private GFButton COGODCCAHMB;

	private Animator IPIKCNCHHGC;

	private RectTransform LFONAMCFIPF;

	private ScrollListChild NNAFCHPKGJE;

	private GFButton LKKPNPHKKCO;

	private RectTransform ABDALNLHEPI;

	private Text IMKIHMAHPHJ;

	private RectTransform EGOMFPFAKDE;

	private Text IFPMKNDPECN;

	private Text NILFBBLNOFD;

	private ScrollListChild GAPGPBOIKLJ;

	private Text IADLJMFMNIA;

	private Image IHOKAIMKAEC;

	private Text FCCLGONPGLM;

	private RectTransform JJCGIKMOGBP;

	private void ONDGNIFBBPK(GameObject BPHHALPPCME)
	{
		KLEMKELAGJD = !KLEMKELAGJD;
		LFONAMCFIPF.EJIOKCJNFOL(KLEMKELAGJD);
		if (!KLEMKELAGJD)
		{
			return;
		}
		EFAIGMCHBIF?.OFCHJEBIIKP();
		EFAIGMCHBIF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPNAMLNEDMJ) =>
		{
			VerticalLayoutGroup component = NNAFCHPKGJE.transform.GetComponent<VerticalLayoutGroup>();
			if (!(component == null))
			{
				float num = 0f;
				{
					IEnumerator enumerator = component.transform.GetEnumerator();
					try
					{
						if (enumerator.MoveNext())
						{
							num = ((RectTransform)enumerator.Current).rect.height;
						}
					}
					finally
					{
						IDisposable disposable = enumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
				if (num != 0f)
				{
					HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
					if (hMGNKIMGGFL != null && hMGNKIMGGFL.PHLDJPJEFPJ != null)
					{
						uint num2 = hMGNKIMGGFL.PHLDJPJEFPJ.DNOKAONNHLI;
						float y = (component.spacing + num) * (float)num2;
						RectTransform component2 = NNAFCHPKGJE.transform.GetComponent<RectTransform>();
						Vector2 anchoredPosition = component2.anchoredPosition;
						anchoredPosition.y = y;
						component2.anchoredPosition = anchoredPosition;
						for (int i = 0; i < NJLFDEFJCHJ.Count; i++)
						{
							NJLFDEFJCHJ.get_Item(i)?.JFHNEMIAJJC(num2 == i);
						}
					}
				}
			}
		});
	}

	[CompilerGenerated]
	private void AAJDMIKMBCJ(object BPNAMLNEDMJ)
	{
		VerticalLayoutGroup component = NNAFCHPKGJE.transform.GetComponent<VerticalLayoutGroup>();
		if (component == null)
		{
			return;
		}
		float num = 0f;
		IEnumerator enumerator = component.transform.GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				num = ((RectTransform)enumerator.Current).rect.height;
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		if (num == 0f)
		{
			return;
		}
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
		if (hMGNKIMGGFL != null && hMGNKIMGGFL.PHLDJPJEFPJ != null)
		{
			uint num2 = hMGNKIMGGFL.PHLDJPJEFPJ.DNOKAONNHLI;
			float y = (component.spacing + num) * (float)num2;
			RectTransform component2 = NNAFCHPKGJE.transform.GetComponent<RectTransform>();
			Vector2 anchoredPosition = component2.anchoredPosition;
			anchoredPosition.y = y;
			component2.anchoredPosition = anchoredPosition;
			for (int i = 0; i < NJLFDEFJCHJ.Count; i++)
			{
				NJLFDEFJCHJ.get_Item(i)?.JFHNEMIAJJC(num2 == i);
			}
		}
	}

	private void DMODHKDCMJN()
	{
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

	private void KDMCPMIPHJK()
	{
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)(~checked((nuint)/*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void BLOEIGGAJEA(GameObject BPHHALPPCME)
	{
		LAHCLKJCICF = !LAHCLKJCICF;
		IPIKCNCHHGC.SetBool("Bool", LAHCLKJCICF);
		IDPLBNHBINH();
	}

	private void OABFGHHMFJB()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (hMGNKIMGGFL == null || dataById2 == null)
		{
			return;
		}
		uint num2 = 0u;
		if (hMGNKIMGGFL.PHLDJPJEFPJ != null)
		{
			num2 = hMGNKIMGGFL.PHLDJPJEFPJ.DNOKAONNHLI;
		}
		uint num3 = num2 + (uint)KHCIOABMCFN.Count;
		uint num4 = 0u;
		uint iHCHOJFOAAJ = 1u;
		for (uint num5 = num2 + 1; num5 <= num3; num5++)
		{
			DKJDDJAKLLF dataById3 = LKPKEOCIFAI.EECCMNLIOJH.GetDataById(num5);
			if (dataById3 == null || dataById3.FDGIKCFGPLB.OMLJOLDNBOE.Count == 0)
			{
				break;
			}
			num4 += dataById3.FDGIKCFGPLB.DNKINNAGKKE[0];
		}
		if (num4 != 0)
		{
			IHOKAIMKAEC.EJIOKCJNFOL(JMIBAFKJDJF: true);
			FCCLGONPGLM.EJIOKCJNFOL(JMIBAFKJDJF: true);
			ALECGJNLLNK.text = num4.ToString();
		}
		else
		{
			IHOKAIMKAEC.EJIOKCJNFOL(JMIBAFKJDJF: false);
			FCCLGONPGLM.EJIOKCJNFOL(JMIBAFKJDJF: false);
			ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(597123);
		}
		KOBNNKNOIDA = num4;
		uint num6 = 0u;
		if (hMGNKIMGGFL.PHLDJPJEFPJ != null)
		{
			num6 = hMGNKIMGGFL.PHLDJPJEFPJ.NABIANFCOKP;
		}
		NILFBBLNOFD.text = $"{num6}/{dataById2.DHAMAEPBMCP}";
		Color color2;
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) < num4)
		{
			if (ColorUtility.TryParseHtmlString("#ff5e41", out var color))
			{
				ALECGJNLLNK.color = color;
			}
		}
		else if (ColorUtility.TryParseHtmlString("#efefef", out color2))
		{
			ALECGJNLLNK.color = color2;
		}
	}

	private void ALENJHLFKGK()
	{
		KLEMKELAGJD = false;
		LFONAMCFIPF.EJIOKCJNFOL(JMIBAFKJDJF: false);
		foreach (PMFDKBNEPMJ item in NJLFDEFJCHJ)
		{
			item?.MHEEICBDOEE();
		}
		NJLFDEFJCHJ.Clear();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return;
		}
		for (int i = 1; i <= dataById2.DHAMAEPBMCP; i++)
		{
			DKJDDJAKLLF dataById3 = LKPKEOCIFAI.EECCMNLIOJH.GetDataById(i);
			if (dataById3 != null && dataById3.FDGIKCFGPLB.OMLJOLDNBOE.Count != 0)
			{
				PMFDKBNEPMJ pMFDKBNEPMJ = new PMFDKBNEPMJ(NNAFCHPKGJE.GHHMGPGKEBD());
				NJLFDEFJCHJ.Add(pMFDKBNEPMJ);
				pMFDKBNEPMJ.PKBKGFGNFBL((uint)i, dataById3.FDGIKCFGPLB.DNKINNAGKKE[0]);
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		Singleton<EFEPLNMFCBB>.Instance.GPAMHOCGJKH(BBADBPKMNDA);
	}

	public FPHMAGCDMHF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			BBADBPKMNDA = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	private void BKBDMOCNFOP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (hMGNKIMGGFL == null || dataById2 == null)
		{
			return;
		}
		uint num2 = Singleton<EFEPLNMFCBB>.Instance.EEBOBBCFABK(BBADBPKMNDA);
		OLHHEFFNOKP dataById3 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(num2);
		if (dataById3 == null)
		{
			return;
		}
		string text = dataById3.INBEPFFJIJG.ToString();
		if (dataById3.INBEPFFJIJG < 10)
		{
			text = "0" + dataById3.INBEPFFJIJG;
		}
		IHKJOAGKNNM.text = HOMJKCMHFCE.OEFJKLGKDEC(597060, text);
		List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.ADOHHHDJEMC;
		MCMPKMCBMHH.JGADINCEKHB = new List<EOICOPLMKAL>();
		foreach (uint item in dataById3.GLCJKBHAMAH)
		{
			EOICOPLMKAL eOICOPLMKAL = EOICOPLMKAL.PGNLCLGAJCO(item);
			if (eOICOPLMKAL == null)
			{
				continue;
			}
			bool flag = false;
			foreach (EOICOPLMKAL item2 in list)
			{
				if (item2 != null && Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK((uint)item2.ABJMLBBDLJF) == eOICOPLMKAL.ABJMLBBDLJF)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				MCMPKMCBMHH.JGADINCEKHB.Add(eOICOPLMKAL);
			}
		}
		foreach (EOICOPLMKAL item3 in list)
		{
			if (item3 != null)
			{
				MCMPKMCBMHH.JGADINCEKHB.Add(item3);
			}
		}
		MCMPKMCBMHH.HADLJHNHFNC = BBADBPKMNDA;
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.KOBBNHFPACO(KKNFAEHGLGF.gameObject, MCMPKMCBMHH, KDMCPMIPHJK);
		DEHEFBAMMLN.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		DEHEFBAMMLN.LGCNDICBEGJ();
	}

	private void KGMGGFDNBOE()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (hMGNKIMGGFL != null && dataById2 != null)
		{
			uint num2 = 0u;
			if (hMGNKIMGGFL.PHLDJPJEFPJ != null)
			{
				num2 = hMGNKIMGGFL.PHLDJPJEFPJ.NABIANFCOKP;
			}
			AHPKDCHMMLK.EJIOKCJNFOL(num2 != 0 && KHCIOABMCFN.Count > 0);
			CKEHCPPCBJE.EJIOKCJNFOL(num2 == 0);
			EAKMIDEBFMN.EJIOKCJNFOL(num2 != 0 && KHCIOABMCFN.Count == 0);
		}
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = (GameObject BPHHALPPCME) =>
		{
			if (KHCIOABMCFN.Count != 0)
			{
				uint iHCHOJFOAAJ = 1u;
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) < KOBNNKNOIDA)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDiamondExchangeDialog);
				}
				else
				{
					DEFACLCAPJA.OJDHJGLMAOB oJDHJGLMAOB = new DEFACLCAPJA.OJDHJGLMAOB
					{
						BBADBPKMNDA = BBADBPKMNDA,
						HJIEKEMOAPE = KOBNNKNOIDA,
						GIGPFOJDCLM = DMODHKDCMJN,
						FFEFOLFDGBN = NCHNNMEMONB
					};
					oJDHJGLMAOB.KHCIOABMCFN = new List<EOICOPLMKAL>();
					foreach (uint item in KHCIOABMCFN)
					{
						if (IELACJBELFP.ContainsKey(item))
						{
							oJDHJGLMAOB.KHCIOABMCFN.Add(IELACJBELFP.get_Item(item));
						}
					}
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIEndlessTowerAppearanceCheckDialog, oJDHJGLMAOB);
				}
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(COGODCCAHMB).onClick = (GameObject BPHHALPPCME) =>
		{
			LAHCLKJCICF = !LAHCLKJCICF;
			IPIKCNCHHGC.SetBool("Bool", LAHCLKJCICF);
			IDPLBNHBINH();
		};
		MHCKECCEIAH.DCCGIKDBLPO(BPHMLOGBGNI).onClick = ONDGNIFBBPK;
		MHCKECCEIAH.DCCGIKDBLPO(LKKPNPHKKCO).onClick = ONDGNIFBBPK;
		JCDGPOOAJIK.EJIOKCJNFOL(JMIBAFKJDJF: true);
		OABFGHHMFJB();
		KGMGGFDNBOE();
		LAHCLKJCICF = false;
		IPIKCNCHHGC.SetBool("Bool", value: false);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		CJFBPBMPGCO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SupportChrList");
		KKNFAEHGLGF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnScreen");
		GJIAMNBDIPO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SelfChrList");
		LNPBCLBBDPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Support");
		CKEHCPPCBJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Exhausted");
		JCDGPOOAJIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cost");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BPHMLOGBGNI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnDetails");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
		IHKJOAGKNNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupportTitle");
		COGODCCAHMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Switch");
		IPIKCNCHHGC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Switch");
		LFONAMCFIPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CostList");
		NNAFCHPKGJE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PriceDetail");
		LKKPNPHKKCO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CostList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		IMKIHMAHPHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Empty");
		EGOMFPFAKDE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrList");
		IFPMKNDPECN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Auto");
		NILFBBLNOFD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftCost");
		GAPGPBOIKLJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BuffChrContent");
		IADLJMFMNIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Buff");
		IHOKAIMKAEC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CostIcon");
		FCCLGONPGLM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostText");
		JJCGIKMOGBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IAFAJCBNJPM();
		DLOFEACKEEJ();
		ALENJHLFKGK();
		BKBDMOCNFOP();
		DBAJCGGFNIK();
		Singleton<MessageSystemEx>.Instance.AddListener(42052u, PMGGCCDFGJA);
	}

	private void IAFAJCBNJPM()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return;
		}
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
		if (hMGNKIMGGFL == null)
		{
			return;
		}
		uint num2 = 0u;
		if (hMGNKIMGGFL.PHLDJPJEFPJ != null)
		{
			num2 = hMGNKIMGGFL.PHLDJPJEFPJ.NABIANFCOKP;
		}
		IFPMKNDPECN.text = HOMJKCMHFCE.OEFJKLGKDEC(597055, dataById2.GEOABABFLCJ);
		NILFBBLNOFD.text = $"{num2}/{dataById2.DHAMAEPBMCP}";
		foreach (PJNPACGBAKN item in IAOKGBOPDJI)
		{
			item?.MHEEICBDOEE();
		}
		IAOKGBOPDJI.Clear();
		PPJAGEJCPIF dataById3 = LKPKEOCIFAI.NKBOAIBGBND.GetDataById(num);
		if (dataById3 == null)
		{
			return;
		}
		foreach (uint item2 in dataById3.IDHGHNBOIFI)
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item2, HOMJKCMHFCE.AMIMOHLAOML.EventEndlessTower))
			{
				PJNPACGBAKN pJNPACGBAKN = new PJNPACGBAKN(GAPGPBOIKLJ.GHHMGPGKEBD());
				IAOKGBOPDJI.Add(pJNPACGBAKN);
				pJNPACGBAKN.ODJOLKFLLCE(item2);
			}
		}
		IADLJMFMNIA.text = dataById3.EFAOABPGIJN.EFBNCCHMFCE;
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

	[CompilerGenerated]
	private void BJFOMACEOPL(GameObject BPHHALPPCME)
	{
		if (KHCIOABMCFN.Count == 0)
		{
			return;
		}
		uint iHCHOJFOAAJ = 1u;
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) < KOBNNKNOIDA)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDiamondExchangeDialog);
			return;
		}
		DEFACLCAPJA.OJDHJGLMAOB oJDHJGLMAOB = new DEFACLCAPJA.OJDHJGLMAOB
		{
			BBADBPKMNDA = BBADBPKMNDA,
			HJIEKEMOAPE = KOBNNKNOIDA,
			GIGPFOJDCLM = DMODHKDCMJN,
			FFEFOLFDGBN = NCHNNMEMONB
		};
		oJDHJGLMAOB.KHCIOABMCFN = new List<EOICOPLMKAL>();
		foreach (uint item in KHCIOABMCFN)
		{
			if (IELACJBELFP.ContainsKey(item))
			{
				oJDHJGLMAOB.KHCIOABMCFN.Add(IELACJBELFP.get_Item(item));
			}
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIEndlessTowerAppearanceCheckDialog, oJDHJGLMAOB);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (MFGDPCEMNDN item in HFIOGLBBPNA)
		{
			item?.MHEEICBDOEE();
		}
		HFIOGLBBPNA.Clear();
		foreach (MFGDPCEMNDN item2 in DCACLEOAGON)
		{
			item2?.MHEEICBDOEE();
		}
		DCACLEOAGON.Clear();
		foreach (PMFDKBNEPMJ item3 in NJLFDEFJCHJ)
		{
			item3?.MHEEICBDOEE();
		}
		NJLFDEFJCHJ.Clear();
		foreach (PJNPACGBAKN item4 in IAOKGBOPDJI)
		{
			item4?.MHEEICBDOEE();
		}
		IAOKGBOPDJI.Clear();
		EFAIGMCHBIF?.OFCHJEBIIKP();
		Singleton<MessageSystemEx>.Instance.RemoveListener(42052u, PMGGCCDFGJA);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IDPLBNHBINH()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (hMGNKIMGGFL == null || dataById2 == null)
		{
			return;
		}
		uint num2 = Singleton<EFEPLNMFCBB>.Instance.EEBOBBCFABK(BBADBPKMNDA);
		if (LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(num2) == null)
		{
			return;
		}
		IELACJBELFP.Clear();
		if (!(DEHEFBAMMLN.FNOOFEDENDP() is List<EOICOPLMKAL> list))
		{
			return;
		}
		List<EOICOPLMKAL> list2 = new List<EOICOPLMKAL>();
		List<EOICOPLMKAL> list3 = new List<EOICOPLMKAL>();
		foreach (EOICOPLMKAL item in list)
		{
			if (item == null)
			{
				continue;
			}
			if (!IELACJBELFP.ContainsKey((uint)item.ABJMLBBDLJF))
			{
				IELACJBELFP.Add((uint)item.ABJMLBBDLJF, item);
			}
			if (!LAHCLKJCICF)
			{
				int num3 = Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)item.ABJMLBBDLJF, BBADBPKMNDA);
				int num4 = EFEPLNMFCBB.BECPLPIDOFF((uint)item.ABJMLBBDLJF, BBADBPKMNDA);
				if (num3 >= num4)
				{
					continue;
				}
			}
			if (item.BDFCKFKNCJN)
			{
				list2.Add(item);
			}
			else
			{
				list3.Add(item);
			}
		}
		LNPBCLBBDPO.EJIOKCJNFOL(list2.Count > 0);
		if (list2.Count > 0)
		{
			for (int i = HFIOGLBBPNA.Count; i < list2.Count; i++)
			{
				HFIOGLBBPNA.Add(new MFGDPCEMNDN(CJFBPBMPGCO.GHHMGPGKEBD()));
			}
			for (int j = 0; j < list2.Count; j++)
			{
				EOICOPLMKAL eOICOPLMKAL = list2.get_Item(j);
				MFGDPCEMNDN mFGDPCEMNDN = HFIOGLBBPNA.get_Item(j);
				if (GKBIOBMGPNC.ContainsKey((uint)eOICOPLMKAL.ABJMLBBDLJF))
				{
					GKBIOBMGPNC.set_Item((uint)eOICOPLMKAL.ABJMLBBDLJF, mFGDPCEMNDN);
				}
				else
				{
					GKBIOBMGPNC.Add((uint)eOICOPLMKAL.ABJMLBBDLJF, mFGDPCEMNDN);
				}
				int kEMNHGLLPGG = Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)eOICOPLMKAL.ABJMLBBDLJF, BBADBPKMNDA);
				int kFOAFEBBGMM = EFEPLNMFCBB.BECPLPIDOFF((uint)eOICOPLMKAL.ABJMLBBDLJF, BBADBPKMNDA);
				mFGDPCEMNDN.DAKALKDNIBH(eOICOPLMKAL, PJOIKIGJCEE, kEMNHGLLPGG, kFOAFEBBGMM, EFEPLNMFCBB.OADKOHBGDPE((uint)eOICOPLMKAL.ABJMLBBDLJF, BBADBPKMNDA), DEHEFBAMMLN.SortId == 101007);
				mFGDPCEMNDN.AGHHMENBCAK(IDJOLHPECMD: true);
				mFGDPCEMNDN.BHECNODDIDJ(KHCIOABMCFN.Contains((uint)eOICOPLMKAL.ABJMLBBDLJF));
			}
			for (int k = list2.Count; k < HFIOGLBBPNA.Count; k++)
			{
				HFIOGLBBPNA.get_Item(k).AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
		for (int l = DCACLEOAGON.Count; l < list3.Count; l++)
		{
			DCACLEOAGON.Add(new MFGDPCEMNDN(GJIAMNBDIPO.GHHMGPGKEBD()));
		}
		for (int m = 0; m < list3.Count; m++)
		{
			EOICOPLMKAL eOICOPLMKAL2 = list3.get_Item(m);
			MFGDPCEMNDN mFGDPCEMNDN2 = DCACLEOAGON.get_Item(m);
			if (GKBIOBMGPNC.ContainsKey((uint)eOICOPLMKAL2.ABJMLBBDLJF))
			{
				GKBIOBMGPNC.set_Item((uint)eOICOPLMKAL2.ABJMLBBDLJF, mFGDPCEMNDN2);
			}
			else
			{
				GKBIOBMGPNC.Add((uint)eOICOPLMKAL2.ABJMLBBDLJF, mFGDPCEMNDN2);
			}
			int kEMNHGLLPGG2 = Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)eOICOPLMKAL2.ABJMLBBDLJF, BBADBPKMNDA);
			int kFOAFEBBGMM2 = EFEPLNMFCBB.BECPLPIDOFF((uint)eOICOPLMKAL2.ABJMLBBDLJF, BBADBPKMNDA);
			mFGDPCEMNDN2.DAKALKDNIBH(eOICOPLMKAL2, PJOIKIGJCEE, kEMNHGLLPGG2, kFOAFEBBGMM2, EFEPLNMFCBB.OADKOHBGDPE((uint)eOICOPLMKAL2.ABJMLBBDLJF, BBADBPKMNDA), DEHEFBAMMLN.SortId == 101007);
			mFGDPCEMNDN2.AGHHMENBCAK(IDJOLHPECMD: true);
			mFGDPCEMNDN2.BHECNODDIDJ(KHCIOABMCFN.Contains((uint)eOICOPLMKAL2.ABJMLBBDLJF));
		}
		for (int n = list3.Count; n < DCACLEOAGON.Count; n++)
		{
			DCACLEOAGON.get_Item(n).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		EGOMFPFAKDE.EJIOKCJNFOL(list3.Count != 0);
		ABDALNLHEPI.EJIOKCJNFOL(list3.Count == 0 && list2.Count == 0);
		JJCGIKMOGBP.EJIOKCJNFOL(JMIBAFKJDJF: true);
		if (list3.Count == 0 && list2.Count == 0)
		{
			if (Singleton<EFEPLNMFCBB>.Instance.CBFOOEMCFPF(BBADBPKMNDA) && !LAHCLKJCICF)
			{
				IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(597077);
				JJCGIKMOGBP.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
			else
			{
				IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(597078);
			}
		}
	}

	private void PMGGCCDFGJA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		KHCIOABMCFN.Clear();
		IDPLBNHBINH();
		OABFGHHMFJB();
		KGMGGFDNBOE();
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(597120));
	}

	private void NCHNNMEMONB()
	{
		KHCIOABMCFN.Clear();
		IDPLBNHBINH();
		OABFGHHMFJB();
		KGMGGFDNBOE();
	}

	private void DBAJCGGFNIK()
	{
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)(~checked((nuint)/*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PJOIKIGJCEE(EOICOPLMKAL KHPNDKKKENF)
	{
		uint num = (uint)KHPNDKKKENF.ABJMLBBDLJF;
		if (KHPNDKKKENF == null || !GKBIOBMGPNC.ContainsKey(num))
		{
			return;
		}
		MFGDPCEMNDN mFGDPCEMNDN = GKBIOBMGPNC.get_Item(num);
		if (mFGDPCEMNDN == null)
		{
			return;
		}
		int num2 = Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)KHPNDKKKENF.ABJMLBBDLJF, BBADBPKMNDA, DGDIOIPNKNE: true);
		int num3 = EFEPLNMFCBB.BECPLPIDOFF((uint)KHPNDKKKENF.ABJMLBBDLJF, BBADBPKMNDA);
		if (num2 >= num3)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(597068));
		}
		else if (KHCIOABMCFN.Contains(num))
		{
			KHCIOABMCFN.Remove(num);
			mFGDPCEMNDN.BHECNODDIDJ(LHAKAMMMCHM: false);
		}
		else
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
			if (dataById == null)
			{
				return;
			}
			uint num4 = dataById.CIJCPACCDMD.KBPCOLMMOPB();
			HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
			CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num4);
			if (hMGNKIMGGFL == null || dataById2 == null)
			{
				return;
			}
			uint num5 = 0u;
			if (hMGNKIMGGFL.PHLDJPJEFPJ != null)
			{
				num5 = hMGNKIMGGFL.PHLDJPJEFPJ.NABIANFCOKP;
			}
			if (num5 < (uint)(KHCIOABMCFN.Count + 1))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(597119));
			}
			else
			{
				KHCIOABMCFN.Add(num);
				mFGDPCEMNDN.BHECNODDIDJ(LHAKAMMMCHM: true);
			}
		}
		KGMGGFDNBOE();
		OABFGHHMFJB();
	}

	[CompilerGenerated]
	private void JJGGPGLLAFG(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
