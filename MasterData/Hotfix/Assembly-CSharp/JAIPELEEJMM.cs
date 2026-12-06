using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JAIPELEEJMM
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private RectTransform IJOMEACFEBG;

	public void MHEEICBDOEE()
	{
	}

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		JLANDIPLNBF.text = EFAOABPGIJN;
		IJOMEACFEBG.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		IJOMEACFEBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconWarn");
	}

	public JAIPELEEJMM(Transform NMMILDIJDLE, Transform LFKLGBPNKOF, Transform IIFNEBFEMAN = null)
	{
		if (null == IIFNEBFEMAN)
		{
			IIFNEBFEMAN = Object.Instantiate(LFKLGBPNKOF, NMMILDIJDLE, worldPositionStays: false);
		}
		CABFAEFNFJI(IIFNEBFEMAN);
	}
}
