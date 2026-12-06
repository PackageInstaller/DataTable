using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JLAOALIBKFD
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton ALHOMFMCECP;

	private Text NLIDLIMMBCM;

	public GFButton NJLJPBDMGMN => ALHOMFMCECP;

	public void MHEEICBDOEE()
	{
	}

	public void MHCBHMHCEJC(string EFBNCCHMFCE)
	{
		if (NLIDLIMMBCM != null)
		{
			NLIDLIMMBCM.text = EFBNCCHMFCE;
		}
	}

	public JLAOALIBKFD(Transform IIHMKDNGOAA)
	{
		if (!(IIHMKDNGOAA == null))
		{
			CABFAEFNFJI(IIHMKDNGOAA);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALHOMFMCECP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_KeyPC");
		NLIDLIMMBCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InputKey");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (IIOABMACGMK != null)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		}
	}
}
