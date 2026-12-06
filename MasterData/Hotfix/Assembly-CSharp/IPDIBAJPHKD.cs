using CommonFrameWork;
using UI.MultiPlatform;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IPDIBAJPHKD
{
	private const string LMHIGMEGCEM = "ChrWeaponPartsInfoItem";

	public Transform EEICGDNBCHC;

	public GameObject MLLNNPOCEDM;

	public LuaBindingNew CHGDHFKLIFB;

	public LuaBindingNew IOMJAINHOIA;

	public Text DCLHIBHKHKB;

	public Text POLLHGLNHMB;

	public Text MHMAIOOJJDF;

	public Text ALECGJNLLNK;

	public Text GCOAFIOCDJL;

	public Text JHLCGCEPODD;

	public Text DAHMOOJFHIJ;

	public Text PGNJGOFEKHH;

	public Text GCLONJHBHCB;

	public Text FJBCPPDOCDJ;

	public Text BNNDBLPMKPB;

	public Text CACFOENHGOB;

	public GFButton KKFJMLGGOOA;

	public GFButton KIMPAGMMMCC;

	public GFButton MJPABADONOO;

	public GFButton GHEGHHCBCHH;

	public Text LEFLHILHEOH;

	public TextFit AKHHNPEEKOE;

	public ScrollListChild NFEDMCDKLOO;

	public ScrollListChild KOAOKFEEHHA;

	public Image MFKJAPBBBAB;

	public RectTransform EMJIHJFHFKI;

	public RectTransform MIIBGMNJONP;

	public RectTransform KNKHDLDDBGH;

	public Image OKPEIDJDKMK;

	public Image NKJJAEKHBPJ;

	public RectTransform AEBAMEABOIO;

	public Transform JCFPCFEECPN;

	public GFButton HJDEIHOPEOH;

	public GFButton CEPPEBCIHOK;

	public GFButton EJAMAPLKEFD;

	public Transform ENLHMKDOGFD;

	public Transform OECFOCKKGLN;

	public Transform LKLNFIMFEGB;

	public Image IGDLLOEKMBM;

	public Animator ICJCKNJABHM;

	public Transform AEJKHIPKDNJ;

	public Image GCLAMIDCKEG;

	public Transform NJGOHDGAGIK;

	public Text BJCLPGBEALG;

	public CanvasGroup GABGHEHEFMJ;

	public CanvasGroup CGHCMPMGBIL;

	public RectTransform NGNOFNHIBGP;

	public GFButton PAFHGNONELH;

	private bool CGNKCMEHMNH = true;

	private static RectTransCopy MOIONMOJIJN;

	private void NLGDMMDBKPD(GameObject BPNAMLNEDMJ)
	{
		RectTransform component = BPNAMLNEDMJ.GetComponent<RectTransform>();
		MOIONMOJIJN = default;
		MOIONMOJIJN.anchoredPosition = component.anchoredPosition;
		MOIONMOJIJN.sizeDelta = component.sizeDelta;
		MOIONMOJIJN.offsetMax = component.offsetMax;
		MOIONMOJIJN.offsetMin = component.offsetMin;
		MOIONMOJIJN.pivot = component.pivot;
		MOIONMOJIJN.anchorMax = component.anchorMax;
		MOIONMOJIJN.anchorMin = component.anchorMin;
		MOIONMOJIJN.localScale = component.localScale;
	}

	public IPDIBAJPHKD(Transform NMMILDIJDLE, int JFDBEBMJNEE, bool KHGHPCHKEMA = true)
	{
		GameObject gameObject = null;
		CGNKCMEHMNH = KHGHPCHKEMA;
		if (Singleton<KLKAKCLCFMO>.Instance.MPDODOBMCNI == null || JFDBEBMJNEE + 1 > Singleton<KLKAKCLCFMO>.Instance.MPDODOBMCNI.Length || null == Singleton<KLKAKCLCFMO>.Instance.MPDODOBMCNI[JFDBEBMJNEE])
		{
			Singleton<KLKAKCLCFMO>.Instance.PHPFEMAGBEI(JFDBEBMJNEE + 1, AGLHHLLCJJN: false);
		}
		if (null == Singleton<KLKAKCLCFMO>.Instance.MPDODOBMCNI[JFDBEBMJNEE])
		{
			gameObject = Singleton<JIHMNDGPNMF>.Instance.ALIEOMDMDBN("ChrWeaponPartsInfoItem");
			Singleton<KLKAKCLCFMO>.Instance.MPDODOBMCNI[JFDBEBMJNEE] = gameObject;
			if (CGNKCMEHMNH)
			{
				NLGDMMDBKPD(gameObject);
			}
		}
		else
		{
			gameObject = Singleton<KLKAKCLCFMO>.Instance.MPDODOBMCNI[JFDBEBMJNEE];
			if (CGNKCMEHMNH)
			{
				CJBOLEGKEBF(gameObject);
			}
		}
		gameObject.SetActive(value: true);
		MLLNNPOCEDM = gameObject;
		EEICGDNBCHC = gameObject.transform;
		EEICGDNBCHC.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = gameObject.GetComponent<LuaBindingNew>();
		KNMKIAHBLMC();
	}

	private void KNMKIAHBLMC()
	{
		DCLHIBHKHKB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Name") as Text;
		POLLHGLNHMB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Type") as Text;
		MHMAIOOJJDF = CHGDHFKLIFB.JOKJKBCBJAG("mText_Quality") as Text;
		ALECGJNLLNK = CHGDHFKLIFB.JOKJKBCBJAG("mText_Num") as Text;
		GCOAFIOCDJL = CHGDHFKLIFB.JOKJKBCBJAG("mText_NumNow") as Text;
		JHLCGCEPODD = CHGDHFKLIFB.JOKJKBCBJAG("mText_Max") as Text;
		DAHMOOJFHIJ = CHGDHFKLIFB.JOKJKBCBJAG("mText_Name1") as Text;
		PGNJGOFEKHH = CHGDHFKLIFB.JOKJKBCBJAG("mText_Num1") as Text;
		GCLONJHBHCB = CHGDHFKLIFB.JOKJKBCBJAG("mText_NumBefore") as Text;
		FJBCPPDOCDJ = CHGDHFKLIFB.JOKJKBCBJAG("mText_NumNow1") as Text;
		BNNDBLPMKPB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Skill") as Text;
		CACFOENHGOB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Num2") as Text;
		KKFJMLGGOOA = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_BtnReplace") as GFButton;
		KIMPAGMMMCC = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_BtnLvUp") as GFButton;
		MJPABADONOO = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_BtnPolarity") as GFButton;
		GHEGHHCBCHH = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Calibration") as GFButton;
		LEFLHILHEOH = CHGDHFKLIFB.JOKJKBCBJAG("mTextFit_GroupDescribe") as Text;
		AKHHNPEEKOE = CHGDHFKLIFB.JOKJKBCBJAG("mTextFit_ProficiencyDescribe") as TextFit;
		NFEDMCDKLOO = CHGDHFKLIFB.JOKJKBCBJAG("mScrollListChild_BtnLock") as ScrollListChild;
		KOAOKFEEHHA = CHGDHFKLIFB.JOKJKBCBJAG("mScrollListChild_GrpItem") as ScrollListChild;
		MFKJAPBBBAB = CHGDHFKLIFB.JOKJKBCBJAG("mImg_QualityLine") as Image;
		EMJIHJFHFKI = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_PartsSkill") as RectTransform;
		MIIBGMNJONP = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GroupSkill") as RectTransform;
		KNKHDLDDBGH = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_OtherPartsSkillDescribe1") as RectTransform;
		OKPEIDJDKMK = CHGDHFKLIFB.JOKJKBCBJAG("mImg_PolarityIcon") as Image;
		NKJJAEKHBPJ = CHGDHFKLIFB.JOKJKBCBJAG("mImg_SuitIcon") as Image;
		AEBAMEABOIO = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_PartsSkill1") as RectTransform;
		if (NFEDMCDKLOO.transform.childCount < 1)
		{
			JCFPCFEECPN = Object.Instantiate(NFEDMCDKLOO.childItem, NFEDMCDKLOO.transform);
		}
		else
		{
			JCFPCFEECPN = NFEDMCDKLOO.transform.GetChild(0);
		}
		IOMJAINHOIA = JCFPCFEECPN.GetComponent<LuaBindingNew>();
		HJDEIHOPEOH = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_BtnCantLvUp") as GFButton;
		CEPPEBCIHOK = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_BtnCantPolarityConditionLv") as GFButton;
		EJAMAPLKEFD = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_BtnCantPolarityConditionEffect") as GFButton;
		IGDLLOEKMBM = CHGDHFKLIFB.JOKJKBCBJAG("mImg_TypeIcon") as Image;
		ICJCKNJABHM = CHGDHFKLIFB.JOKJKBCBJAG("mAnimator_ChrWeaponPartsInfoItem") as Animator;
		AEJKHIPKDNJ = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Action") as Transform;
		GCLAMIDCKEG = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Icon") as Image;
		NJGOHDGAGIK = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_MainAttribute") as Transform;
		BJCLPGBEALG = CHGDHFKLIFB.JOKJKBCBJAG("mText_State") as Text;
		GABGHEHEFMJ = CHGDHFKLIFB.JOKJKBCBJAG("mCanvasGroup_Lv") as CanvasGroup;
		CGHCMPMGBIL = CHGDHFKLIFB.JOKJKBCBJAG("mCanvasGroup_Text") as CanvasGroup;
		NGNOFNHIBGP = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_SpIcon") as RectTransform;
		PAFHGNONELH = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_BtnRePolarity") as GFButton;
		ENLHMKDOGFD = KKFJMLGGOOA.gameObject.transform.Find("Root/Trans_RedPoint");
		OECFOCKKGLN = KIMPAGMMMCC.gameObject.transform.Find("Root/Trans_RedPoint");
		LKLNFIMFEGB = MJPABADONOO.gameObject.transform.Find("Root/Trans_RedPoint");
	}

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MLLNNPOCEDM);
	}

	public void CJBOLEGKEBF(GameObject LLJMDMEOLKJ)
	{
		RectTransform component = LLJMDMEOLKJ.GetComponent<RectTransform>();
		component.anchoredPosition = MOIONMOJIJN.anchoredPosition;
		component.sizeDelta = MOIONMOJIJN.sizeDelta;
		component.offsetMin = MOIONMOJIJN.offsetMin;
		component.offsetMax = MOIONMOJIJN.offsetMax;
		component.anchorMin = MOIONMOJIJN.anchorMin;
		component.anchorMax = MOIONMOJIJN.anchorMax;
		component.pivot = MOIONMOJIJN.pivot;
		component.localScale = MOIONMOJIJN.localScale;
	}
}
