using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DIONJKEAOCC
{
	[CompilerGenerated]
	private uint BHJIBPEHDGA__BackingField;

	private Action<DIONJKEAOCC> BIFACKGDONA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private Image GCLAMIDCKEG;

	public uint IKKFIHEJIJM
	{
		[CompilerGenerated]
		get
		{
			return BHJIBPEHDGA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BHJIBPEHDGA__BackingField = value;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public DIONJKEAOCC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.ABKMCKCGHPF(LFOBCGNGCPB);
	}

	public void PKBKGFGNFBL(uint CNJDMMOKNDL, Action<DIONJKEAOCC> OBCBPFPFOEO)
	{
		IKKFIHEJIJM = CNJDMMOKNDL;
		GCLAMIDCKEG.NOKAKOLECDM(MCMDOCNFDEG.ABGJBFFJCKP(CNJDMMOKNDL));
		BIFACKGDONA = OBCBPFPFOEO;
		FFMKONOGMHJ.interactable = true;
	}

	public void MHEEICBDOEE()
	{
	}

	public void OnSelect(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	private void LFOBCGNGCPB()
	{
		BIFACKGDONA?.Invoke(this);
	}
}
