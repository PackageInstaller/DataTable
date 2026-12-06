using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NLNMEPMDFGH
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image POCPEMLBGHD;

	public NLNMEPMDFGH(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIOABMACGMK.GetComponent<LuaBindingNew>();
		POCPEMLBGHD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Avatar");
	}

	public void PKBKGFGNFBL(MBMALCLKELO GKEOFBODKEA)
	{
		if (GKEOFBODKEA == null)
		{
			POCPEMLBGHD.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", "Avatar_Head_Unknown");
		}
		else
		{
			POCPEMLBGHD.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", GKEOFBODKEA.AFMGAJCPLGL);
		}
	}
}
