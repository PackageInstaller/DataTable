using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HJJKAKELDDA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EHJJHDDOCPM;

	private Text BLEDHPAJHJE;

	private Image GCLAMIDCKEG;

	private RectTransform DLABECIBKKA;

	private RectTransform DPFPGPIKACP;

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public HJJKAKELDDA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		BLEDHPAJHJE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum_1");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		DPFPGPIKACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon_1");
	}
}
