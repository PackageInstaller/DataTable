using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKNFNEGFDEI
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text DCLHIBHKHKB;

	public IKNFNEGFDEI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM, string DEFOAMHMDLH)
	{
		LDIMAGLOLCN.text = LOFOELMBDBM;
		DCLHIBHKHKB.text = DEFOAMHMDLH;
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
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}
}
