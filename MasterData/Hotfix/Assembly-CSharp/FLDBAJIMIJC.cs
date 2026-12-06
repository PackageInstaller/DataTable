using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FLDBAJIMIJC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCMBJCNLOPN;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint MCIINMAPGGK)
	{
		MMHMPMJMHHN dataById = LKPKEOCIFAI.PBKIOJKNIAI.GetDataById(MCIINMAPGGK);
		if (dataById != null)
		{
			DCMBJCNLOPN.text = DLPLGNHPJKE.EPDFFHFCNMB(dataById.CKDEHPPKOEB.EFBNCCHMFCE);
		}
	}

	public FLDBAJIMIJC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
	}
}
