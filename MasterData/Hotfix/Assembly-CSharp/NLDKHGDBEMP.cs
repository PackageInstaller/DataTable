using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NLDKHGDBEMP
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public NLDKHGDBEMP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint JJDBINEHHEK, string EFAOABPGIJN, string INBEPFFJIJG, bool ENJDBDCCOEE)
	{
		GAPBBEOBNKF.text = JJDBINEHHEK.ToString();
		DCLHIBHKHKB.text = EFAOABPGIJN;
		ALECGJNLLNK.text = INBEPFFJIJG;
		if (ENJDBDCCOEE && ColorUtility.TryParseHtmlString("#ff6637", out var color))
		{
			GAPBBEOBNKF.color = color;
			DCLHIBHKHKB.color = color;
			ALECGJNLLNK.color = color;
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
