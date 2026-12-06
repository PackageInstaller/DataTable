using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BGODNKHEFPJ
{
	private bool LFAFCNAEHPO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MMOHLLHGGAO;

	private GFButton GOBPNHOLIOO;

	private RectTransform HCCCMKBBEIF;

	private Image GCLAMIDCKEG;

	private RectTransform HDNOCBKKKCH;

	private Image GBPKIOJKBPO;

	private Image DIAPNHPGNKD;

	private RectTransform PFFBJCGBJHG;

	private Image LANCAKBDGPO;

	private Image CFADIOFLMKN;

	private Animator KNLOEPNJDIK;

	public void FIPFFCNEBHL(bool LFAFCNAEHPO)
	{
		this.LFAFCNAEHPO = LFAFCNAEHPO;
		PFFBJCGBJHG.gameObject.SetActive(LFAFCNAEHPO);
		GCLAMIDCKEG.gameObject.SetActive(!LFAFCNAEHPO);
		KNLOEPNJDIK.enabled = true;
		if (LFAFCNAEHPO)
		{
			HDNOCBKKKCH.gameObject.SetActive(value: false);
		}
	}

	public GFButton MJLBLFMILPK()
	{
		return GOBPNHOLIOO;
	}

	public bool LEDEDIKLPPG()
	{
		return GOBPNHOLIOO.interactable;
	}

	public void MHEEICBDOEE()
	{
	}

	public void HDAMEHKPKIH(uint DCNCKLOKFJM)
	{
		GOBPNHOLIOO.interactable = DCNCKLOKFJM < 3;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LIECKMJFODD(bool JPCEOHBHHGJ)
	{
		HDNOCBKKKCH.gameObject.SetActive(JPCEOHBHHGJ && !LFAFCNAEHPO);
	}

	public void JCDBOJLIDBB(uint BBADBPKMNDA, string IFECOKPIPNB)
	{
		string text = Singleton<MGAKAMGODCN>.Instance.GDCAOPLKHAH(BBADBPKMNDA);
		if (text != "")
		{
			string cLPIBAHMDDP = $"ActivityTheme_B/{text}/Main/{IFECOKPIPNB}";
			GCLAMIDCKEG.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP);
			string cLPIBAHMDDP2 = $"ActivityTheme_B/{text}/Main/Icon_ActivityThemeBMainPanel_Btn_End";
			LANCAKBDGPO.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP2);
			string cLPIBAHMDDP3 = $"ActivityTheme_B/{text}/Main/Img_ActivityThemeBMainPanel_BtnBg_End";
			CFADIOFLMKN.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP3);
			string cLPIBAHMDDP4 = $"ActivityTheme_B/{text}/Main/Img_ActivityThemeBMainPanel_BtnBg";
			GBPKIOJKBPO.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP4);
			string cLPIBAHMDDP5 = $"ActivityTheme_B/{text}/Main/Img_ActivityThemeBMainPanel_BtnHL";
			DIAPNHPGNKD.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP5);
		}
	}

	public BGODNKHEFPJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MMOHLLHGGAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Store");
		GOBPNHOLIOO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ActivityThemeBMainModuleItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DIAPNHPGNKD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HL");
		PFFBJCGBJHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_End");
		LANCAKBDGPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EndIcon");
		CFADIOFLMKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Mask");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public Text GHANPBPAOJN()
	{
		return MMOHLLHGGAO;
	}
}
