using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LKOEHDFECID
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	public void MHEEICBDOEE()
	{
	}

	public LKOEHDFECID(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(string JNKJGPLPKNN)
	{
		BALPIFAECBK.text = JNKJGPLPKNN ?? string.Empty;
	}
}
