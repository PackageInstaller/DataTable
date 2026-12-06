using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BIPIPNPHLFB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text EGGFMCMCMOK;

	public BIPIPNPHLFB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(int KJIHJJBIAOP, int IMBDBDFDNLH)
	{
		EGGFMCMCMOK.text = IMBDBDFDNLH.ToString();
		GCLAMIDCKEG.sprite = APCFNMEIDEM.OPEIOOGNNDD((uint)KJIHJJBIAOP);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
