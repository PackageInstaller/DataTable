using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBOBBPFKBFN
{
	[CompilerGenerated]
	private sealed class HOEKNMBIJOP
	{
		public Action<uint> onClick;

		public uint itemId;

		internal void IONALCKIEOG(GameObject o)
		{
			onClick?.Invoke(itemId);
		}

		public HOEKNMBIJOP()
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
	}

	[CompilerGenerated]
	private sealed class KALBCPCJNLI
	{
		public Action<uint> onClick;

		public uint cfgId;

		public KALBCPCJNLI()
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
			onClick?.Invoke(cfgId);
		}
	}

	[CompilerGenerated]
	private sealed class DEMMKANDLFN
	{
		public Action onClick;

		internal void IFDDGDOLBOG(GameObject o)
		{
			onClick();
		}

		public DEMMKANDLFN()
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
	}

	private readonly HGHFPBKMEDA EDDADKCAKGB = new HGHFPBKMEDA();

	public const string CNDCPGGBKML = "UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Armor";

	public const string CEFAKJONKFK = "UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Bag";

	public const string BECHIKFJHMD = "UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Helmet";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image JACADCHOLAN;

	private Image GCLAMIDCKEG;

	private GFButton GNKCLEGAMKL;

	private RectTransform HCKMFBMNJMH;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform HJACHMMDFAL;

	private Image FMJPGOLFCCO;

	private Image HBCJPIAOKCG;

	private RectTransform CFCEFBJPPAE;

	private RectTransform EAKMIDEBFMN;

	private RectTransform PFDCMHHMDOL;

	private Animator BDOHHLOOFPP;

	private Image JOHIBGPDAMP;

	private RectTransform BBFJAHBOFGA;

	private RectTransform DLKGNKNFGEA;

	private RectTransform FJPJFPHCHBD;

	private RectTransform EIALGGBGIHH;

	private RectTransform BCHIIJFJKAM;

	private RectTransform JBKBEKAMHMM;

	private RectTransform KEKFBHDBEBD;

	private Text DCLHIBHKHKB;

	private Image GBODHBCPFMJ;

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
		FMJPGOLFCCO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNoneBg");
		HBCJPIAOKCG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_None");
		CFCEFBJPPAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Exclusive");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
		PFDCMHHMDOL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NowSelect");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		JOHIBGPDAMP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrHead");
		BBFJAHBOFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPluginHead");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		FJPJFPHCHBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBroken");
		EIALGGBGIHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Condition");
		BCHIIJFJKAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MaxBar");
		JBKBEKAMHMM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NowMaxBar");
		KEKFBHDBEBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bar");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GBODHBCPFMJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrQualityColor");
	}

	private void GNOADNHCOHJ()
	{
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		EIALGGBGIHH.KJKHOEOBEPE(JLDANEKNAAH: false);
		FJPJFPHCHBD.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void DBFJPDMOJFB(int MFKPKHGPOCK, uint EICKOKPLAJM)
	{
		GNKCLEGAMKL.interactable = true;
		MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = null;
		CFCEFBJPPAE.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (BDOHHLOOFPP != null)
		{
			BDOHHLOOFPP.SetBool("Bool", value: false);
		}
		if (HBCJPIAOKCG != null)
		{
			HBCJPIAOKCG.NOKAKOLECDM(MHJIIPMGNOD.GILPHDGMGHH(EICKOKPLAJM, MFKPKHGPOCK));
		}
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		EAKMIDEBFMN.KJKHOEOBEPE(GFDABLKFBKG);
		GNKCLEGAMKL.interactable = !GFDABLKFBKG;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void FADDBELMCHK(bool BBGOKOMDHJH)
	{
		PFDCMHHMDOL.KJKHOEOBEPE(BBGOKOMDHJH);
	}

	public void FHFPHPPBEDL(uint PNNMKIICJPD, Action<uint> FAPMMFAGJFE, uint AJLCFLBNAMA)
	{
		KALBCPCJNLI CS_0024_003C_003E8__locals8 = new KALBCPCJNLI();
		CS_0024_003C_003E8__locals8.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals8.cfgId = PNNMKIICJPD;
		CNMIIGPMJFL();
		if (BDOHHLOOFPP != null)
		{
			BDOHHLOOFPP.SetBool("Bool", value: false);
		}
		switch (AJLCFLBNAMA)
		{
		case 1u:
			HBCJPIAOKCG.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Helmet"));
			break;
		case 2u:
			HBCJPIAOKCG.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Armor"));
			break;
		case 3u:
			HBCJPIAOKCG.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Bag"));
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
			FMJPGOLFCCO.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(dataById.CJDEDJOKGLP));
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
		GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById2.IHCHOJFOAAJ);
		KEKADFLNGOO(dataById2.LLHOLOLDGHL);
		if (CS_0024_003C_003E8__locals8.onClick == null)
		{
			GNKCLEGAMKL.interactable = false;
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals8.onClick?.Invoke(CS_0024_003C_003E8__locals8.cfgId);
		};
	}

	public void ILNKJDLPCLL(bool MDGMOALONOI, Action FAPMMFAGJFE = null)
	{
		DEMMKANDLFN CS_0024_003C_003E8__locals3 = new DEMMKANDLFN();
		CS_0024_003C_003E8__locals3.onClick = FAPMMFAGJFE;
		if (MDGMOALONOI)
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		DLKGNKNFGEA.KJKHOEOBEPE(MDGMOALONOI);
		if (!MDGMOALONOI)
		{
			return;
		}
		GNKCLEGAMKL.interactable = true;
		if (CS_0024_003C_003E8__locals3.onClick == null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = null;
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals3.onClick();
		};
	}

	public void CNMIIGPMJFL()
	{
		HJACHMMDFAL.KJKHOEOBEPE(JLDANEKNAAH: false);
		HCKMFBMNJMH.KJKHOEOBEPE(JLDANEKNAAH: false);
		OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		CFCEFBJPPAE.KJKHOEOBEPE(JLDANEKNAAH: false);
		EAKMIDEBFMN.KJKHOEOBEPE(JLDANEKNAAH: false);
		PFDCMHHMDOL.KJKHOEOBEPE(JLDANEKNAAH: false);
		BBFJAHBOFGA.KJKHOEOBEPE(JLDANEKNAAH: false);
		GNOADNHCOHJ();
		GNKCLEGAMKL.interactable = true;
	}

	public void PKBKGFGNFBL(uint KOKKEMABOMA, Action<uint> FAPMMFAGJFE = null)
	{
		HOEKNMBIJOP CS_0024_003C_003E8__locals7 = new HOEKNMBIJOP();
		CS_0024_003C_003E8__locals7.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals7.itemId = KOKKEMABOMA;
		CNMIIGPMJFL();
		if (BDOHHLOOFPP != null)
		{
			BDOHHLOOFPP.SetBool("Bool", value: false);
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals7.itemId, ignoreEmpty: true);
		if (dataById == null || CS_0024_003C_003E8__locals7.itemId == 0)
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			GNKCLEGAMKL.interactable = false;
			return;
		}
		HJACHMMDFAL.KJKHOEOBEPE(JLDANEKNAAH: true);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.IHCHOJFOAAJ);
		KEKADFLNGOO(dataById.LLHOLOLDGHL);
		if (CS_0024_003C_003E8__locals7.onClick == null)
		{
			GNKCLEGAMKL.interactable = false;
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals7.onClick?.Invoke(CS_0024_003C_003E8__locals7.itemId);
		};
	}

	public DBOBBPFKBFN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GNOADNHCOHJ();
	}

	public void BPFAEJEPBBI(NJEDNGHNLKB OIAPNLFMIFI)
	{
		OIJFLKHENML oIJFLKHENML = ((OIAPNLFMIFI != null && OIAPNLFMIFI.LPPNHNIELOA != 0) ? LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true) : null);
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			string lOFOELMBDBM = ((oIJFLKHENML != null && oIJFLKHENML.MOLMKCBPIAH != null) ? oIJFLKHENML.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty);
			EDDADKCAKGB.FEFCMDCNIAL(DCLHIBHKHKB, lOFOELMBDBM);
		}
		CMEANPILAEG cMEANPILAEG = OIAPNLFMIFI?.BBNIHFNPDFO();
		bool flag = cMEANPILAEG != null && cMEANPILAEG.GFEEDLACBNG != 0;
		EIALGGBGIHH.KJKHOEOBEPE(flag);
		if (!flag)
		{
			FJPJFPHCHBD.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		int num = OIAPNLFMIFI.JDCCMEEPBMJ();
		int num2 = OIAPNLFMIFI.JIJPHBCMPGO();
		int num3 = (int)Math.Floor((double)num * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG);
		FJPJFPHCHBD.KJKHOEOBEPE(num3 <= 0 && num2 > 0);
		float num4 = cMEANPILAEG.GFEEDLACBNG;
		BHFJKEBJDIO(KEKFBHDBEBD, (float)num / num4);
		BHFJKEBJDIO(JBKBEKAMHMM, (float)OIAPNLFMIFI.JIJPHBCMPGO() / num4);
		BHFJKEBJDIO(BCHIIJFJKAM, 1f);
	}

	private void KEKADFLNGOO(int LLHOLOLDGHL)
	{
		if (!(JACADCHOLAN == null))
		{
			JACADCHOLAN.color = Color.white;
			JACADCHOLAN.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Color_{LLHOLOLDGHL}.png");
		}
	}

	private static void BHFJKEBJDIO(RectTransform OLMDOLGNCOL, float IPPLJAEKFGE)
	{
		if (!(OLMDOLGNCOL == null))
		{
			Image component = OLMDOLGNCOL.GetComponent<Image>();
			if (component != null)
			{
				component.fillAmount = IPPLJAEKFGE;
			}
		}
	}

	public void MHEEICBDOEE()
	{
		EDDADKCAKGB.GCOIBHGFMOC();
	}

	public void GHFBIPNAGJM(bool NGADOECMJMP)
	{
		GNKCLEGAMKL.interactable = NGADOECMJMP;
		if (!NGADOECMJMP)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = null;
		}
	}

	public void APGNPCJMJFI(uint GLMHFKJLMDP)
	{
		bool flag = GLMHFKJLMDP != 0;
		BBFJAHBOFGA.KJKHOEOBEPE(flag);
		if (flag)
		{
			JOHIBGPDAMP.NOKAKOLECDM(APCFNMEIDEM.CDALNEDOMKA(GLMHFKJLMDP));
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
			if (dataById != null && GBODHBCPFMJ != null)
			{
				GBODHBCPFMJ.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
			}
		}
	}
}
