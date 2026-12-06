using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMOLKAOHHAF
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DDKJEHBNIIB;

	private Animator KNLOEPNJDIK;

	private CanvasGroup PAFEGIPLCBN;

	private GFButton GAMOAANHCFP;

	private Image JLAOPHIJGLJ;

	private Text DCLHIBHKHKB;

	private RectTransform OEJJFBBMOGN;

	private RectTransform NIJKCOOEHPG;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		GAMOAANHCFP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Tab");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		OEJJFBBMOGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSel");
		NIJKCOOEHPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equiped");
	}

	public void KPGDDECJGOJ(string BFBADFOJAOI)
	{
		if (JLAOPHIJGLJ != null)
		{
			AGAKLCLLJEN.JCDBOJLIDBB(JLAOPHIJGLJ, APCFNMEIDEM.ICELCMNAENC(BFBADFOJAOI));
		}
	}

	public PMOLKAOHHAF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void JMBIMIDECAE(UnityAction JJKNCOLEFOO)
	{
		GAMOAANHCFP?.ABKMCKCGHPF(JJKNCOLEFOO);
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = LOFOELMBDBM;
		}
	}

	public void GODIHICHAIF(bool MNMKMBNPPPM)
	{
		if (NIJKCOOEHPG != null)
		{
			NIJKCOOEHPG.KJKHOEOBEPE(MNMKMBNPPPM);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		if (OEJJFBBMOGN != null)
		{
			OEJJFBBMOGN.KJKHOEOBEPE(AEGBDPPNNHC);
		}
		GAMOAANHCFP.interactable = !AEGBDPPNNHC;
	}
}
