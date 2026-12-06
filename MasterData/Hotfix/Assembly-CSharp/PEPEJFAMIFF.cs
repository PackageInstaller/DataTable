using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PEPEJFAMIFF
{
	private const string LMHIGMEGCEM = "ChrWeaponCompareItem";

	public Transform EEICGDNBCHC;

	public GameObject MLLNNPOCEDM;

	public LuaBindingNew CHGDHFKLIFB;

	public Text DCLHIBHKHKB;

	public Text POLLHGLNHMB;

	public Image OGPNECGCLGP;

	public RectTransform CMOKFAMFDIG;

	public Text ALECGJNLLNK;

	public Text GCOAFIOCDJL;

	public Text JHLCGCEPODD;

	public Text MOEDAPCIJMG;

	public Text GAPBBEOBNKF;

	public Text DAHMOOJFHIJ;

	public Text NOHHBAEPKHK;

	public Text DBFHOHHAFIG;

	public TextFit BBCOIGJDEBN;

	public TextFit GEAMLDDKMNK;

	public TextFit LEFLHILHEOH;

	public TextFit AKHHNPEEKOE;

	public ScrollListChild FAALMOIFKAC;

	public RectTransform PNFOGFANJHP;

	public Image KNGEOLAIADA;

	public RectTransform OKECPCAHFLI;

	public RectTransform BDJJHOEHKGM;

	public RectTransform CPOJOKLNOHO;

	public RectTransform EMJIHJFHFKI;

	public RectTransform NIBOFIGNNCJ;

	public RectTransform MIIBGMNJONP;

	public Image NKJJAEKHBPJ;

	public RectTransform NAPEKAFPKIE;

	private void KNMKIAHBLMC()
	{
		OGPNECGCLGP = CHGDHFKLIFB.JOKJKBCBJAG("mImg_QualityColorLine") as Image;
		DCLHIBHKHKB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Name") as Text;
		POLLHGLNHMB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Type") as Text;
		CMOKFAMFDIG = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_WeaponPartsEquipe") as RectTransform;
		ALECGJNLLNK = CHGDHFKLIFB.JOKJKBCBJAG("mText_Num") as Text;
		GCOAFIOCDJL = CHGDHFKLIFB.JOKJKBCBJAG("mText_NumNow") as Text;
		JHLCGCEPODD = CHGDHFKLIFB.JOKJKBCBJAG("mText_Max") as Text;
		MOEDAPCIJMG = CHGDHFKLIFB.JOKJKBCBJAG("mText_SkillName") as Text;
		GAPBBEOBNKF = CHGDHFKLIFB.JOKJKBCBJAG("mText_Lv") as Text;
		DAHMOOJFHIJ = CHGDHFKLIFB.JOKJKBCBJAG("mText_Name1") as Text;
		NOHHBAEPKHK = CHGDHFKLIFB.JOKJKBCBJAG("mText_SkillName1") as Text;
		DBFHOHHAFIG = CHGDHFKLIFB.JOKJKBCBJAG("mText_Lv1") as Text;
		BBCOIGJDEBN = CHGDHFKLIFB.JOKJKBCBJAG("mTextFit_Describe") as TextFit;
		GEAMLDDKMNK = CHGDHFKLIFB.JOKJKBCBJAG("mTextFit_Describe1") as TextFit;
		LEFLHILHEOH = CHGDHFKLIFB.JOKJKBCBJAG("mTextFit_GroupDescribe") as TextFit;
		AKHHNPEEKOE = CHGDHFKLIFB.JOKJKBCBJAG("mTextFit_ProficiencyDescribe") as TextFit;
		FAALMOIFKAC = CHGDHFKLIFB.JOKJKBCBJAG("mScrollListChild_Content") as ScrollListChild;
		PNFOGFANJHP = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_ExclusiveEffect") as RectTransform;
		KNGEOLAIADA = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Num") as Image;
		OKECPCAHFLI = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_WeaponSkill") as RectTransform;
		BDJJHOEHKGM = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Activated") as RectTransform;
		CPOJOKLNOHO = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_NotActivated") as RectTransform;
		EMJIHJFHFKI = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_PartsSkill") as RectTransform;
		NIBOFIGNNCJ = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Proficiency") as RectTransform;
		MIIBGMNJONP = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GroupSkill") as RectTransform;
		NKJJAEKHBPJ = CHGDHFKLIFB.JOKJKBCBJAG("mImg_SuitIcon") as Image;
		NAPEKAFPKIE = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Layout") as RectTransform;
	}

	public PEPEJFAMIFF(Transform NMMILDIJDLE, int JFDBEBMJNEE)
	{
		GameObject gameObject = null;
		if (Singleton<KLKAKCLCFMO>.Instance.ABJKLBIEKNM == null || JFDBEBMJNEE + 1 > Singleton<KLKAKCLCFMO>.Instance.ABJKLBIEKNM.Length || null == Singleton<KLKAKCLCFMO>.Instance.ABJKLBIEKNM[JFDBEBMJNEE])
		{
			Singleton<KLKAKCLCFMO>.Instance.PHPFEMAGBEI(JFDBEBMJNEE + 1, AGLHHLLCJJN: false);
		}
		if (null == Singleton<KLKAKCLCFMO>.Instance.ABJKLBIEKNM[JFDBEBMJNEE])
		{
			gameObject = Singleton<JIHMNDGPNMF>.Instance.ALIEOMDMDBN("ChrWeaponCompareItem");
			Singleton<KLKAKCLCFMO>.Instance.ABJKLBIEKNM[JFDBEBMJNEE] = gameObject;
		}
		else
		{
			gameObject = Singleton<KLKAKCLCFMO>.Instance.ABJKLBIEKNM[JFDBEBMJNEE];
		}
		gameObject.SetActive(value: true);
		MLLNNPOCEDM = gameObject;
		EEICGDNBCHC = gameObject.transform;
		EEICGDNBCHC.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = gameObject.GetComponent<LuaBindingNew>();
		KNMKIAHBLMC();
	}
}
