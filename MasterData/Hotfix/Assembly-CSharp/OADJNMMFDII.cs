using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OADJNMMFDII
{
	[CompilerGenerated]
	private sealed class CJNJCJCGDJH
	{
		public Action onClick;

		internal void IONALCKIEOG(GameObject o)
		{
			onClick?.Invoke();
		}

		public CJNJCJCGDJH()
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

	private CBCGPNPIKAL KIJBNCELOOG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild KOAOKFEEHHA;

	private Text DCLHIBHKHKB;

	private Text BALPIFAECBK;

	private RectTransform BLDJJFDKDJN;

	private RectTransform BJDKKBHOBPJ;

	private Image HJBMDJCFMCO;

	private Image LBKJENLMJIM;

	private Image HBIICEPNCLH;

	private GFButton FFMKONOGMHJ;

	public void MHEEICBDOEE()
	{
		KIJBNCELOOG?.MHEEICBDOEE();
		KIJBNCELOOG = null;
	}

	private void GJAFLJHPPJC(NJEDNGHNLKB OIAPNLFMIFI)
	{
		CMEANPILAEG cMEANPILAEG = OIAPNLFMIFI.BBNIHFNPDFO();
		int num = OIAPNLFMIFI.JDCCMEEPBMJ();
		int num2 = OIAPNLFMIFI.JIJPHBCMPGO();
		bool flag = cMEANPILAEG != null && cMEANPILAEG.GFEEDLACBNG != 0;
		BJDKKBHOBPJ.KJKHOEOBEPE(flag);
		if (!flag)
		{
			BALPIFAECBK.text = string.Empty;
			return;
		}
		double num3 = LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG;
		BALPIFAECBK.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(2001011)}({(int)Math.Floor((double)num * num3)}/{(int)Math.Floor((double)num2 * num3)})";
		float num4 = cMEANPILAEG.GFEEDLACBNG;
		if (HBIICEPNCLH != null)
		{
			HBIICEPNCLH.fillAmount = (float)num / num4;
		}
		if (LBKJENLMJIM != null)
		{
			LBKJENLMJIM.fillAmount = (float)num2 / num4;
		}
		if (HJBMDJCFMCO != null)
		{
			HJBMDJCFMCO.fillAmount = 1f;
		}
	}

	public void PKBKGFGNFBL(NJEDNGHNLKB OIAPNLFMIFI, bool AEGBDPPNNHC, Action FAPMMFAGJFE)
	{
		CJNJCJCGDJH CS_0024_003C_003E8__locals2 = new CJNJCJCGDJH();
		CS_0024_003C_003E8__locals2.onClick = FAPMMFAGJFE;
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		KIJBNCELOOG?.PKBKGFGNFBL(OIAPNLFMIFI);
		KIJBNCELOOG?.LBCGLIEFOAL(KOFAKOLJGMD: false);
		KIJBNCELOOG?.EMJDMIBLKHF(FMDHHEJLPML: false);
		BLDJJFDKDJN.KJKHOEOBEPE(AEGBDPPNNHC);
		if (FFMKONOGMHJ != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject o) =>
			{
				CS_0024_003C_003E8__locals2.onClick?.Invoke();
			};
		}
		OIJFLKHENML oIJFLKHENML = OIAPNLFMIFI.DGCLFFFHGPI();
		DCLHIBHKHKB.text = ((oIJFLKHENML != null && oIJFLKHENML.MOLMKCBPIAH != null) ? oIJFLKHENML.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty);
		GJAFLJHPPJC(OIAPNLFMIFI);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		BJDKKBHOBPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgress");
		HJBMDJCFMCO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MaxBar");
		LBKJENLMJIM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NowMaxBar");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	public OADJNMMFDII(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (KOAOKFEEHHA != null)
		{
			KIJBNCELOOG = new CBCGPNPIKAL(KOAOKFEEHHA.GHHMGPGKEBD());
			KIJBNCELOOG.LBCGLIEFOAL(KOFAKOLJGMD: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
