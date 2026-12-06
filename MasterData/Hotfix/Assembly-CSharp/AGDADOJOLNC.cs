using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGDADOJOLNC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	public void PKBKGFGNFBL(string HNLPDJJAFHO)
	{
		BALPIFAECBK.text = HNLPDJJAFHO;
	}

	public AGDADOJOLNC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
