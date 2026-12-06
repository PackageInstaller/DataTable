using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EODPEJKFGGI
{
	[CompilerGenerated]
	private sealed class AALKEHPPIMD
	{
		public Action onClick;

		public AALKEHPPIMD()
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

		internal void IONALCKIEOG(GameObject o)
		{
			onClick();
		}
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform EPMPLPGCNAN;

	private RectTransform BFOOKOHMLPL;

	private RectTransform DLKGNKNFGEA;

	private RectTransform BKMNGIDKECM;

	private RectTransform DLABECIBKKA;

	private Image GCLAMIDCKEG;

	private Image MFKJAPBBBAB;

	private Image OJEGAHBHDAM;

	private GFButton GNKCLEGAMKL;

	private RectTransform HDNOCBKKKCH;

	private Image EIFODNMBELL;

	private RectTransform CMKLGAFEKJI;

	private Text DCLHIBHKHKB;

	private RectTransform EKKPFJKFGAH;

	private Image HJBMDJCFMCO;

	private Image LBKJENLMJIM;

	private Image HBIICEPNCLH;

	private RectTransform FJPJFPHCHBD;

	public EODPEJKFGGI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		Transform transform = ((IIOABMACGMK != null) ? IIOABMACGMK.Find("ImgSel") : null);
		if (!(transform == null))
		{
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			CanvasGroup component = transform.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = (GFDABLKFBKG ? 1f : 0f);
			}
		}
	}

	public void PKBKGFGNFBL(NJEDNGHNLKB OIAPNLFMIFI, int MFKPKHGPOCK, uint GLMHFKJLMDP, uint EICKOKPLAJM = 0u, Action FAPMMFAGJFE = null)
	{
		AALKEHPPIMD CS_0024_003C_003E8__locals3 = new AALKEHPPIMD();
		CS_0024_003C_003E8__locals3.onClick = FAPMMFAGJFE;
		uint num = OIAPNLFMIFI?.LPPNHNIELOA ?? 0;
		OIJFLKHENML oIJFLKHENML = ((num != 0) ? LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num, ignoreEmpty: true) : null);
		bool flag = oIJFLKHENML != null;
		EPMPLPGCNAN.KJKHOEOBEPE(JLDANEKNAAH: true);
		BFOOKOHMLPL.KJKHOEOBEPE(flag);
		CMKLGAFEKJI.KJKHOEOBEPE(!flag);
		DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = (flag ? oIJFLKHENML.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty);
		}
		GJAFLJHPPJC(flag ? OIAPNLFMIFI : null);
		if (flag)
		{
			if (GCLAMIDCKEG != null)
			{
				GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(oIJFLKHENML.IHCHOJFOAAJ);
			}
			Color color = APCFNMEIDEM.DIEPFFBDJAJ(oIJFLKHENML.LLHOLOLDGHL);
			if (MFKJAPBBBAB != null)
			{
				MFKJAPBBBAB.color = color;
			}
			if (EIFODNMBELL != null)
			{
				EIFODNMBELL.color = color;
			}
		}
		else
		{
			HLKPGDIBFBK(MFKPKHGPOCK, GLMHFKJLMDP, EICKOKPLAJM);
		}
		HDNOCBKKKCH.KJKHOEOBEPE(!flag && MHJIIPMGNOD.AEKIOCECBGL(GLMHFKJLMDP, EICKOKPLAJM, MFKPKHGPOCK));
		if (!(GNKCLEGAMKL != null))
		{
			return;
		}
		if (CS_0024_003C_003E8__locals3.onClick == null)
		{
			GNKCLEGAMKL.interactable = false;
			MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = null;
			return;
		}
		GNKCLEGAMKL.interactable = true;
		MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals3.onClick();
		};
	}

	private void HLKPGDIBFBK(int MFKPKHGPOCK, uint GLMHFKJLMDP, uint EICKOKPLAJM)
	{
		if (OJEGAHBHDAM == null)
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
				OJEGAHBHDAM.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF(dataById2.KOEOHACHIOF));
				break;
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		BKMNGIDKECM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_QualityLine");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		OJEGAHBHDAM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgEmpty");
		GNKCLEGAMKL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ClickItem");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		EIFODNMBELL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine2");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EKKPFJKFGAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCondition");
		HJBMDJCFMCO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MaxBar");
		LBKJENLMJIM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NowMaxBar");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		FJPJFPHCHBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBroken");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (GNKCLEGAMKL != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = null;
		}
	}

	private void GJAFLJHPPJC(NJEDNGHNLKB OIAPNLFMIFI)
	{
		CMEANPILAEG cMEANPILAEG = OIAPNLFMIFI?.BBNIHFNPDFO();
		bool flag = cMEANPILAEG != null && cMEANPILAEG.GFEEDLACBNG != 0;
		EKKPFJKFGAH.KJKHOEOBEPE(flag);
		if (!flag)
		{
			FJPJFPHCHBD.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		int num = OIAPNLFMIFI.JDCCMEEPBMJ();
		int num2 = (int)Math.Floor((double)num * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG);
		FJPJFPHCHBD.KJKHOEOBEPE(num2 <= 0);
		float num3 = cMEANPILAEG.GFEEDLACBNG;
		if (HBIICEPNCLH != null)
		{
			HBIICEPNCLH.fillAmount = (float)num / num3;
		}
		if (LBKJENLMJIM != null)
		{
			LBKJENLMJIM.fillAmount = (float)OIAPNLFMIFI.JIJPHBCMPGO() / num3;
		}
		if (HJBMDJCFMCO != null)
		{
			HJBMDJCFMCO.fillAmount = 1f;
		}
	}
}
