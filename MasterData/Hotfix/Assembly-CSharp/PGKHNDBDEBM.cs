using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PGKHNDBDEBM
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text LJEBMNKIGFO;

	private RectTransform DLABECIBKKA;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public PGKHNDBDEBM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(GKEGLFLELBK DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null && DMLAAAJAFLL.AFFJPPPMDLD())
		{
			AGHHMENBCAK(IDJOLHPECMD: true);
			GCLAMIDCKEG.sprite = DMLAAAJAFLL.HAFOHHCEFDG();
			LJEBMNKIGFO.text = DMLAAAJAFLL.NHCKKABBGNA();
		}
		else
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LJEBMNKIGFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Value");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
	}

	public void MHEEICBDOEE()
	{
	}
}
