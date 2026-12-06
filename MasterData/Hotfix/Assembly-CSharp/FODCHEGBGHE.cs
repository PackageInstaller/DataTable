using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FODCHEGBGHE
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform NFKIDPLLFGA;

	private Image JHPJPIKIHDG;

	private TextImgColorList EOONFGDHEDD;

	private Text IDELPIJMEEI;

	private TextImgColorList AFDGOIELJCC;

	private Text DCLHIBHKHKB;

	private Image FOBCCEGPHCE;

	private RectTransform LDFAEHEBNAG;

	private GFButton EPIFKAJOGFJ;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public FODCHEGBGHE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EPIFKAJOGFJ.interactable = false;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		JHPJPIKIHDG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TagColorBg");
		EOONFGDHEDD = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_TagColorBg");
		IDELPIJMEEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag");
		AFDGOIELJCC = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Tag");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		LDFAEHEBNAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSupport");
		EPIFKAJOGFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpSupport");
	}

	public void JFGGCJKOGFD(int CBJNDIILHBB, uint CABMHIFLLGP)
	{
		GBKBIPFDMCD dataById = LKPKEOCIFAI.FJCLMBEBJCD.GetDataById(CBJNDIILHBB);
		JGBCBIELGPC dataById2 = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(CABMHIFLLGP);
		bool flag = dataById == null || dataById2 == null;
		NFKIDPLLFGA.KJKHOEOBEPE(flag);
		LDFAEHEBNAG.KJKHOEOBEPE(!flag);
		if (!flag)
		{
			IDELPIJMEEI.IADCEMBKBHK(dataById.CKDEHPPKOEB.EFBNCCHMFCE);
			if (CBJNDIILHBB > 0 && CBJNDIILHBB <= AFDGOIELJCC.TextColor.Count)
			{
				IDELPIJMEEI.color = AFDGOIELJCC.TextColor.get_Item(CBJNDIILHBB - 1);
			}
			if (CBJNDIILHBB > 0 && CBJNDIILHBB <= EOONFGDHEDD.ImageColor.Count)
			{
				JHPJPIKIHDG.color = EOONFGDHEDD.ImageColor.get_Item(CBJNDIILHBB - 1);
			}
			DCLHIBHKHKB.IADCEMBKBHK(dataById2.NKJEENJHGMG.EFBNCCHMFCE);
			FOBCCEGPHCE.NOKAKOLECDM(APCFNMEIDEM.JAPCCMLLBPK(CABMHIFLLGP));
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
