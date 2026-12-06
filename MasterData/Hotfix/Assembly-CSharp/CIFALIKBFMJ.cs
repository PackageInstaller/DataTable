using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CIFALIKBFMJ
{
	private static readonly int HJHNNCMCBGH = Animator.StringToHash("Finish");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform NMGDDJFMJJL;

	private RectTransform CDCHLLMNFCA;

	private Text JNIFLDMOINM;

	private Animator NKCCKGJBAFO;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NMGDDJFMJJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOff");
		CDCHLLMNFCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOn");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		NKCCKGJBAFO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChrChallengeTargetListItem");
	}

	public void PKBKGFGNFBL(string CKDEHPPKOEB, bool MKHDLMMIPJG)
	{
		JNIFLDMOINM.text = CKDEHPPKOEB;
		NKCCKGJBAFO.SetBool(HJHNNCMCBGH, MKHDLMMIPJG);
	}

	public CIFALIKBFMJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
