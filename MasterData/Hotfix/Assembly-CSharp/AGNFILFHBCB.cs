using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGNFILFHBCB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(string EFBNCCHMFCE)
	{
		DCLHIBHKHKB.text = EFBNCCHMFCE;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	public void MHEEICBDOEE()
	{
	}

	public AGNFILFHBCB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
