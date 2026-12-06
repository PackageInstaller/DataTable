using System.Runtime.CompilerServices;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BDLGLNFJLKA
{
	private static readonly int DKLDMOIJKBG = Animator.StringToHash("Bool");

	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Image MICBFFLNJKN;

	private Text DCLHIBHKHKB;

	private UIRichText BENCIODCELI;

	private Animator IIELBLPBLKC;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public void PKBKGFGNFBL(CFEAMNMAPBE DMLAAAJAFLL, bool OMHPNNHIGOD = false)
	{
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(DMLAAAJAFLL.LOFOELMBDBM);
		BENCIODCELI.text = DMLAAAJAFLL.BFMLOLHOLPC.EFBNCCHMFCE;
		Color color = Color.white;
		if (ColorUtility.TryParseHtmlString(DMLAAAJAFLL.HDNAHBCMGOL ?? "", out var color2))
		{
			color = color2;
		}
		if (MICBFFLNJKN != null)
		{
			MICBFFLNJKN.color = color;
		}
		Sprite iFECOKPIPNB = MCMDOCNFDEG.FAAFPNFCDEJ(DMLAAAJAFLL.GOKLNBJEHHO);
		GCLAMIDCKEG.DMDCAAIMKDO(iFECOKPIPNB);
		if (IIELBLPBLKC != null)
		{
			IIELBLPBLKC.SetBool(DKLDMOIJKBG, OMHPNNHIGOD);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MICBFFLNJKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Circle");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Describe");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public BDLGLNFJLKA(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
	}
}
