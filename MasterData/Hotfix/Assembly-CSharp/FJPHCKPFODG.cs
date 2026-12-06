using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FJPHCKPFODG
{
	private Animator IOLNINABNNA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private RectTransform GNFPHGLEBND;

	private RectTransform CAFNCFCJCMD;

	private UIRichText PHMPDDICOML;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint CMIJCFHPPEM, PJAGBMJKEME OAFCNJEKLJM)
	{
		BGEEAGJOFJG dataById = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(CMIJCFHPPEM);
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), dataById.GMKDHNNCNDB);
		PHMPDDICOML.text = Singleton<DJPFBGFCPHG>.Instance.BOLADACCCPE(dataById.KLIKBGJAFLB);
		IOLNINABNNA.SetBool("Switch", dataById.GMKDHNNCNDB <= OAFCNJEKLJM.GONIKGJDNIG);
	}

	public FJPHCKPFODG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IOLNINABNNA = IIOABMACGMK.GetComponent<Animator>();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		GNFPHGLEBND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgUncomplete");
		CAFNCFCJCMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgComplete");
		PHMPDDICOML = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mUIRichText_Desc");
	}
}
