using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LGJIFFJBFBP
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform OFCJMDJHHLK;

	private RectTransform AOJJFFHAACK;

	private RectTransform NFAFKLNDPIL;

	private RectTransform BMBMCBBAEMK;

	private Text LDIMAGLOLCN;

	private Text DCLHIBHKHKB;

	private TextImgColorList LBOMDEGGEMG;

	private Image GBPKIOJKBPO;

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OFCJMDJHHLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BgNormalEmoji");
		AOJJFFHAACK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BgNowEmoji");
		NFAFKLNDPIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BgNormalNum");
		BMBMCBBAEMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BgNowNum");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LBOMDEGGEMG = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Des");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
	}

	public LGJIFFJBFBP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint IHCHOJFOAAJ)
	{
		bool flag = IHCHOJFOAAJ == Singleton<BKEHAFOPMIA>.Instance.EBKFIDGMLLM;
		OFCJMDJHHLK.KJKHOEOBEPE(!flag);
		AOJJFFHAACK.KJKHOEOBEPE(flag);
		NFAFKLNDPIL.KJKHOEOBEPE(!flag);
		BMBMCBBAEMK.KJKHOEOBEPE(flag);
		CJLKJKECION dataById = LKPKEOCIFAI.CCGFEDMGJKD.GetDataById(IHCHOJFOAAJ);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		LDIMAGLOLCN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(805017), dataById.FKGFNGJKOON);
		GBPKIOJKBPO.color = LBOMDEGGEMG.TextColor.get_Item(JFDBEBMJNEE);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
