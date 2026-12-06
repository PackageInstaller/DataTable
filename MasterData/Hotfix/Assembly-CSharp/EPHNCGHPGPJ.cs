using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EPHNCGHPGPJ
{
	private static readonly int BIONGIJNAEA = Animator.StringToHash("Ani_ESMainQuestFailItem_FadeIn");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text BALPIFAECBK;

	private Animator KNLOEPNJDIK;

	public void PKBKGFGNFBL(string FGEANDDHBBM, string JNKJGPLPKNN)
	{
		MDPHBEDHNFI.IADCEMBKBHK(FGEANDDHBBM ?? string.Empty);
		BALPIFAECBK.IADCEMBKBHK(JNKJGPLPKNN ?? string.Empty);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public EPHNCGHPGPJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PADJHECFOCO()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.enabled = true;
			KNLOEPNJDIK.Play(BIONGIJNAEA, 0, 0f);
			KNLOEPNJDIK.Update(0f);
		}
	}

	public void MHEEICBDOEE()
	{
		IIOABMACGMK = null;
		EBPOFLJGDIC = null;
		MDPHBEDHNFI = null;
		BALPIFAECBK = null;
		KNLOEPNJDIK = null;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
