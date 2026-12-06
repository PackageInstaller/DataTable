using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PFBGKDLIOAP
{
	[CompilerGenerated]
	private MEJBOALOEGE.LABIIINGPLD NPMJDGKAGAP__BackingField;

	private Action<PFBGKDLIOAP> PADCADOPGFD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform EAKMIDEBFMN;

	private Image IGDLLOEKMBM;

	private GFButton BHMBNPHKLKN;

	private RectTransform HDNOCBKKKCH;

	public MEJBOALOEGE.LABIIINGPLD GMFNPIHCELL
	{
		[CompilerGenerated]
		get
		{
			return NPMJDGKAGAP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NPMJDGKAGAP__BackingField = value;
		}
	}

	public void PKBKGFGNFBL(MEJBOALOEGE.LABIIINGPLD IKBMIBMHFGK, Action<PFBGKDLIOAP> DIFHMHJKJFN)
	{
		GMFNPIHCELL = IKBMIBMHFGK;
		PADCADOPGFD = DIFHMHJKJFN;
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (GMFNPIHCELL == MEJBOALOEGE.LABIIINGPLD.ChooseRoom)
		{
			IGDLLOEKMBM.sprite = APCFNMEIDEM.DJGMDMENJDO("Icon_Lobby_Tab_Room");
		}
		else if (GMFNPIHCELL == MEJBOALOEGE.LABIIINGPLD.ChangeCloth)
		{
			IGDLLOEKMBM.sprite = APCFNMEIDEM.DJGMDMENJDO("Icon_Lobby_Tab_Skin");
		}
		else if (GMFNPIHCELL == MEJBOALOEGE.LABIIINGPLD.VowDetail)
		{
			IGDLLOEKMBM.sprite = APCFNMEIDEM.DJGMDMENJDO("Icon_Lobby_Tab_Vow");
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
		IGDLLOEKMBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TypeIcon");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void GHFBIPNAGJM(bool NMBFAHLNFFF)
	{
		BHMBNPHKLKN.interactable = NMBFAHLNFFF;
	}

	private void CJCNLDHHCFA(GameObject PJIBLJBPEAO)
	{
		PADCADOPGFD?.Invoke(this);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public PFBGKDLIOAP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = CJCNLDHHCFA;
	}
}
