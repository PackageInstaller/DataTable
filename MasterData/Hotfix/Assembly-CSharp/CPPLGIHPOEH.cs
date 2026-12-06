using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CPPLGIHPOEH
{
	public Transform IIOABMACGMK;

	private uint LNELHJPOFHG;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text MJMIPKLNPOA;

	private Image LBHEJMDLBEI;

	private uint AAEKHAGJFJO;

	public void BFGDLCJNHGK()
	{
		uint num = Singleton<BNDNAEHHCIL>.Instance.KHMAMGMIHJD(AAEKHAGJFJO);
		MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num, ignoreEmpty: true);
		if (num == 0 || dataById == null)
		{
			LBHEJMDLBEI.sprite = null;
			DCLHIBHKHKB.text = string.Empty;
			MJMIPKLNPOA.text = "0";
		}
		else
		{
			LBHEJMDLBEI.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.KOEOHACHIOF);
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			MJMIPKLNPOA.text = Singleton<BNDNAEHHCIL>.Instance.JHJHPCLIPGN(num).ToString();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
	}

	private void PKBKGFGNFBL(uint LLHOLOLDGHL)
	{
		AAEKHAGJFJO = LLHOLOLDGHL;
		BFGDLCJNHGK();
	}

	public CPPLGIHPOEH(Transform IIHMKDNGOAA, uint LLHOLOLDGHL, uint BBADBPKMNDA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
		PKBKGFGNFBL(LLHOLOLDGHL);
	}
}
