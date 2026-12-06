using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KNOLIGIMGAG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class OLEBIAMIJEH
	{
		public RectTransform effectRectTrans;

		public float clickAreaEffectRate;

		internal void GKPODHAFLJP(object data)
		{
			if (!(effectRectTrans == null))
			{
				effectRectTrans.localScale = Vector3.one * clickAreaEffectRate;
				effectRectTrans.offsetMin = Vector2.zero;
				effectRectTrans.offsetMax = Vector2.zero;
			}
		}

		public OLEBIAMIJEH()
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

	private UIEventListener FAECCILOJDA;

	private readonly string[] MKPLNDEIJNA = new string[4] { "UIGuideBoxNew_Effect01", "UIGuideBoxNew_Effect02", "UIGuideBoxNew_Effect03", "UIGuideBoxNew_Effect04" };

	private LuaBindingNew EBPOFLJGDIC;

	private Image KOECAIJNHBF;

	private TextFit DBJFDPODOCA;

	private RectTransform PKOHLEGPCGM;

	private RectTransform FIJKGIAJDMF;

	private GFButton BAMAIBGKFMJ;

	private RectTransform COKGEOCJMNG;

	private Button PIENGCEEJEK;

	private Text CCLNEGHMPOF;

	private Image EFMPEBCELCB;

	private RectTransform EJENJLJPJFH;

	private RectTransform DDKJEHBNIIB;

	private Animator EOBHELMIIEL;

	private Image DGEPIOCNMNE;

	private RectTransform LEGKAFNHDAL;

	public event Action<PointerEventData> GKHEACBCKAK;

	public event Action<PointerEventData> HKKODEKGBIG;

	public event Action<PointerEventData> NCFONHLGGKK;

	public event Action<PointerEventData> KCBJEEABHAM;

	public event Action<PointerEventData> HOIFFIIGKMB;

	public event Action<PointerEventData> HNHGEIBBBEJ;

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void BONEDDNPILJ(PointerEventData IKDKPBFGCLO)
	{
		KCBJEEABHAM?.Invoke(IKDKPBFGCLO);
	}

	public KNOLIGIMGAG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	public void AGHJGAMFGBI()
	{
		DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private string PHAJDKPAKOK(uint ODMIBDPNFMB)
	{
		uint num = ODMIBDPNFMB - 1;
		if (num >= MKPLNDEIJNA.Length)
		{
			LoggerHelper.Info($"[Tutorial] GroupId: {Singleton<POIKMNKBCAF>.Instance.OOFIIEMNJEE} ClickAreaType: {ODMIBDPNFMB} 没有定义对应类型的特效");
			return null;
		}
		return MKPLNDEIJNA[num];
	}

	public GameObject FHEHOGKLJPK(uint OMDPMFDBGBO, GameObject KMACLHNAHAC, float NCLGJPKPJJD = 1f)
	{
		OLEBIAMIJEH CS_0024_003C_003E8__locals7 = new OLEBIAMIJEH();
		CS_0024_003C_003E8__locals7.clickAreaEffectRate = NCLGJPKPJJD;
		if (KMACLHNAHAC == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("goTargetCast is null!");
			return null;
		}
		if (OMDPMFDBGBO == 0)
		{
			return null;
		}
		string text = PHAJDKPAKOK(OMDPMFDBGBO);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		UnityEngine.Object obj = Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE(text, MOAEJIFDJCF: false);
		GameObject gameObject = null;
		gameObject = (GameObject)UnityEngine.Object.Instantiate(obj, KMACLHNAHAC.transform);
		gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
		Canvas canvas = gameObject.GGIKAPJFCNL<Canvas>();
		canvas.overrideSorting = true;
		canvas.sortingOrder = 2000;
		CS_0024_003C_003E8__locals7.effectRectTrans = gameObject.GetComponent<RectTransform>();
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object data) =>
		{
			if (!(CS_0024_003C_003E8__locals7.effectRectTrans == null))
			{
				CS_0024_003C_003E8__locals7.effectRectTrans.localScale = Vector3.one * CS_0024_003C_003E8__locals7.clickAreaEffectRate;
				CS_0024_003C_003E8__locals7.effectRectTrans.offsetMin = Vector2.zero;
				CS_0024_003C_003E8__locals7.effectRectTrans.offsetMax = Vector2.zero;
			}
		});
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(obj);
		return gameObject;
	}

	private void GIJKHKOKNJF()
	{
		FAECCILOJDA.LMJPEMCENCC -= LMJPEMCENCC;
		FAECCILOJDA.JCFOHGPFPIK -= JCFOHGPFPIK;
		FAECCILOJDA.NLKENMHHMMI -= NLKENMHHMMI;
		FAECCILOJDA.BONEDDNPILJ -= BONEDDNPILJ;
		FAECCILOJDA.GNADAKIKALJ -= OnDrag;
		FAECCILOJDA.DIHJNMIPNJM -= DIHJNMIPNJM;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FAECCILOJDA = MLLNNPOCEDM.AddComponent<UIEventListener>();
		BAMAIBGKFMJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
		FCHGPGONDMM(KGLHBNLBMMA: false);
		BAPLPIKFMKH();
	}

	private void DIHJNMIPNJM(PointerEventData IKDKPBFGCLO)
	{
		HNHGEIBBBEJ?.Invoke(IKDKPBFGCLO);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KOECAIJNHBF = EBPOFLJGDIC.GMBACJEEACH<Image>("m_ImageAvatar");
		DBJFDPODOCA = EBPOFLJGDIC.GMBACJEEACH<TextFit>("m_PanelText");
		PKOHLEGPCGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_TransPanel");
		FIJKGIAJDMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_TransAvatar");
		BAMAIBGKFMJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("m_SkipButton");
		COKGEOCJMNG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_BasePanel");
		PIENGCEEJEK = EBPOFLJGDIC.GMBACJEEACH<Button>("m_BtnNextScreen");
		CCLNEGHMPOF = EBPOFLJGDIC.GMBACJEEACH<Text>("m_TextName");
		EFMPEBCELCB = EBPOFLJGDIC.GMBACJEEACH<Image>("m_ImageMask");
		EJENJLJPJFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DragHandler");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		DGEPIOCNMNE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ClickBlock");
		LEGKAFNHDAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("GrpName");
	}

	private void NLKENMHHMMI(PointerEventData IKDKPBFGCLO)
	{
		NCFONHLGGKK?.Invoke(IKDKPBFGCLO);
	}

	private void LMJPEMCENCC(PointerEventData IKDKPBFGCLO)
	{
		GKHEACBCKAK?.Invoke(IKDKPBFGCLO);
	}

	private void BAPLPIKFMKH()
	{
		FAECCILOJDA.LMJPEMCENCC += LMJPEMCENCC;
		FAECCILOJDA.JCFOHGPFPIK += JCFOHGPFPIK;
		FAECCILOJDA.NLKENMHHMMI += NLKENMHHMMI;
		FAECCILOJDA.BONEDDNPILJ += BONEDDNPILJ;
		FAECCILOJDA.GNADAKIKALJ += OnDrag;
		FAECCILOJDA.DIHJNMIPNJM += DIHJNMIPNJM;
	}

	private void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		HOIFFIIGKMB?.Invoke(IKDKPBFGCLO);
	}

	public void BKJDAKJEBHC(string PPLJJKBFGDO, string LOFOELMBDBM, string FCMKJABEDAA)
	{
		DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: true);
		KOECAIJNHBF.sprite = APCFNMEIDEM.AFDBCCAENOM(PPLJJKBFGDO);
		CCLNEGHMPOF.text = LOFOELMBDBM;
		DBJFDPODOCA.text = FCMKJABEDAA;
	}

	protected GameObject PLPKAPBMKBK(uint OMDPMFDBGBO, GameObject PEDANDMBJDE, float NCLGJPKPJJD = 1f, Vector2 MKEMAJFGGCH = default(Vector2))
	{
		if (PEDANDMBJDE == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("modelGo is null!");
			return null;
		}
		string text = PHAJDKPAKOK(OMDPMFDBGBO);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		UnityEngine.Object obj = Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE(text, MOAEJIFDJCF: false);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(obj);
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(obj, MLLNNPOCEDM.transform);
		gameObject.GGIKAPJFCNL<LayoutElement>().ignoreLayout = true;
		gameObject.GGIKAPJFCNL<Canvas>();
		gameObject.transform.localScale = Vector3.one * NCLGJPKPJJD;
		Vector3 vector = NKKIJGDCLGA.NKAPEHMHMDB.WorldToScreenPoint(PEDANDMBJDE.transform.position);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(MJNHLHOIFMD, vector, Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera, out var localPoint))
		{
			gameObject.transform.localPosition = localPoint + MKEMAJFGGCH;
		}
		return gameObject;
	}

	public void LCKCMGJGKML(int BFJLIJLCNDM, Vector2 MKEMAJFGGCH)
	{
		int num = (BFJLIJLCNDM - 1) % 3;
		int num2 = (BFJLIJLCNDM - 1) / 3;
		DDKJEHBNIIB.anchorMin = new Vector2(0.5f * (float)num, 0.5f * (float)num2);
		DDKJEHBNIIB.anchorMax = new Vector2(0.5f * (float)num, 0.5f * (float)num2);
		if (BFJLIJLCNDM == 0 && MKEMAJFGGCH == Vector2.zero)
		{
			DDKJEHBNIIB.anchoredPosition = new Vector3(MKEMAJFGGCH.x - 380f, MKEMAJFGGCH.y + 50f, 0f);
		}
		else
		{
			DDKJEHBNIIB.anchoredPosition = new Vector3(MKEMAJFGGCH.x, MKEMAJFGGCH.y, 0f);
		}
		switch (BFJLIJLCNDM)
		{
		case 1:
		case 4:
		case 7:
			FIJKGIAJDMF.anchoredPosition = new Vector2(92f, 0f);
			LEGKAFNHDAL.anchoredPosition = new Vector2(206f, 0f);
			break;
		case 3:
		case 6:
		case 9:
			FIJKGIAJDMF.anchoredPosition = new Vector2(974f, 0f);
			LEGKAFNHDAL.anchoredPosition = new Vector2(702f, 0f);
			break;
		case 2:
		case 5:
		case 8:
			break;
		}
	}

	public new void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (!(MLLNNPOCEDM == null) && MLLNNPOCEDM.activeSelf != KGLHBNLBMMA)
		{
			MLLNNPOCEDM.SetActive(KGLHBNLBMMA);
			if (!KGLHBNLBMMA)
			{
				CEKNHAPFAOK();
			}
			else if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(HFAKLOGEFPC) == this)
			{
				EIDPDFOLFJB();
			}
		}
	}

	private void JCFOHGPFPIK(PointerEventData IKDKPBFGCLO)
	{
		HKKODEKGBIG?.Invoke(IKDKPBFGCLO);
	}
}
