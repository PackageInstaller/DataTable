using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BAABIPIBICP
{
	private const string LMHIGMEGCEM = "ComPropsDetailsItemV3";

	public Transform EEICGDNBCHC;

	public GameObject MLLNNPOCEDM;

	public LuaBindingNew CHGDHFKLIFB;

	public LuaBindingNew CLJMGNOMANF;

	public LuaBindingNew EGBGKPPLNCH;

	public LuaBindingNew CNFFNONIHLH;

	public LuaBindingNew GMJMHMBBCIG;

	public LuaBindingNew DABGEMBDCEK;

	public LuaBindingNew BCAJFDDMFDL;

	public LuaBindingNew IOMJAINHOIA;

	public ScrollListChild ADHPFCFBIIK;

	public Image OGPNECGCLGP;

	public Text DCLHIBHKHKB;

	public Text POLLHGLNHMB;

	public Transform JCFPCFEECPN;

	public Transform KIOBOOIKMCE;

	public void IHGMDEDLCKK()
	{
		OGPNECGCLGP = CHGDHFKLIFB.JOKJKBCBJAG("mImg_QualityColorLine") as Image;
		DCLHIBHKHKB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Name") as Text;
		POLLHGLNHMB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Type") as Text;
		ScrollListChild scrollListChild = CHGDHFKLIFB.JOKJKBCBJAG("mScrollListChild_Lock") as ScrollListChild;
		if (scrollListChild.transform.childCount < 1)
		{
			JCFPCFEECPN = Object.Instantiate(scrollListChild.childItem, scrollListChild.transform);
		}
		else
		{
			JCFPCFEECPN = scrollListChild.transform.GetChild(0);
		}
		IOMJAINHOIA = JCFPCFEECPN.GetComponent<LuaBindingNew>();
	}

	public void NHIBLOGKJME(EBKMAMIFONH CJLBLCJMDAL)
	{
		if (CJLBLCJMDAL == EBKMAMIFONH.Equip)
		{
			GMJMHMBBCIG.gameObject.SetActive(value: true);
		}
	}

	public BAABIPIBICP(Transform NMMILDIJDLE, int JFDBEBMJNEE)
	{
		GameObject gameObject = null;
		if (Singleton<KLKAKCLCFMO>.Instance.MMNMJJIAINM == null || JFDBEBMJNEE + 1 > Singleton<KLKAKCLCFMO>.Instance.MMNMJJIAINM.Length || null == Singleton<KLKAKCLCFMO>.Instance.MMNMJJIAINM[JFDBEBMJNEE])
		{
			Singleton<KLKAKCLCFMO>.Instance.PHPFEMAGBEI(JFDBEBMJNEE + 1, AGLHHLLCJJN: false);
		}
		if (null == Singleton<KLKAKCLCFMO>.Instance.MMNMJJIAINM[JFDBEBMJNEE])
		{
			gameObject = Singleton<JIHMNDGPNMF>.Instance.BEPJPHMCGMM("ComPropsDetailsItemV3");
			Singleton<KLKAKCLCFMO>.Instance.MMNMJJIAINM[JFDBEBMJNEE] = gameObject;
		}
		else
		{
			gameObject = Singleton<KLKAKCLCFMO>.Instance.MMNMJJIAINM[JFDBEBMJNEE];
		}
		gameObject.SetActive(value: true);
		MLLNNPOCEDM = gameObject;
		EEICGDNBCHC = gameObject.transform;
		EEICGDNBCHC.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = gameObject.GetComponent<LuaBindingNew>();
		RectTransform rectTransform = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_ItemContent") as RectTransform;
		CLJMGNOMANF = rectTransform.GetComponent<LuaBindingNew>();
		RectTransform rectTransform2 = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_WeaponPartContent") as RectTransform;
		CNFFNONIHLH = rectTransform2.GetComponent<LuaBindingNew>();
		RectTransform rectTransform3 = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_EquipContent") as RectTransform;
		GMJMHMBBCIG = rectTransform3.GetComponent<LuaBindingNew>();
		RectTransform rectTransform4 = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_UAVContent") as RectTransform;
		DABGEMBDCEK = rectTransform4.GetComponent<LuaBindingNew>();
		IHGMDEDLCKK();
	}
}
