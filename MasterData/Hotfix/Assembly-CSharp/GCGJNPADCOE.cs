using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCGJNPADCOE
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	public GCGJNPADCOE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint DHIALHLNLFH, uint GFBACICECDP, GFPGADKMNJM DMLAAAJAFLL)
	{
		uint num = Singleton<MHJIIPMGNOD>.Instance.GDHBEAKCFOL(DHIALHLNLFH, DMLAAAJAFLL.IHCHOJFOAAJ);
		uint num2 = Singleton<MHJIIPMGNOD>.Instance.KFAHNIHDHOB(DHIALHLNLFH, DMLAAAJAFLL.IHCHOJFOAAJ, GFBACICECDP);
		string arg = ((num < num2) ? "<color=#EFEFEF>" : "<color=#FF5E41>");
		DCLHIBHKHKB.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
		ALECGJNLLNK.text = string.Format("{2}{0}</color><color=#B2B2B2>/{1}</color>", num, num2, arg);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.CJNGONEAOEM("Handbook", DMLAAAJAFLL.HJANMMINPGN);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}
}
