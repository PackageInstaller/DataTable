using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DKJGCIPCAAI
{
	[CompilerGenerated]
	private sealed class ACPCEHFBJEM
	{
		public Action onClick;

		internal void IONALCKIEOG(GameObject o)
		{
			onClick();
		}

		public ACPCEHFBJEM()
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
	private sealed class BJHMLIHLNBE
	{
		public Action onClick;

		internal void EMJBABKHMHG(CBCGPNPIKAL _)
		{
			onClick?.Invoke();
		}

		public BJHMLIHLNBE()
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

	private CBCGPNPIKAL IIAFALNHEHI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform EPMPLPGCNAN;

	private RectTransform BFOOKOHMLPL;

	private RectTransform DLKGNKNFGEA;

	private Image AOJHNBKFALE;

	private GFButton GNKCLEGAMKL;

	private RectTransform OEJJFBBMOGN;

	private ScrollListChild KOAOKFEEHHA;

	private RectTransform HDNOCBKKKCH;

	private RectTransform CMKLGAFEKJI;

	private Image KOMGMMCOIPI;

	public void PKBKGFGNFBL(NJEDNGHNLKB OIAPNLFMIFI, int MFKPKHGPOCK, uint GLMHFKJLMDP, uint EICKOKPLAJM = 0u, Action FAPMMFAGJFE = null)
	{
		PKBKGFGNFBL(OIAPNLFMIFI, MFKPKHGPOCK, GLMHFKJLMDP, EICKOKPLAJM, FAPMMFAGJFE, ENCBJCILNBC: false, MHHLMBCIOJM: true);
	}

	private void HLKPGDIBFBK(bool ENCBJCILNBC, int MFKPKHGPOCK, uint GLMHFKJLMDP, uint EICKOKPLAJM)
	{
		AOJHNBKFALE.KJKHOEOBEPE(!ENCBJCILNBC);
		KOMGMMCOIPI.KJKHOEOBEPE(ENCBJCILNBC);
		if (ENCBJCILNBC)
		{
			KOMGMMCOIPI.NOKAKOLECDM(MHJIIPMGNOD.GILPHDGMGHH(EICKOKPLAJM, MFKPKHGPOCK));
		}
		else
		{
			if (AOJHNBKFALE == null)
			{
				return;
			}
			uint num = 0u;
			NJEDNGHNLKB nJEDNGHNLKB = ((GLMHFKJLMDP != 0) ? Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(GLMHFKJLMDP, out var _) : null);
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0)
			{
				num = nJEDNGHNLKB.LPPNHNIELOA;
			}
			else if (EICKOKPLAJM != 0)
			{
				num = EICKOKPLAJM;
			}
			AFNLIALJFKH aFNLIALJFKH = ((num != 0) ? LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(num, ignoreEmpty: true) : null);
			if (aFNLIALJFKH == null)
			{
				return;
			}
			IJGKBHEBJDN dataById = LKPKEOCIFAI.NCGPAKAHGMI.GetDataById(aFNLIALJFKH.PAPJDGEPNMB, ignoreEmpty: true);
			if (dataById == null)
			{
				return;
			}
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				IGFLECBHDFD dataById2 = LKPKEOCIFAI.BOKOIELLPFP.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
				if (dataById2 != null && dataById2.HMAMJFBDMBD - 1 == MFKPKHGPOCK)
				{
					AOJHNBKFALE.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF(dataById2.KOEOHACHIOF));
					break;
				}
			}
		}
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		if (!(OEJJFBBMOGN == null))
		{
			OEJJFBBMOGN.KJKHOEOBEPE(JLDANEKNAAH: true);
			CanvasGroup component = OEJJFBBMOGN.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = (GFDABLKFBKG ? 1f : 0f);
			}
		}
	}

	public void MHEEICBDOEE()
	{
		if (GNKCLEGAMKL != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = null;
		}
		IIAFALNHEHI?.MHEEICBDOEE();
		IIAFALNHEHI = null;
	}

	public DKJGCIPCAAI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void MJGKEGIPGHJ(NJEDNGHNLKB OIAPNLFMIFI, Action FAPMMFAGJFE)
	{
		BJHMLIHLNBE CS_0024_003C_003E8__locals2 = new BJHMLIHLNBE();
		CS_0024_003C_003E8__locals2.onClick = FAPMMFAGJFE;
		if (IIAFALNHEHI == null && KOAOKFEEHHA != null)
		{
			IIAFALNHEHI = new CBCGPNPIKAL(KOAOKFEEHHA.GHHMGPGKEBD());
		}
		if (IIAFALNHEHI != null)
		{
			IIAFALNHEHI.PKBKGFGNFBL(OIAPNLFMIFI);
			IIAFALNHEHI.BLIEONLPDPM((CBCGPNPIKAL _) =>
			{
				CS_0024_003C_003E8__locals2.onClick?.Invoke();
			});
			IIAFALNHEHI.AGHHMENBCAK(IDJOLHPECMD: true);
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
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		AOJHNBKFALE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PartEmpty");
		GNKCLEGAMKL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ClickItem");
		OEJJFBBMOGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSel");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		KOMGMMCOIPI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PluginEmpty");
	}

	public void PKBKGFGNFBL(NJEDNGHNLKB OIAPNLFMIFI, int MFKPKHGPOCK, uint GLMHFKJLMDP, uint EICKOKPLAJM, Action FAPMMFAGJFE, bool ENCBJCILNBC, bool MHHLMBCIOJM)
	{
		ACPCEHFBJEM CS_0024_003C_003E8__locals4 = new ACPCEHFBJEM();
		CS_0024_003C_003E8__locals4.onClick = FAPMMFAGJFE;
		uint num = OIAPNLFMIFI?.LPPNHNIELOA ?? 0;
		bool flag = ((num != 0) ? LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num, ignoreEmpty: true) : null) != null;
		bool flag2 = !MHHLMBCIOJM;
		DLKGNKNFGEA.KJKHOEOBEPE(flag2);
		CMKLGAFEKJI.KJKHOEOBEPE(!flag2 && !flag);
		BFOOKOHMLPL.KJKHOEOBEPE(flag && !flag2);
		EPMPLPGCNAN.KJKHOEOBEPE(!flag | flag2);
		if (flag2)
		{
			IIAFALNHEHI?.AGHHMENBCAK(IDJOLHPECMD: false);
			AOJHNBKFALE.KJKHOEOBEPE(JLDANEKNAAH: false);
			KOMGMMCOIPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (flag)
		{
			AOJHNBKFALE.KJKHOEOBEPE(JLDANEKNAAH: false);
			KOMGMMCOIPI.KJKHOEOBEPE(JLDANEKNAAH: false);
			MJGKEGIPGHJ(OIAPNLFMIFI, CS_0024_003C_003E8__locals4.onClick);
		}
		else
		{
			IIAFALNHEHI?.AGHHMENBCAK(IDJOLHPECMD: false);
			HLKPGDIBFBK(ENCBJCILNBC, MFKPKHGPOCK, GLMHFKJLMDP, EICKOKPLAJM);
		}
		bool jLDANEKNAAH = (!flag & MHHLMBCIOJM) && (ENCBJCILNBC ? MHJIIPMGNOD.CIECHCFBJJM(EICKOKPLAJM, MFKPKHGPOCK) : MHJIIPMGNOD.AEKIOCECBGL(GLMHFKJLMDP, EICKOKPLAJM, MFKPKHGPOCK));
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
		if (!(GNKCLEGAMKL != null))
		{
			return;
		}
		if (CS_0024_003C_003E8__locals4.onClick == null)
		{
			GNKCLEGAMKL.interactable = false;
			MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = null;
			return;
		}
		GNKCLEGAMKL.interactable = true;
		MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals4.onClick();
		};
	}
}
