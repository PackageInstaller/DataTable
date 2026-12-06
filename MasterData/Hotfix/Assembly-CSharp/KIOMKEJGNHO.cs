using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KIOMKEJGNHO
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text LJEBMNKIGFO;

	public void EHHDIGMOFAA(Sprite HJANMMINPGN, string FGEANDDHBBM, string IMBDBDFDNLH)
	{
		GCLAMIDCKEG.sprite = HJANMMINPGN;
		DCLHIBHKHKB.text = FGEANDDHBBM;
		LJEBMNKIGFO.text = IMBDBDFDNLH;
	}

	public KIOMKEJGNHO(Transform IIHMKDNGOAA)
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
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LJEBMNKIGFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Value");
	}
}
