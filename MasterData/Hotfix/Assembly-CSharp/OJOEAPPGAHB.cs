using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJOEAPPGAHB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EPCMBLPKIEN;

	private Image GCLAMIDCKEG;

	public OJOEAPPGAHB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(string EFAOABPGIJN, float IMBDBDFDNLH, string HJANMMINPGN)
	{
		EPCMBLPKIEN.text = HOMJKCMHFCE.OEFJKLGKDEC(310057, EFAOABPGIJN, Mathf.FloorToInt(IMBDBDFDNLH) + "%");
		GCLAMIDCKEG.sprite = APCFNMEIDEM.LJKFCBPIPDA(HJANMMINPGN);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}
}
