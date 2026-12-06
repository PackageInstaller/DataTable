using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OGICEGNKIIO
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text LJEBMNKIGFO;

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
		LJEBMNKIGFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Value");
	}

	public void PKBKGFGNFBL(Sprite HJANMMINPGN, string LOFOELMBDBM, string IMBDBDFDNLH)
	{
		GCLAMIDCKEG.sprite = HJANMMINPGN;
		DCLHIBHKHKB.text = LOFOELMBDBM;
		LJEBMNKIGFO.text = IMBDBDFDNLH;
	}

	public OGICEGNKIIO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
