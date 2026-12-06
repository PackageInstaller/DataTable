using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KEHPNOAAHGK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text BALPIFAECBK;

	private Image HMGGJBCAENA;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(string CKDEHPPKOEB, bool LJFHNGCDIMH)
	{
		BALPIFAECBK.text = CKDEHPPKOEB;
		KNLOEPNJDIK.SetBool("Bool", LJFHNGCDIMH);
		KNLOEPNJDIK.SetBool("Lock", !LJFHNGCDIMH);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		HMGGJBCAENA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Check");
	}

	public KEHPNOAAHGK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
