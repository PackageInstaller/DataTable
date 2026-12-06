using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GGHDDLCNPGC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM, string NCHIFIMIACG)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = LOFOELMBDBM ?? string.Empty;
		}
		if (GAPBBEOBNKF != null)
		{
			GAPBBEOBNKF.text = NCHIFIMIACG ?? string.Empty;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
	}

	public GGHDDLCNPGC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
