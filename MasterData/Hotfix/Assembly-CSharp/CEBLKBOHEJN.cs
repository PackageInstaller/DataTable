using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CEBLKBOHEJN
{
	private LuaBindingNew CHGDHFKLIFB;

	public Button PJMPPHACKOG;

	public Button CBFKLNKKAKD;

	public Transform HKPHMECOHBG;

	public Image GDHAIEDCLNK;

	public Image EBMOAEHCPGO;

	public Text FPLOPAFPHBB;

	public Text DBJBADLEJAH;

	public Transform OHCMINHGGDP;

	public Image NCPKHOPLFNB;

	public Text GHCJIMJFFMH;

	public Text FLDLFMDGGPP;

	public Button CIFDFKPAFCM;

	public Button JLHEIBPELFI;

	public Button JOHHEJONBLL;

	public Button MCOIMBBGKMO;

	public Button OKEJJGOBLIK;

	public Transform AMIMPDEGOND;

	public Transform ANNFFKPFFMJ;

	public Slider CBIIIPEBECF;

	public Text HIDOOAPCHKC;

	public Text NPIHAAEBPJI;

	public Text NFFAKKOHOIG;

	public Text LBFIFONDBJF;

	public Transform MOPJIGGHDDM;

	public Transform MMECMFEGJCL;

	public Transform DGNGLABNLHI;

	public Transform NNNPGINJGOG;

	public Transform JNNGJGMMHAP;

	private Transform LBOKPBGOGNP;

	public CEBLKBOHEJN(Transform KMJIHGABOMM)
	{
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		PJMPPHACKOG = MHCKECCEIAH.LAHMENLJLNI(CHGDHFKLIFB.JOKJKBCBJAG("BtnClose") as Transform);
		CBFKLNKKAKD = BJELBPNBMGF.HFDJAMHIMAA<Button>(CHGDHFKLIFB.JOKJKBCBJAG("BtnBgClose") as Transform);
		HKPHMECOHBG = CHGDHFKLIFB.JOKJKBCBJAG("TransSuppplyContent") as Transform;
		FPLOPAFPHBB = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("TxtSupply") as Transform);
		OHCMINHGGDP = CHGDHFKLIFB.JOKJKBCBJAG("TransElementRoot") as Transform;
		DBJBADLEJAH = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("TxtSupplyAttr") as Transform);
		JNNGJGMMHAP = CHGDHFKLIFB.JOKJKBCBJAG("TransGrpItem") as Transform;
		LBOKPBGOGNP = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSupplyItem.prefab", MOAEJIFDJCF: false), JNNGJGMMHAP, worldPositionStays: false).transform;
		LBOKPBGOGNP.GetComponent<Button>().enabled = false;
		LuaBindingNew component = LBOKPBGOGNP.transform.GetComponent<LuaBindingNew>();
		GDHAIEDCLNK = component.JOKJKBCBJAG("mImg_Icon") as Image;
		EBMOAEHCPGO = component.JOKJKBCBJAG("mImg_Rank") as Image;
		NNNPGINJGOG = component.JOKJKBCBJAG("TransDefault") as Transform;
		GameObject gameObject = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComElementItemV2.prefab", MOAEJIFDJCF: false), OHCMINHGGDP, worldPositionStays: false);
		NCPKHOPLFNB = BJELBPNBMGF.HFDJAMHIMAA<Image>(gameObject.transform.Find("Image_ElementIcon"));
		GHCJIMJFFMH = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("TxtSupplyDes") as Transform);
		FLDLFMDGGPP = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("TxtSupplyNum") as Transform);
		CIFDFKPAFCM = MHCKECCEIAH.LAHMENLJLNI(CHGDHFKLIFB.JOKJKBCBJAG("BtnAddSupply") as Transform);
		JLHEIBPELFI = MHCKECCEIAH.LAHMENLJLNI(CHGDHFKLIFB.JOKJKBCBJAG("BtnReplace") as Transform);
		AMIMPDEGOND = CHGDHFKLIFB.JOKJKBCBJAG("TransHasInstall") as Transform;
		ANNFFKPFFMJ = CHGDHFKLIFB.JOKJKBCBJAG("TransQuickBuy") as Transform;
		OKEJJGOBLIK = MHCKECCEIAH.LAHMENLJLNI(CHGDHFKLIFB.JOKJKBCBJAG("BtnBuy") as Transform);
		JOHHEJONBLL = MHCKECCEIAH.LAHMENLJLNI(CHGDHFKLIFB.JOKJKBCBJAG("BtnBuyAdd") as Transform);
		MCOIMBBGKMO = MHCKECCEIAH.LAHMENLJLNI(CHGDHFKLIFB.JOKJKBCBJAG("BtnBuyReduce") as Transform);
		CBIIIPEBECF = BJELBPNBMGF.HFDJAMHIMAA<Slider>(CHGDHFKLIFB.JOKJKBCBJAG("SliderSupply") as Transform);
		HIDOOAPCHKC = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("TxtCurBuyNum") as Transform);
		LBFIFONDBJF = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("TxtCostNum") as Transform);
		NPIHAAEBPJI = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("TxtSliderMinNum") as Transform);
		NFFAKKOHOIG = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("TxtSliderMaxNum") as Transform);
		MOPJIGGHDDM = CHGDHFKLIFB.JOKJKBCBJAG("TransScreen") as Transform;
		MMECMFEGJCL = CHGDHFKLIFB.JOKJKBCBJAG("TransScreenList") as Transform;
		DGNGLABNLHI = CHGDHFKLIFB.JOKJKBCBJAG("TransRoot") as Transform;
	}
}
