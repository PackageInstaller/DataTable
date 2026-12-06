using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HJADELIMMML
{
	private uint LNELHJPOFHG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GNKBGIIPLIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Image JLAOPHIJGLJ;

	public HJADELIMMML(Transform IIHMKDNGOAA, uint BBADBPKMNDA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
	}

	public void JKLIIMJACDL(uint IODEHIBODGP)
	{
		if (IODEHIBODGP != 0)
		{
			uint lLHOLOLDGHL = Singleton<BNDNAEHHCIL>.Instance.AHAHBJEAANL(IODEHIBODGP);
			BGDEGEFKNLC(lLHOLOLDGHL);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
	}

	public void BGDEGEFKNLC(uint LLHOLOLDGHL)
	{
		GNKBGIIPLIC.text = $"{LLHOLOLDGHL:D2}";
		uint num = Singleton<BNDNAEHHCIL>.Instance.KHMAMGMIHJD(LLHOLOLDGHL);
		MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num, ignoreEmpty: true);
		if (num == 0 || dataById == null)
		{
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", "Avatar_Head_Unknown");
			DCLHIBHKHKB.text = string.Empty;
			GAPBBEOBNKF.text = string.Empty;
		}
		else
		{
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.AFMGAJCPLGL);
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
			GAPBBEOBNKF.text = Singleton<BNDNAEHHCIL>.Instance.JHJHPCLIPGN(num).ToString();
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK);
		}
	}
}
