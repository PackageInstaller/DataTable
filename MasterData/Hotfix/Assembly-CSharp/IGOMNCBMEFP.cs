using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IGOMNCBMEFP
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JNIFLDMOINM;

	public void OGGCIBGBFGL(string ILNNHDBMNMF)
	{
		JNIFLDMOINM.text = ILNNHDBMNMF;
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
	}

	public IGOMNCBMEFP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
