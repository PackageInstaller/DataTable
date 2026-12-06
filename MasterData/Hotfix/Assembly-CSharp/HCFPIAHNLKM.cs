using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using XLua.LuaUiBind;

public class HCFPIAHNLKM
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator BDOHHLOOFPP;

	private UIRichText IJKNEPHEBOP;

	public HCFPIAHNLKM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		IJKNEPHEBOP = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mUIRichText_Des");
	}

	public void PKBKGFGNFBL(string FCMKJABEDAA, bool MLAEJJNBIAI)
	{
		IJKNEPHEBOP.text = FCMKJABEDAA;
		BDOHHLOOFPP.SetBool("Bool", MLAEJJNBIAI);
	}
}
