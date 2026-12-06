using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PIIEKBFAJFM
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image ADBOMJCLOKH;

	public PIIEKBFAJFM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint NAMCNIHPEPF)
	{
		ADBOMJCLOKH.sprite = APCFNMEIDEM.FAOMBHHIHNA(NAMCNIHPEPF);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ADBOMJCLOKH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Element");
	}

	public void PKBKGFGNFBL(MDMJDHJHNHF EDNMHAIGNOK)
	{
		ADBOMJCLOKH.sprite = APCFNMEIDEM.NBGFBKGKBJN(EDNMHAIGNOK.HJANMMINPGN);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
