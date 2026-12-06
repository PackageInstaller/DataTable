using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ECBNAMBPPCI
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image JMHEOGEBNHM;

	private Text ACHMCPDFFNM;

	private Image GBPKIOJKBPO;

	private RectTransform KJIAHCKCOFK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JMHEOGEBNHM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Mark");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		KJIAHCKCOFK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityTourMapMarkItem");
	}

	public void PKBKGFGNFBL(KOOGKOPADKA KGKDMPAAENL)
	{
		ACHMCPDFFNM.text = KGKDMPAAENL.LOFOELMBDBM.EFBNCCHMFCE;
		AMBOBCBHDLA dataById = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(KGKDMPAAENL.HFNENAHFCDM);
		if (dataById != null && !string.IsNullOrEmpty(dataById.LOBIOAGBILB))
		{
			JMHEOGEBNHM.sprite = APCFNMEIDEM.BLPBBEDOMAL(dataById.LOBIOAGBILB);
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
			IIOABMACGMK = null;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public ECBNAMBPPCI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
