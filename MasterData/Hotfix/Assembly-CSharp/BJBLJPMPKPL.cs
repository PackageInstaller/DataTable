using UnityEngine;
using XLua.LuaUiBind;

public class BJBLJPMPKPL
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform MHNJAKMHHGE;

	public void MHEEICBDOEE()
	{
	}

	public void NNJFGDCJCGC(bool FMDHHEJLPML)
	{
		MHNJAKMHHGE.KJKHOEOBEPE(FMDHHEJLPML);
	}

	public BJBLJPMPKPL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MHNJAKMHHGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFinish");
	}
}
