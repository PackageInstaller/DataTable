using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HEGCPBKNPCI
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform MFENMLENFKG;

	private RectTransform OEIMENCLGDJ;

	private Text ALECGJNLLNK;

	public void PKBKGFGNFBL(uint INBEPFFJIJG)
	{
		ALECGJNLLNK.text = INBEPFFJIJG.ToString();
		MFENMLENFKG.gameObject.SetActive(INBEPFFJIJG < 5);
		OEIMENCLGDJ.gameObject.SetActive(INBEPFFJIJG >= 5);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint FPCNONMLGJO, bool HCAFKKFCNJE)
	{
		ALECGJNLLNK.text = FPCNONMLGJO.ToString();
		MFENMLENFKG.gameObject.SetActive(!HCAFKKFCNJE);
		OEIMENCLGDJ.gameObject.SetActive(HCAFKKFCNJE);
	}

	public void OLECPOBNFCK(string EFAOABPGIJN, bool EGJPHEAGIKG, bool LOLCNIHLJNJ)
	{
		ALECGJNLLNK.text = EFAOABPGIJN;
		MFENMLENFKG.gameObject.SetActive(EGJPHEAGIKG);
		OEIMENCLGDJ.gameObject.SetActive(LOLCNIHLJNJ);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public HEGCPBKNPCI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MFENMLENFKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLove");
		OEIMENCLGDJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgVow");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void PKBKGFGNFBL(EOICOPLMKAL HFFBNOLPGEK)
	{
		if (HFFBNOLPGEK.GNJKHHNHNDO != null)
		{
			ALECGJNLLNK.text = HFFBNOLPGEK.GNJKHHNHNDO.IKFEJIEOGIP.ToString();
			MFENMLENFKG.gameObject.SetActive(!HFFBNOLPGEK.GNJKHHNHNDO.HJHIMCMNHJD);
			OEIMENCLGDJ.gameObject.SetActive(HFFBNOLPGEK.GNJKHHNHNDO.HJHIMCMNHJD);
		}
		else
		{
			ALECGJNLLNK.text = "";
			MFENMLENFKG.gameObject.SetActive(value: false);
			OEIMENCLGDJ.gameObject.SetActive(value: false);
		}
	}
}
