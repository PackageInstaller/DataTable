using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DHIKGMEDAIK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text BENCIODCELI;

	public DHIKGMEDAIK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM, string CKDEHPPKOEB)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		BENCIODCELI.text = CKDEHPPKOEB;
	}
}
