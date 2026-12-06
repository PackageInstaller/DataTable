using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOJDEBPEJAG : EABDLONHKMB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CPKPIBFMIGO;

	private Animator GCBLHHKNEFA;

	public BOJDEBPEJAG(Transform IIHMKDNGOAA, bool ECPOKAPOICN)
		: base(ECPOKAPOICN)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GENIPNPOEML();
		ENJCKPGOGKH();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CPKPIBFMIGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GuildWarChapterChronicleItemS");
		GCBLHHKNEFA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GuildWarChapterChronicleItemS");
	}

	public override RectTransform IGPGPFPFPKL()
	{
		return IIOABMACGMK as RectTransform;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
