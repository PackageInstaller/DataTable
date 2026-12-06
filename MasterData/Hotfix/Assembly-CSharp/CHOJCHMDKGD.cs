using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CHOJCHMDKGD
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JNIFLDMOINM;

	private Animator OHIHCHDDOEO;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(KGMCKCGNLHH IFBLHGKEHJJ)
	{
		string text = ((IFBLHGKEHJJ.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.Completed) ? "(1/1)" : "(0/1)");
		OHIHCHDDOEO.SetBool("Finish", IFBLHGKEHJJ.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.Completed);
		JNIFLDMOINM.text = IFBLHGKEHJJ.CNLMPCFIHMD.JOGGGNAOGMD.EFBNCCHMFCE + text;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		OHIHCHDDOEO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyPartyTargetItem");
	}

	public void MHEEICBDOEE()
	{
	}

	public CHOJCHMDKGD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
