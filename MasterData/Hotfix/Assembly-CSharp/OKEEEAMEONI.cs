using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OKEEEAMEONI
{
	[CompilerGenerated]
	private MNJHDLMFJFF ONEAFKNBAMD__BackingField;

	private Action<OKEEEAMEONI> BIFACKGDONA;

	private string HKMNDNMMHND = "Assets/_UI/UIRes/Atlas/Rogue2/Icon_Rogue2Buff_Effect.png";

	private string MPIJDKBIEEH = "Assets/_UI/UIRes/Atlas/Rogue2/Icon_Rogue2Buff_Plugin.png";

	private string OPFLGMFJOEG = "Assets/_UI/UIRes/Atlas/Rogue2/Icon_Rogue2Buff_StrangeThing.png";

	private string BDPOHOCNEBH = "Assets/_UI/UIRes/Atlas/Rogue2/Icon_Rogue2Buff_Genre.png";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild NFOGLFEOGKJ;

	private Image CKGMOEGALKN;

	public MNJHDLMFJFF MNJHDLMFJFF
	{
		[CompilerGenerated]
		get
		{
			return ONEAFKNBAMD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ONEAFKNBAMD__BackingField = value;
		}
	}

	public OKEEEAMEONI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.ABKMCKCGHPF(LFOBCGNGCPB);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		NFOGLFEOGKJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_RedPoint");
		CKGMOEGALKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Icon");
	}

	public void OnSelect(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void LFOBCGNGCPB()
	{
		BIFACKGDONA?.Invoke(this);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(MNJHDLMFJFF JPPIKLLMLJP, Action<OKEEEAMEONI> OBCBPFPFOEO)
	{
		MNJHDLMFJFF = JPPIKLLMLJP;
		switch (JPPIKLLMLJP)
		{
		case MNJHDLMFJFF.Chip:
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(382088);
			CKGMOEGALKN.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(MPIJDKBIEEH));
			break;
		case MNJHDLMFJFF.Precious:
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(382089);
			CKGMOEGALKN.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(OPFLGMFJOEG));
			break;
		case MNJHDLMFJFF.BuildInfo:
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(382090);
			CKGMOEGALKN.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(BDPOHOCNEBH));
			break;
		case MNJHDLMFJFF.RoadEffect:
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(382091);
			CKGMOEGALKN.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(HKMNDNMMHND));
			break;
		}
		BIFACKGDONA = OBCBPFPFOEO;
		HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: false);
	}
}
