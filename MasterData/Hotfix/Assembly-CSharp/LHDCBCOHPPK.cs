using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHDCBCOHPPK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EFOJHGKKOLG;

	private Image PMEOOJGIODJ;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EFOJHGKKOLG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Element");
		PMEOOJGIODJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Element");
	}

	public LHDCBCOHPPK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKHOAFBMKJM(int DLLNHEHNJLO)
	{
		MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(DLLNHEHNJLO);
		if (dataById != null)
		{
			PMEOOJGIODJ.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN + "_Weakpoint");
		}
	}

	public void IDLODPLOEAO(int DLLNHEHNJLO)
	{
		OGPIJOIFLLB dataById = LKPKEOCIFAI.ILJEABDGMKE.GetDataById(DLLNHEHNJLO);
		if (dataById != null)
		{
			PMEOOJGIODJ.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN + "_Weakpoint");
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
