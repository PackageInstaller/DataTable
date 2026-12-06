using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AHAGHBAGOMJ
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text LJEBMNKIGFO;

	public void MHEEICBDOEE()
	{
	}

	public AHAGHBAGOMJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LJEBMNKIGFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Value");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void NLIODEOLIOF(Sprite HJANMMINPGN, string IMBDBDFDNLH)
	{
		GCLAMIDCKEG.sprite = HJANMMINPGN;
		LJEBMNKIGFO.text = IMBDBDFDNLH;
	}
}
