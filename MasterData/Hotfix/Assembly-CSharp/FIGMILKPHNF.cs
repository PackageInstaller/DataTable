using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FIGMILKPHNF
{
	[CompilerGenerated]
	private sealed class LCFMMPDKFDK
	{
		public Action<uint> onClick;

		public uint cfgId;

		public LCFMMPDKFDK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void MMDICMBBBHI(GameObject o)
		{
			onClick(cfgId);
		}
	}

	private Animator EOBHELMIIEL;

	private CanvasGroup GDGKBOCBOLH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image JACADCHOLAN;

	private Image GCLAMIDCKEG;

	private GFButton GNKCLEGAMKL;

	private RectTransform HCKMFBMNJMH;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform HJACHMMDFAL;

	private RectTransform EAKMIDEBFMN;

	private RectTransform CFCEFBJPPAE;

	private Image FMJPGOLFCCO;

	private Image HBCJPIAOKCG;

	private Text DCLHIBHKHKB;

	public void MHEEICBDOEE()
	{
		OCJHPGDFPFE(AEGBDPPNNHC: false);
	}

	public void CNMIIGPMJFL()
	{
		OCJHPGDFPFE(AEGBDPPNNHC: false);
		HJACHMMDFAL.KJKHOEOBEPE(JLDANEKNAAH: false);
		HCKMFBMNJMH.KJKHOEOBEPE(JLDANEKNAAH: false);
		OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		GNKCLEGAMKL.interactable = true;
		DCLHIBHKHKB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		EAKMIDEBFMN.KJKHOEOBEPE(AEGBDPPNNHC);
		if (AEGBDPPNNHC)
		{
			if (EOBHELMIIEL != null)
			{
				EOBHELMIIEL.enabled = false;
			}
			if (GDGKBOCBOLH != null)
			{
				GDGKBOCBOLH.alpha = 1f;
			}
			return;
		}
		if (GDGKBOCBOLH != null)
		{
			GDGKBOCBOLH.alpha = 0f;
		}
		if (EOBHELMIIEL != null && !EOBHELMIIEL.enabled)
		{
			EOBHELMIIEL.enabled = true;
			EOBHELMIIEL.Rebind();
			EOBHELMIIEL.Update(0f);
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
		JACADCHOLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rank");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		GNKCLEGAMKL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ClickItem");
		HCKMFBMNJMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NoInstall");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
		CFCEFBJPPAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Exclusive");
		FMJPGOLFCCO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNoneBg");
		HBCJPIAOKCG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_None");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	public void FHFPHPPBEDL(uint PNNMKIICJPD, Action<uint> FAPMMFAGJFE, uint AJLCFLBNAMA)
	{
		LCFMMPDKFDK CS_0024_003C_003E8__locals8 = new LCFMMPDKFDK();
		CS_0024_003C_003E8__locals8.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals8.cfgId = PNNMKIICJPD;
		CNMIIGPMJFL();
		switch (AJLCFLBNAMA)
		{
		case 1u:
			APCFNMEIDEM.NBNDNDEHBBM("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Helmet_S", HBCJPIAOKCG);
			break;
		case 2u:
			APCFNMEIDEM.NBNDNDEHBBM("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Armor_S", HBCJPIAOKCG);
			break;
		case 3u:
			APCFNMEIDEM.NBNDNDEHBBM("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Bag_S", HBCJPIAOKCG);
			break;
		}
		HNIMGGOKOGD dataById = LKPKEOCIFAI.DPENCAIPCFP.GetDataById(AJLCFLBNAMA);
		if (dataById == null || CS_0024_003C_003E8__locals8.cfgId == 0)
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			GNKCLEGAMKL.interactable = false;
			return;
		}
		if (LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(CS_0024_003C_003E8__locals8.cfgId) == null)
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			APCFNMEIDEM.NBNDNDEHBBM(dataById.CJDEDJOKGLP, FMJPGOLFCCO);
			GNKCLEGAMKL.interactable = false;
			return;
		}
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals8.cfgId);
		if (dataById2 == null)
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			GNKCLEGAMKL.interactable = false;
			return;
		}
		HJACHMMDFAL.KJKHOEOBEPE(JLDANEKNAAH: true);
		APCFNMEIDEM.NCMKDNJHOKF(dataById2.IHCHOJFOAAJ, GCLAMIDCKEG);
		APCFNMEIDEM.NBNDNDEHBBM(string.Format(LKBDNFLEOMD.PGMOFBHPKDI, dataById2.LLHOLOLDGHL), JACADCHOLAN);
		if (CS_0024_003C_003E8__locals8.onClick == null)
		{
			GNKCLEGAMKL.interactable = false;
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals8.onClick(CS_0024_003C_003E8__locals8.cfgId);
		};
	}

	public FIGMILKPHNF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOBHELMIIEL = IIHMKDNGOAA.GetComponent<Animator>();
		GDGKBOCBOLH = EAKMIDEBFMN?.Find("ImgSel")?.GetComponent<CanvasGroup>();
		OCJHPGDFPFE(AEGBDPPNNHC: false);
	}

	public RectTransform BEKIMFBOCOE()
	{
		return IIOABMACGMK as RectTransform;
	}
}
