using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class CIFENBBPDJJ
{
	private GameObject HIBKCGELMJI;

	private LuaBindingNew LHEBNPAEMOH;

	[CompilerGenerated]
	private RectTransform EIJPCJIILFC__BackingField;

	[CompilerGenerated]
	private RectTransform HOALKEPOMGC__BackingField;

	[CompilerGenerated]
	private Text GOOBJAJINIK__BackingField;

	[CompilerGenerated]
	private Text NAPBFBAKJEF__BackingField;

	[CompilerGenerated]
	private RectTransform GCMEEAFLMDB__BackingField;

	[CompilerGenerated]
	private Image BJHDJKCNCCF__BackingField;

	[CompilerGenerated]
	private RectTransform DAFFCNIHJHN__BackingField;

	[CompilerGenerated]
	private Button CAEGFOGJHCB__BackingField;

	[CompilerGenerated]
	private Button IDEHHHHICMB__BackingField;

	[CompilerGenerated]
	private Image JPGMJHNAHHK__BackingField;

	[CompilerGenerated]
	private Animator MGHIKCCHLGE__BackingField;

	public RectTransform MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EIJPCJIILFC__BackingField = value;
		}
	}

	public RectTransform MOAOKKHEJPD
	{
		[CompilerGenerated]
		get
		{
			return HOALKEPOMGC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HOALKEPOMGC__BackingField = value;
		}
	}

	public Text HJOJMEPFFPM
	{
		[CompilerGenerated]
		get
		{
			return GOOBJAJINIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GOOBJAJINIK__BackingField = value;
		}
	}

	public Text IDBHMFEEAAF
	{
		[CompilerGenerated]
		get
		{
			return NAPBFBAKJEF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NAPBFBAKJEF__BackingField = value;
		}
	}

	public RectTransform PHCPLBIGLIO
	{
		[CompilerGenerated]
		get
		{
			return GCMEEAFLMDB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCMEEAFLMDB__BackingField = value;
		}
	}

	public Image FIDECDNDMFM
	{
		[CompilerGenerated]
		get
		{
			return BJHDJKCNCCF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BJHDJKCNCCF__BackingField = value;
		}
	}

	public RectTransform FOLOIMILFNF
	{
		[CompilerGenerated]
		get
		{
			return DAFFCNIHJHN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DAFFCNIHJHN__BackingField = value;
		}
	}

	public Button JPMDJNHLIAF
	{
		[CompilerGenerated]
		get
		{
			return CAEGFOGJHCB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CAEGFOGJHCB__BackingField = value;
		}
	}

	public Button BNFCFLKDEGN
	{
		[CompilerGenerated]
		get
		{
			return IDEHHHHICMB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IDEHHHHICMB__BackingField = value;
		}
	}

	public Image DAJAOOADPII
	{
		[CompilerGenerated]
		get
		{
			return JPGMJHNAHHK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JPGMJHNAHHK__BackingField = value;
		}
	}

	public Animator HOBEMOAPPDO
	{
		[CompilerGenerated]
		get
		{
			return MGHIKCCHLGE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MGHIKCCHLGE__BackingField = value;
		}
	}

	public bool AFFJPPPMDLD => HIBKCGELMJI != null;

	private bool AJCOOPAFANM()
	{
		try
		{
			LHEBNPAEMOH = HIBKCGELMJI.GetComponent<LuaBindingNew>();
			MOAOKKHEJPD = JLMICOGNMBA<RectTransform>("mTrans_Root", "Root");
			HJOJMEPFFPM = JLMICOGNMBA<Text>("m_PanelText", "Text_Details");
			IDBHMFEEAAF = JLMICOGNMBA<Text>("m_TextName", "Text_Name");
			PHCPLBIGLIO = JLMICOGNMBA<RectTransform>("GrpName", "GrpName");
			FIDECDNDMFM = JLMICOGNMBA<Image>("m_ImageAvatar", "Img_Avatar");
			FOLOIMILFNF = JLMICOGNMBA<RectTransform>("m_TransAvatar", "GrpAvatar");
			JPMDJNHLIAF = JLMICOGNMBA<Button>("m_SkipButton", "Btn_Skip");
			BNFCFLKDEGN = JLMICOGNMBA<Button>("m_BtnNextScreen", "NextScreen");
			DAJAOOADPII = JLMICOGNMBA<Image>("mImage_ClickBlock", "ClickBlock");
			HOBEMOAPPDO = JLMICOGNMBA<Animator>("mAnimator", null);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} dialog prefab bind failed: {1}", "[DarKovGuide]", arg));
			return false;
		}
		if (MOAOKKHEJPD != null && HJOJMEPFFPM != null)
		{
			return true;
		}
		ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] dialog prefab parts missing" + $" box={MOAOKKHEJPD != null} detail={HJOJMEPFFPM != null}");
		return false;
	}

	public GameObject PIAGODDNFLK()
	{
		GameObject hIBKCGELMJI = HIBKCGELMJI;
		if (hIBKCGELMJI != null)
		{
			AMAIFFJNPBO(KJJHANHNNLG: false);
		}
		HIBKCGELMJI = null;
		LHEBNPAEMOH = null;
		MEEDMDMIPFM = null;
		MOAOKKHEJPD = null;
		HJOJMEPFFPM = null;
		IDBHMFEEAAF = null;
		PHCPLBIGLIO = null;
		FIDECDNDMFM = null;
		FOLOIMILFNF = null;
		JPMDJNHLIAF = null;
		BNFCFLKDEGN = null;
		DAJAOOADPII = null;
		HOBEMOAPPDO = null;
		return hIBKCGELMJI;
	}

	public void FKBEHNIDJED()
	{
		GameObject gameObject = PIAGODDNFLK();
		if (gameObject != null)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public bool LCDPGLOIAGK(RectTransform NMMILDIJDLE, bool KJJHANHNNLG)
	{
		if (HIBKCGELMJI != null)
		{
			return true;
		}
		if (NMMILDIJDLE == null)
		{
			return false;
		}
		GameObject gameObject = JMNEMOBDLJN();
		if (gameObject == null)
		{
			return false;
		}
		try
		{
			HIBKCGELMJI = UnityEngine.Object.Instantiate(gameObject, NMMILDIJDLE, worldPositionStays: false);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} dialog prefab instantiate failed: {1}", "[DarKovGuide]", arg));
			HIBKCGELMJI = null;
			return false;
		}
		MEEDMDMIPFM = ((HIBKCGELMJI != null) ? (HIBKCGELMJI.transform as RectTransform) : null);
		if (MEEDMDMIPFM == null)
		{
			FKBEHNIDJED();
			return false;
		}
		CNGIIHMCKKL.CNKNDIFCNKF(MEEDMDMIPFM);
		if (!AJCOOPAFANM())
		{
			FKBEHNIDJED();
			return false;
		}
		FPMHIPCAFID(KJJHANHNNLG);
		return true;
	}

	private void AMAIFFJNPBO(bool KJJHANHNNLG)
	{
		if (MEEDMDMIPFM == null)
		{
			return;
		}
		Graphic[] componentsInChildren = MEEDMDMIPFM.GetComponentsInChildren<Graphic>(includeInactive: true);
		foreach (Graphic graphic in componentsInChildren)
		{
			if (!(graphic == null))
			{
				bool flag = JPMDJNHLIAF != null && graphic.transform.IsChildOf(JPMDJNHLIAF.transform);
				graphic.raycastTarget = flag & KJJHANHNNLG;
			}
		}
	}

	public CIFENBBPDJJ()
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

	private static GameObject JMNEMOBDLJN()
	{
		string text = "Assets/_UI/Guide/DarKovGuideBaseDialog.prefab";
		try
		{
			GameObject gameObject = PBBDCHLHEGL.EOOJPPCBNLE<GameObject>(text);
			if (gameObject == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] dialog prefab missing path=" + text);
			}
			return gameObject;
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} dialog prefab load failed path={1} err={2}", "[DarKovGuide]", text, arg));
			return null;
		}
	}

	private T JLMICOGNMBA<T>(string BOMHHCJPABE, string IDCDGIOHPGO) where T : Component
	{
		T val = null;
		if (LHEBNPAEMOH != null)
		{
			val = LHEBNPAEMOH.GMBACJEEACH<T>(BOMHHCJPABE);
		}
		if (val != null)
		{
			return val;
		}
		if (string.IsNullOrEmpty(IDCDGIOHPGO))
		{
			return null;
		}
		Transform transform = CNGIIHMCKKL.JICBBPKPFFC(HIBKCGELMJI.transform, IDCDGIOHPGO);
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<T>();
	}

	public void FPMHIPCAFID(bool KJJHANHNNLG)
	{
		if (JPMDJNHLIAF != null)
		{
			JPMDJNHLIAF.interactable = KJJHANHNNLG;
			GameObject gameObject = JPMDJNHLIAF.gameObject;
			if (gameObject.activeSelf != KJJHANHNNLG)
			{
				gameObject.SetActive(KJJHANHNNLG);
			}
		}
		AMAIFFJNPBO(KJJHANHNNLG);
	}
}
