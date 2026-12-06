using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FOMFJNNILAB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image FOBCCEGPHCE;

	private Image GOOPBGDABOI;

	public void PKBKGFGNFBL(uint JACONMNICNN)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN);
		GOOPBGDABOI.sprite = APCFNMEIDEM.MGGJNHNKJGO(dataById.AHIMLLJCLLP, "Img_LobbySkinWeddingDress_Name");
		FOBCCEGPHCE.sprite = APCFNMEIDEM.MGGJNHNKJGO(dataById.AHIMLLJCLLP, "Img_LobbySkinWeddingDress_Head");
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		GOOPBGDABOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Name");
	}

	public FOMFJNNILAB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
