using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPKLGHNBMLB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text PNDCIAEAIHM;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void BAMJJLDLPAA(Sprite HJANMMINPGN, string EFAOABPGIJN)
	{
		GCLAMIDCKEG.sprite = HJANMMINPGN;
		PNDCIAEAIHM.text = EFAOABPGIJN;
	}

	public MPKLGHNBMLB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
	}

	public void MHEEICBDOEE()
	{
	}
}
