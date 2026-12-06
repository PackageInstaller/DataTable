using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FEOJKHANBDB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text JNIFLDMOINM;

	public void PKBKGFGNFBL(uint CMIJCFHPPEM)
	{
		AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(CMIJCFHPPEM);
		if (dataById != null)
		{
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			JNIFLDMOINM.text = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
		}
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
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
	}

	public FEOJKHANBDB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
