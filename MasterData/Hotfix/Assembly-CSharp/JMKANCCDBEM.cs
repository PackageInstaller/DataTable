using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JMKANCCDBEM
{
	private Animator PGNPNGPIKJE;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GBPKIOJKBPO;

	private Image JLAOPHIJGLJ;

	public void CFJNNDFGHFF(string DGGECCHKDCF)
	{
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
	}

	public JMKANCCDBEM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PGNPNGPIKJE = IIOABMACGMK.GetComponent<Animator>();
	}

	public void KPGDDECJGOJ(string AFMGAJCPLGL)
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GEOMLFGOEAD()
	{
		if (PGNPNGPIKJE != null)
		{
			PGNPNGPIKJE.SetBool("FadeOut", value: true);
		}
	}
}
