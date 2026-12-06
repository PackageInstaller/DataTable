using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CMNHMNIDFIB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GAMOAANHCFP;

	private Text DCLHIBHKHKB;

	private RectTransform KCLJHJBGHGG;

	private RectTransform LBJAMBJGDIO;

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		KCLJHJBGHGG.KJKHOEOBEPE(AEGBDPPNNHC);
		if (GAMOAANHCFP != null)
		{
			GAMOAANHCFP.interactable = !AEGBDPPNNHC;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public CMNHMNIDFIB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAMOAANHCFP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Tab");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KCLJHJBGHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSel");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
	}

	internal void PKBKGFGNFBL(string LOFOELMBDBM, bool AEGBDPPNNHC, UnityAction JJKNCOLEFOO)
	{
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = LOFOELMBDBM ?? string.Empty;
		}
		OCJHPGDFPFE(AEGBDPPNNHC);
		JMBIMIDECAE(JJKNCOLEFOO);
	}

	public void JMBIMIDECAE(UnityAction JJKNCOLEFOO)
	{
		GAMOAANHCFP?.ABKMCKCGHPF(JJKNCOLEFOO);
	}

	public void KCKMOHCANIL(bool IDJOLHPECMD)
	{
		if (LBJAMBJGDIO != null)
		{
			LBJAMBJGDIO.KJKHOEOBEPE(IDJOLHPECMD);
		}
	}
}
