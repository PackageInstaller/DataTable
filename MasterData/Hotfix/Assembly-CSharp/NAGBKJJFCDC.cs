using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NAGBKJJFCDC
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private uint KOBFOEICCFN;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Text LNHCHHAPOEN;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, CIIGDPDNAJC DMLAAAJAFLL)
	{
		KOBFOEICCFN = DMLAAAJAFLL.BLBAOLKJKLI;
		LNHCHHAPOEN.text = (JFDBEBMJNEE + 1).ToString();
		DCLHIBHKHKB.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		KECMOMBLHJL.CJCFMJDCPML(KOBFOEICCFN);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		LNHCHHAPOEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Index");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public NAGBKJJFCDC(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = LFOBCGNGCPB;
	}
}
