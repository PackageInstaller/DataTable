using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LIJLMHOGFHM
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EPCMBLPKIEN;

	private Text ALECGJNLLNK;

	private RectTransform DLABECIBKKA;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
	}

	public void PKBKGFGNFBL(DevelopProperty OEEGMJILDCB, int HEHLEIJBOGO)
	{
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		EPCMBLPKIEN.text = HOMJKCMHFCE.JPIJOIMLAHE(OEEGMJILDCB.OCIGKCMKFJN()).JCKKEMPFJOB.EFBNCCHMFCE;
		if (HOMJKCMHFCE.FFGJHANDLLH(OEEGMJILDCB))
		{
			ALECGJNLLNK.text = (float)HEHLEIJBOGO / 10f + "%";
		}
		else
		{
			ALECGJNLLNK.text = HEHLEIJBOGO.ToString();
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public LIJLMHOGFHM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
