using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOFFHPCFAFJ
{
	private uint MEGOJFMLKLD;

	private AJOLHIHCOCD HLHDCCNCCPN;

	private Action<uint> INKNBPMIKOC;

	private bool DBCNMPPDMFD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private RectTransform NGAHDLCHJLE;

	private GFButton GAMOAANHCFP;

	private RectTransform HDNOCBKKKCH;

	private RectTransform JLGDKALFCCE;

	private void CBABPCPALPL()
	{
		NGAHDLCHJLE.KJKHOEOBEPE(!NKOJCKNBLHO());
		GAMOAANHCFP.enabled = true;
	}

	public BOFFHPCFAFJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(KeyValuePair<uint, AJOLHIHCOCD> JICLFOGCHPB)
	{
		MEGOJFMLKLD = JICLFOGCHPB.Key;
		HLHDCCNCCPN = JICLFOGCHPB.Value;
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(HLHDCCNCCPN.JKBFIAPPDKF.FONDJIHJDND);
		CBABPCPALPL();
		EBGNGFKELHD();
	}

	public void FMLOJIJGJJI()
	{
		CBABPCPALPL();
		EBGNGFKELHD();
	}

	public void MHEEICBDOEE()
	{
		if (!IIOABMACGMK.EJPJFEAICKE())
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void CNGBBOMHMPJ(Action<uint> BMFCNNGCNIO)
	{
		INKNBPMIKOC = BMFCNNGCNIO;
		GAMOAANHCFP.onClick.AddListener(() =>
		{
			DBCNMPPDMFD = HLHDCCNCCPN.FCCMPKJFACA();
			if (HLHDCCNCCPN.EMAFBBDHPEB())
			{
				HLHDCCNCCPN.NNECMCBLDMM();
			}
			INKNBPMIKOC(MEGOJFMLKLD);
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		GAMOAANHCFP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Tab");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		JLGDKALFCCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Check");
	}

	public void LIFGEAPPCNK(bool NMBFAHLNFFF)
	{
		GAMOAANHCFP.interactable = NMBFAHLNFFF;
	}

	private bool GLHINFOEGLM()
	{
		return HLHDCCNCCPN.ANCLLGMIGPE;
	}

	private bool NKOJCKNBLHO()
	{
		return HLHDCCNCCPN.FNLGCMJABCJ;
	}

	[CompilerGenerated]
	private void GIMGLBKFDLJ()
	{
		DBCNMPPDMFD = HLHDCCNCCPN.FCCMPKJFACA();
		if (HLHDCCNCCPN.EMAFBBDHPEB())
		{
			HLHDCCNCCPN.NNECMCBLDMM();
		}
		INKNBPMIKOC(MEGOJFMLKLD);
	}

	private void EBGNGFKELHD()
	{
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (HLHDCCNCCPN.EMAFBBDHPEB())
		{
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (DBCNMPPDMFD)
		{
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}
}
