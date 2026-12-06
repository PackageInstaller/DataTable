using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CJPELGBIMCO
{
	private Transform OCPFDHMPKOJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image FJMABGKAJHO;

	private GFButton BHMBNPHKLKN;

	public void CEHEPLHFIKF(bool LHAKAMMMCHM)
	{
		BHMBNPHKLKN.interactable = LHAKAMMMCHM;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FJMABGKAJHO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Acatar");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
	}

	public void LODAOBODAPG(bool BFNKJIIEFOO)
	{
		if (OCPFDHMPKOJ == null)
		{
			OCPFDHMPKOJ = IIOABMACGMK.Find("Cast");
		}
		OCPFDHMPKOJ.gameObject.JMHGAPHAOEO(BFNKJIIEFOO);
	}

	public CJPELGBIMCO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		FJMABGKAJHO.sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.CLPIBAHMDDP);
	}
}
