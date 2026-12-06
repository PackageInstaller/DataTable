using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BCDOOEAKDIJ
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Image DMNCJAGECHH;

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DMNCJAGECHH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Type");
	}

	public BCDOOEAKDIJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(KeyValuePair<IOFINNGBLAP, int> IIBIDKOAHPA)
	{
		ALECGJNLLNK.text = $"{IIBIDKOAHPA.Value}";
		DMNCJAGECHH.sprite = APCFNMEIDEM.HGJMPLEJCPI(IIBIDKOAHPA.Key.DLCFPCGIAJA);
	}
}
