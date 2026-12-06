using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OAMMEFDJPHD
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private Action<int> JKEHPFJFLLO;

	private int GBFDGLCHEBG;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton LGIJLGKEHGO;

	private Image GCLAMIDCKEG;

	private Image AGOKBDPADPF;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private RectTransform COBAOIFCMJE;

	private RectTransform HDNOCBKKKCH;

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
		JKEHPFJFLLO?.Invoke(GBFDGLCHEBG);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, string LOFOELMBDBM, string HJANMMINPGN)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
	}

	public OAMMEFDJPHD(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = LFOBCGNGCPB;
	}

	public void EFNODPDPDBH(int INBEPFFJIJG, int HIDMHKCBMGC)
	{
		string format = "{0}/{1}";
		ALECGJNLLNK.text = string.Format(format, INBEPFFJIJG, HIDMHKCBMGC);
		COBAOIFCMJE.gameObject.SetActive(INBEPFFJIJG == HIDMHKCBMGC);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		COBAOIFCMJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Completed");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void EFNODPDPDBH((int, int) DMLAAAJAFLL)
	{
		EFNODPDPDBH(DMLAAAJAFLL.Item1, DMLAAAJAFLL.Item2);
	}

	public void MPJLIKCKPBC(Action<int> CFDNLPJPICF)
	{
		JKEHPFJFLLO = CFDNLPJPICF;
	}

	public void LIECKMJFODD(bool IDJOLHPECMD)
	{
		HDNOCBKKKCH.gameObject.SetActive(IDJOLHPECMD);
	}
}
