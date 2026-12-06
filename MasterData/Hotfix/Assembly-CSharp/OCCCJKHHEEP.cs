using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCCCJKHHEEP : IIGFEDEEJDA
{
	private RectTransform AKELKEOAJHF;

	private RectTransform GDIOPFEDDKM;

	private Image GGHDLLOLDLN;

	private Text FLIMFFGBMFM;

	private Text PJCHFFMBPMP;

	private RectTransform LIPMPLMGEJB;

	private GameObject GGNKBIBJAFM;

	private CanvasGroup MPLNJLIHEDD;

	private Sprite PDCHINNIKOO(string LJOKKHADJFE)
	{
		Sprite result = null;
		if (!MFOJJCADFLK.FNGCCMMKDEK(LJOKKHADJFE))
		{
			result = APCFNMEIDEM.AFDBCCAENOM(LJOKKHADJFE);
		}
		return result;
	}

	protected override void MIBADDELPJD()
	{
		LuaBindingNew component = JPBINDCFGPI.GetComponent<LuaBindingNew>();
		AKELKEOAJHF = component.GMBACJEEACH<RectTransform>("m_TransAvatar");
		GDIOPFEDDKM = component.GMBACJEEACH<RectTransform>("GrpName");
		GGHDLLOLDLN = component.GMBACJEEACH<Image>("m_ImageAvatar");
		FLIMFFGBMFM = component.GMBACJEEACH<Text>("m_TextName");
		PJCHFFMBPMP = component.GMBACJEEACH<Text>("m_PanelText");
		LIPMPLMGEJB = component.GMBACJEEACH<RectTransform>("mTrans_Root");
		GGNKBIBJAFM = component.GMBACJEEACH<Component>("m_TransAvatar").gameObject;
		MPLNJLIHEDD = LIPMPLMGEJB.GetComponent<CanvasGroup>();
	}

	public override void FJCKNDEFDKB(ABLIPPCGLLA DMLAAAJAFLL)
	{
		base.FJCKNDEFDKB(DMLAAAJAFLL);
		if (DMLAAAJAFLL == null)
		{
			NKPCJIMOOLG.NHADPLDNKPF("传入的DialoguePageData数据为空，无法更新对话。");
			return;
		}
		if (!JPBINDCFGPI.activeInHierarchy)
		{
			JPBINDCFGPI.SetActive(value: true);
		}
		CKAPHICAFCE cKAPHICAFCE = Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH();
		Sprite sprite = null;
		switch (cKAPHICAFCE)
		{
		case CKAPHICAFCE.Male:
			sprite = PDCHINNIKOO(DMLAAAJAFLL.FJFJHNBDGDA);
			break;
		case CKAPHICAFCE.Female:
			sprite = PDCHINNIKOO(DMLAAAJAFLL.FOBAMNDJMAL);
			break;
		}
		if (sprite == null)
		{
			GGNKBIBJAFM.SetActive(value: false);
		}
		else
		{
			GGNKBIBJAFM.SetActive(value: true);
			GGHDLLOLDLN.sprite = sprite;
		}
		if (JPKBLHJDOAI.MEKONCAOKFG(DMLAAAJAFLL.LOFOELMBDBM) == LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE)
		{
			FLIMFFGBMFM.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		}
		else
		{
			FLIMFFGBMFM.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
		}
		Vector2 mKEMAJFGGCH;
		int bFJLIJLCNDM;
		if (DMLAAAJAFLL.DPPLNGGEECB.Count != 3)
		{
			mKEMAJFGGCH = Vector2.zero;
			bFJLIJLCNDM = 2;
		}
		else
		{
			bFJLIJLCNDM = DMLAAAJAFLL.DPPLNGGEECB[0];
			mKEMAJFGGCH = new Vector2(DMLAAAJAFLL.DPPLNGGEECB[1], DMLAAAJAFLL.DPPLNGGEECB[2]);
		}
		CNCAAIMNNAO(LIPMPLMGEJB, bFJLIJLCNDM, mKEMAJFGGCH);
		if (KBEBLHEANKM.LHPJEEKKJCE() && cKAPHICAFCE == CKAPHICAFCE.Female)
		{
			PJCHFFMBPMP.text = DMLAAAJAFLL.OOCDACDOOPE.EFBNCCHMFCE;
		}
		else
		{
			PJCHFFMBPMP.text = DMLAAAJAFLL.EFAOABPGIJN.EFBNCCHMFCE;
		}
	}

	public OCCCJKHHEEP(GameObject IIHMKDNGOAA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -17;
		/*Error near IL_0004: Unknown opcode: 0xF7*/;
	}

	public override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		MPLNJLIHEDD.alpha = 0f;
	}

	public override void ENGADFKMDHK()
	{
		MPLNJLIHEDD.alpha = 0f;
		base.ENGADFKMDHK();
	}

	private void CNCAAIMNNAO(RectTransform APGDOBGPBLP, int BFJLIJLCNDM, Vector2 MKEMAJFGGCH)
	{
		int num = (BFJLIJLCNDM - 1) % 3;
		int num2 = (BFJLIJLCNDM - 1) / 3;
		APGDOBGPBLP.anchorMin = new Vector2(0.5f * (float)num, 0.5f * (float)num2);
		APGDOBGPBLP.anchorMax = new Vector2(0.5f * (float)num, 0.5f * (float)num2);
		if (BFJLIJLCNDM == 2 && MKEMAJFGGCH == Vector2.zero)
		{
			APGDOBGPBLP.anchoredPosition = new Vector3(MKEMAJFGGCH.x - 380f, MKEMAJFGGCH.y + 50f, 0f);
		}
		else
		{
			APGDOBGPBLP.anchoredPosition = new Vector3(MKEMAJFGGCH.x, MKEMAJFGGCH.y, 0f);
		}
		switch (BFJLIJLCNDM)
		{
		case 1:
		case 4:
		case 7:
			AKELKEOAJHF.anchoredPosition = new Vector2(92f, 0f);
			GDIOPFEDDKM.anchoredPosition = new Vector2(206f, 0f);
			GDIOPFEDDKM.pivot = new Vector2(0f, 1f);
			break;
		case 3:
		case 6:
		case 9:
			AKELKEOAJHF.anchoredPosition = new Vector2(974f, 0f);
			GDIOPFEDDKM.anchoredPosition = new Vector2(0f, 0f);
			GDIOPFEDDKM.pivot = new Vector2(1f, 1f);
			break;
		case 2:
		case 5:
		case 8:
			break;
		}
	}
}
