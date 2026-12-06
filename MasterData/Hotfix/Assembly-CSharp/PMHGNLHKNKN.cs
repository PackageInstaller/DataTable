using System;
using System.Runtime.CompilerServices;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMHGNLHKNKN
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private uint FFEKBIMOLKK;

	private Action<uint> LCFOKDFLPPJ;

	private bool OENMEFDNMHI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UIRichText BALPIFAECBK;

	private Animator EOBHELMIIEL;

	private GFButton FFMKONOGMHJ;

	private Image GBPKIOJKBPO;

	private Text ALECGJNLLNK;

	private RectTransform ABDALNLHEPI;

	private RectTransform HDNOCBKKKCH;

	private RectTransform MBMCIEDOFJP;

	private Image GEJDEBKKECA;

	private RectTransform OFJAIGBENBE;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public PMHGNLHKNKN(Transform IIHMKDNGOAA, Action<uint> CFDNLPJPICF)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		LCFOKDFLPPJ = CFDNLPJPICF;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = LFOBCGNGCPB;
	}

	public void FEFCMDCNIAL(int JFDBEBMJNEE, uint IHCHOJFOAAJ, string LOFOELMBDBM, string BFMLOLHOLPC, string OFCGONAHHGK, string MGGJLFCKDJH)
	{
		MBMCIEDOFJP.gameObject.SetActive(value: true);
		ABDALNLHEPI.gameObject.SetActive(value: false);
		ALECGJNLLNK.text = (JFDBEBMJNEE + 1).ToString("D2");
		FFEKBIMOLKK = IHCHOJFOAAJ;
		DCLHIBHKHKB.text = LOFOELMBDBM;
		BALPIFAECBK.text = BFMLOLHOLPC;
		if (!string.IsNullOrEmpty(OFCGONAHHGK))
		{
			GBPKIOJKBPO.sprite = APCFNMEIDEM.DJPIJMGCPPB(OFCGONAHHGK);
		}
		if (!string.IsNullOrEmpty(MGGJLFCKDJH))
		{
			if (!MGGJLFCKDJH.StartsWith("#"))
			{
				MGGJLFCKDJH = "#" + MGGJLFCKDJH;
			}
			if (ColorUtility.TryParseHtmlString(MGGJLFCKDJH, out var color))
			{
				GEJDEBKKECA.color = color;
			}
		}
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		LCFOKDFLPPJ?.Invoke(FFEKBIMOLKK);
	}

	public void OOBMAFNFHCM()
	{
		if (FFEKBIMOLKK == 0)
		{
			HDNOCBKKKCH.gameObject.SetActive(value: false);
			return;
		}
		JILGJAOINLB jILGJAOINLB = IHNMOEOLPGL.NBALAEIFIEO(FFEKBIMOLKK);
		bool active = jILGJAOINLB.HIIEBPJCGFN();
		HDNOCBKKKCH.gameObject.SetActive(active);
		OFJAIGBENBE.gameObject.SetActive(!jILGJAOINLB.CHBHOPHEGHL());
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Des");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		OFJAIGBENBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Running");
	}

	public void NBOILJEKBNC()
	{
		MBMCIEDOFJP.gameObject.SetActive(value: false);
		ABDALNLHEPI.gameObject.SetActive(value: true);
		FFEKBIMOLKK = 0u;
		DCLHIBHKHKB.text = "";
		BALPIFAECBK.text = "";
	}
}
