using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNNKOKPPBLC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image IFJAPIDJFEP;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	public void CBHNBBGNINH(uint INBEPFFJIJG)
	{
		ALECGJNLLNK.text = INBEPFFJIJG.ToString();
	}

	public void HACMGHNIMIE(Sprite IFECOKPIPNB)
	{
		IFJAPIDJFEP.sprite = IFECOKPIPNB;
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
		IFJAPIDJFEP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Buff");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public FNNKOKPPBLC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
