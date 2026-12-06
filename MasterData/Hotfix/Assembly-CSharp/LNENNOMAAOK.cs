using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LNENNOMAAOK
{
	[CompilerGenerated]
	private sealed class NNIMMJMOANB
	{
		public Action onClick;

		internal void JDJFPOIFGLN(GameObject o)
		{
			onClick();
		}

		public NNIMMJMOANB()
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
	private sealed class OOHCPLDFEDI
	{
		public LNENNOMAAOK _003C_003E4__this;

		public bool isLocked;

		internal void IFDDGDOLBOG(object o)
		{
			_003C_003E4__this.EOGJENKEHBF = null;
			if (_003C_003E4__this.BDOHHLOOFPP != null)
			{
				_003C_003E4__this.BDOHHLOOFPP.SetBool("Switch", isLocked);
			}
		}

		public OOHCPLDFEDI()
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

	private AJKNCHEJGEA EOGJENKEHBF;

	private readonly HGHFPBKMEDA EDDADKCAKGB = new HGHFPBKMEDA();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private GFButton GNKCLEGAMKL;

	private Animator BDOHHLOOFPP;

	private Image MFKJAPBBBAB;

	private RectTransform JFLMEFLBOOK;

	private RectTransform BFOOKOHMLPL;

	private Image OJEGAHBHDAM;

	private Component HBHILCBHMNK;

	private Component CFCEFBJPPAE;

	private Component ALECGJNLLNK;

	private RectTransform HDNOCBKKKCH;

	private Image EIFODNMBELL;

	private Text DCLHIBHKHKB;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void HLKPGDIBFBK(int MFKPKHGPOCK, uint EICKOKPLAJM)
	{
		if (!(OJEGAHBHDAM == null))
		{
			OJEGAHBHDAM.NOKAKOLECDM(MHJIIPMGNOD.GILPHDGMGHH(EICKOKPLAJM, MFKPKHGPOCK));
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		GNKCLEGAMKL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ClickItem");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		JFLMEFLBOOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgEmpty");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
		OJEGAHBHDAM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgEmpty");
		HBHILCBHMNK = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_SlotNum");
		CFCEFBJPPAE = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Exclusive");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Num");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		EIFODNMBELL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine2");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	public void PKBKGFGNFBL(PDGMKLNKBLL PEFGCHGCNEB)
	{
		uint kOKKEMABOMA = PEFGCHGCNEB?.IMCLALOFABK?.LPPNHNIELOA ?? 0;
		IPPHGLHMOEI(kOKKEMABOMA, null);
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private bool IPPHGLHMOEI(uint KOKKEMABOMA, Action FAPMMFAGJFE)
	{
		NNIMMJMOANB CS_0024_003C_003E8__locals3 = new NNIMMJMOANB();
		CS_0024_003C_003E8__locals3.onClick = FAPMMFAGJFE;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
		bool flag = dataById != null && KOKKEMABOMA != 0;
		JFLMEFLBOOK.KJKHOEOBEPE(!flag);
		BFOOKOHMLPL.KJKHOEOBEPE(flag);
		if (DCLHIBHKHKB != null)
		{
			EDDADKCAKGB.FEFCMDCNIAL(DCLHIBHKHKB, flag ? dataById.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty);
		}
		if (flag)
		{
			if (GCLAMIDCKEG != null)
			{
				GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.IHCHOJFOAAJ);
			}
			Color color = APCFNMEIDEM.DIEPFFBDJAJ(dataById.LLHOLOLDGHL);
			if (MFKJAPBBBAB != null)
			{
				MFKJAPBBBAB.color = color;
			}
			if (EIFODNMBELL != null)
			{
				EIFODNMBELL.color = color;
			}
		}
		CFCEFBJPPAE.KJKHOEOBEPE(JLDANEKNAAH: false);
		HBHILCBHMNK.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (GNKCLEGAMKL != null)
		{
			if (CS_0024_003C_003E8__locals3.onClick == null)
			{
				GNKCLEGAMKL.interactable = false;
				MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = null;
			}
			else
			{
				GNKCLEGAMKL.interactable = true;
				MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = (GameObject o) =>
				{
					CS_0024_003C_003E8__locals3.onClick();
				};
			}
		}
		if (BDOHHLOOFPP != null)
		{
			BDOHHLOOFPP.SetBool("Bool", value: false);
		}
		return flag;
	}

	private void OIKKNBBHFOH()
	{
		if (EOGJENKEHBF != null)
		{
			Singleton<GIFAMAJJIJH>.Instance.LACFIFENPBK(EOGJENKEHBF);
			EOGJENKEHBF = null;
		}
	}

	private void NNCECAFDKOH()
	{
		if (!(HDNOCBKKKCH == null) && HDNOCBKKKCH.childCount <= 0)
		{
			HDNOCBKKKCH.GetComponent<ScrollListChild>()?.GHHMGPGKEBD();
		}
	}

	public void PKBKGFGNFBL(uint KOKKEMABOMA, Action FAPMMFAGJFE = null, int MFKPKHGPOCK = 0, uint EICKOKPLAJM = 0u, bool MHHLMBCIOJM = true)
	{
		bool flag = IPPHGLHMOEI(KOKKEMABOMA, FAPMMFAGJFE);
		HLKPGDIBFBK(MFKPKHGPOCK, EICKOKPLAJM);
		HDNOCBKKKCH.KJKHOEOBEPE((!flag & MHHLMBCIOJM) && MHJIIPMGNOD.CIECHCFBJJM(EICKOKPLAJM, MFKPKHGPOCK));
	}

	public void MHEEICBDOEE()
	{
		OIKKNBBHFOH();
		EDDADKCAKGB.GCOIBHGFMOC();
	}

	public void ILNKJDLPCLL(bool MDGMOALONOI)
	{
		OOHCPLDFEDI CS_0024_003C_003E8__locals6 = new OOHCPLDFEDI();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.isLocked = MDGMOALONOI;
		OIKKNBBHFOH();
		EOGJENKEHBF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.EOGJENKEHBF = null;
			if (CS_0024_003C_003E8__locals6._003C_003E4__this.BDOHHLOOFPP != null)
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.BDOHHLOOFPP.SetBool("Switch", CS_0024_003C_003E8__locals6.isLocked);
			}
		});
	}

	public LNENNOMAAOK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		NNCECAFDKOH();
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		GNKCLEGAMKL.interactable = !GFDABLKFBKG;
	}
}
