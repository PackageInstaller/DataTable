using UnityEngine;
using XLua.LuaUiBind;

public class AKBNMNBOIOB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private TextImgColorList IGPKLAFHJFL;

	private TextImgColorList CCJNLHDHKMF;

	public void FHOHKHLGAMM(float KKLLNAOJDIL)
	{
		RectTransform obj = IIOABMACGMK as RectTransform;
		obj.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, KKLLNAOJDIL * 2f);
		obj.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, KKLLNAOJDIL * 2f);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IGPKLAFHJFL = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mConfig_RingColor1");
		CCJNLHDHKMF = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mConfig_RingColor2");
	}

	public void MHEEICBDOEE()
	{
	}

	public void CEIJEHKHIGG(int NDMNMGOMDAJ)
	{
		IGPKLAFHJFL.JPMGGLICMPB(NDMNMGOMDAJ);
		CCJNLHDHKMF.JPMGGLICMPB(NDMNMGOMDAJ);
	}

	public AKBNMNBOIOB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void IKFEKJOELCN(Vector3 OPADFCOKLIM)
	{
		(IIOABMACGMK as RectTransform).localPosition = OPADFCOKLIM;
	}
}
