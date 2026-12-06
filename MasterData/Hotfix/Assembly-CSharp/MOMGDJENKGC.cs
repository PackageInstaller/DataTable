using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MOMGDJENKGC
{
	[CompilerGenerated]
	private MKGFCAGOKMA PCOOHCIPIPO__BackingField;

	private Action<MKGFCAGOKMA> JIDGKJIHOPI;

	private bool OKECBPMFKGG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BFHLHBELEHD;

	private Text MJMIPKLNPOA;

	private GFButton NIOHGFGIAIA;

	private Animator MGBHGJIEOLP;

	private RectTransform CMKLGAFEKJI;

	public MKGFCAGOKMA HILHMKMPPIO
	{
		[CompilerGenerated]
		get
		{
			return PCOOHCIPIPO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PCOOHCIPIPO__BackingField = value;
		}
	}

	public void MHEEICBDOEE()
	{
		HILHMKMPPIO = null;
		OKECBPMFKGG = false;
		JIDGKJIHOPI = null;
	}

	public void LDOCJHKOHBC(bool HIKCGIHCPJB)
	{
		CMKLGAFEKJI.KJKHOEOBEPE(HIKCGIHCPJB);
		NIOHGFGIAIA.interactable = HIKCGIHCPJB;
	}

	public void PKBKGFGNFBL(MKGFCAGOKMA GMIPMGAEFIL, bool IICBGLHGPFA, Action<MKGFCAGOKMA> OBCBPFPFOEO)
	{
		HILHMKMPPIO = GMIPMGAEFIL;
		OKECBPMFKGG = IICBGLHGPFA;
		JIDGKJIHOPI = OBCBPFPFOEO;
		BFHLHBELEHD.text = GMIPMGAEFIL?.EAHIBFKIJCH ?? string.Empty;
		MJMIPKLNPOA.text = GMIPMGAEFIL?.OOPCDMFNNIE.ToString() ?? "0";
	}

	[CompilerGenerated]
	private void MDEOPLJMOLO(GameObject PJIBLJBPEAO)
	{
		JIDGKJIHOPI?.Invoke(HILHMKMPPIO);
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		if (!(MGBHGJIEOLP == null))
		{
			int value = (AEGBDPPNNHC ? ((!OKECBPMFKGG) ? 1 : 2) : 0);
			MGBHGJIEOLP.SetInteger("Switch", value);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BFHLHBELEHD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EffectDescription");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		NIOHGFGIAIA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ProtocolOption");
		MGBHGJIEOLP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Select");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
	}

	public MOMGDJENKGC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MGBHGJIEOLP.keepAnimatorControllerStateOnDisable = true;
		NIOHGFGIAIA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			JIDGKJIHOPI?.Invoke(HILHMKMPPIO);
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
