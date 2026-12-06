using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GPLAGMOLFNA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image IIFOGNJODMD;

	private Text FBJLEFJNJPB;

	private UIRichText IJKNEPHEBOP;

	public GPLAGMOLFNA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint CMIJCFHPPEM)
	{
		BGEEAGJOFJG dataById = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(CMIJCFHPPEM);
		GCBPHKHPKBE dataById2 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(dataById.KLIKBGJAFLB);
		if (dataById2 != null)
		{
			IIFOGNJODMD.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById2.HJANMMINPGN);
			FBJLEFJNJPB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			IJKNEPHEBOP.text = Singleton<DJPFBGFCPHG>.Instance.BOLADACCCPE(dataById.KLIKBGJAFLB);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIFOGNJODMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkillIcon");
		FBJLEFJNJPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameLv");
		IJKNEPHEBOP = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mUIRichText_Des");
	}

	public void MHEEICBDOEE()
	{
	}
}
