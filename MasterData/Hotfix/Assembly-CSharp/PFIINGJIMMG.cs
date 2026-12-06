using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PFIINGJIMMG
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Animator KNLOEPNJDIK;

	private RectTransform FCFKIEDLDIB;

	private RectTransform PMMCDBDMJBB;

	private RectTransform EKJDMGBMEOJ;

	public void PKBKGFGNFBL(uint CDONCPHKPCM, int CCFFEFJLDPB)
	{
		ALECGJNLLNK.text = CDONCPHKPCM.ToString();
		FCFKIEDLDIB.KJKHOEOBEPE(CCFFEFJLDPB >= 1);
		PMMCDBDMJBB.KJKHOEOBEPE(CCFFEFJLDPB >= 2);
		EKJDMGBMEOJ.KJKHOEOBEPE(CCFFEFJLDPB >= 3);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FCFKIEDLDIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOn1");
		PMMCDBDMJBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOn2");
		EKJDMGBMEOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOn3");
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public PFIINGJIMMG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	[CompilerGenerated]
	private void HIGKLGIBCAA(object BPHHALPPCME)
	{
		KNLOEPNJDIK.ResetTrigger("Win");
		KNLOEPNJDIK.SetTrigger("Win");
	}

	public void OIJCDCIHDFK(float LDFDKFBCNIF)
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LDFDKFBCNIF, (object BPHHALPPCME) =>
		{
			KNLOEPNJDIK.ResetTrigger("Win");
			KNLOEPNJDIK.SetTrigger("Win");
		});
	}
}
