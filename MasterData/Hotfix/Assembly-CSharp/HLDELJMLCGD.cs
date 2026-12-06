using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HLDELJMLCGD
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text EGGFMCMCMOK;

	private Animator EOBHELMIIEL;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public void PKBKGFGNFBL(PLKECIHLBIN.BHAPJBELFAJ DMLAAAJAFLL)
	{
		EOBHELMIIEL.SetBool("Bool", DMLAAAJAFLL.AFGJDJJPBKG);
		DCLHIBHKHKB.gameObject.SetActive(value: true);
		GCLAMIDCKEG.sprite = DMLAAAJAFLL.GPCAEFFCAME;
		DCLHIBHKHKB.text = DMLAAAJAFLL.MOLMKCBPIAH;
		EGGFMCMCMOK.text = DMLAAAJAFLL.NGKDJOAJPGD;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	public HLDELJMLCGD(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
	}

	public void PNEEPLALPDA(bool MBDGOKCACLG)
	{
		EGGFMCMCMOK.color = (MBDGOKCACLG ? BJELBPNBMGF.JPDCCPKBBJJ("706f68") : PLKECIHLBIN.JEJBOFDJGAP);
	}
}
