using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FEFJOPIKPGP
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private uint KOBFOEICCFN;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FNJBMDHHBJE;

	private Text MDPHBEDHNFI;

	private Text ECJMJJDKMEG;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2HandbookEndingRecordDialog, KOBFOEICCFN);
	}

	public FEFJOPIKPGP(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(FNJBMDHHBJE).onClick = LFOBCGNGCPB;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FNJBMDHHBJE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rogue2EndReviewlRecordItem");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ECJMJJDKMEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StoryDesc");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, CIIGDPDNAJC DMLAAAJAFLL)
	{
		KOBFOEICCFN = DMLAAAJAFLL.IHCHOJFOAAJ;
		MDPHBEDHNFI.text = (JFDBEBMJNEE + 1).ToString();
		ECJMJJDKMEG.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
	}
}
