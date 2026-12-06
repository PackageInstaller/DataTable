using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PPPHLKHIFGG
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	public PPPHLKHIFGG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void CDGBJPIFIIN(Transform NMMILDIJDLE)
	{
		IIOABMACGMK.SetParent(NMMILDIJDLE);
	}

	public void PKBKGFGNFBL(int ECBCNGFNLMP, string LOFOELMBDBM)
	{
		ALECGJNLLNK.text = $"{ECBCNGFNLMP}.";
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}
}
