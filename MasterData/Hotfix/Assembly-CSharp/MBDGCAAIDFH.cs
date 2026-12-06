using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MBDGCAAIDFH
{
	[CompilerGenerated]
	private sealed class PKACNIINJDH
	{
		public Action<bool> clickCallback;

		public bool isBody;

		public PKACNIINJDH()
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

		internal void IONALCKIEOG()
		{
			clickCallback?.Invoke(isBody);
		}
	}

	private string GPCKLMCIDPH = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Equipment";

	private string PECGPINJOEL = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Helmet";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Text DLOHGCHCJOH;

	private Image HBIICEPNCLH;

	private Image HJBMDJCFMCO;

	private Image LBKJENLMJIM;

	private Image GCLAMIDCKEG;

	private GFButton FFMKONOGMHJ;

	private RectTransform AIFJCMANGMG;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform ONAHKCACMHK;

	internal void PKBKGFGNFBL(DGCGFGFLLDL DMLAAAJAFLL, bool JFJJCFJLIKE = false, Action<bool> OBCBPFPFOEO = null)
	{
		PKACNIINJDH CS_0024_003C_003E8__locals6 = new PKACNIINJDH();
		CS_0024_003C_003E8__locals6.clickCallback = OBCBPFPFOEO;
		CS_0024_003C_003E8__locals6.isBody = JFJJCFJLIKE;
		if (DMLAAAJAFLL == null)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		FFMKONOGMHJ.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals6.clickCallback?.Invoke(CS_0024_003C_003E8__locals6.isBody);
		});
		OBOEPKHJEBJ.KJKHOEOBEPE(string.IsNullOrEmpty(DMLAAAJAFLL.KBLHIALEANI));
		ONAHKCACMHK.KJKHOEOBEPE(!string.IsNullOrEmpty(DMLAAAJAFLL.KBLHIALEANI));
		Text componentInChildren = OBOEPKHJEBJ.GetComponentInChildren<Text>();
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = DMLAAAJAFLL.MOLMKCBPIAH ?? string.Empty;
		}
		if (GAPBBEOBNKF != null)
		{
			GAPBBEOBNKF.text = (string.IsNullOrEmpty(DMLAAAJAFLL.KBLHIALEANI) ? "0" : DMLAAAJAFLL.KBLHIALEANI);
		}
		if (DLOHGCHCJOH != null)
		{
			DLOHGCHCJOH.KJKHOEOBEPE(DMLAAAJAFLL.BCCMLNFNJCE > 0f);
			DLOHGCHCJOH.text = $"{DMLAAAJAFLL.BIOEKFGGNHH}/{DMLAAAJAFLL.BCCMLNFNJCE}";
		}
		GCLAMIDCKEG.NOKAKOLECDM(CS_0024_003C_003E8__locals6.isBody ? APCFNMEIDEM.CBCCOEEJCOB(GPCKLMCIDPH) : APCFNMEIDEM.CBCCOEEJCOB(PECGPINJOEL));
		if (string.IsNullOrEmpty(DMLAAAJAFLL.KBLHIALEANI))
		{
			componentInChildren.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(CS_0024_003C_003E8__locals6.isBody ? 2015018 : 2015017));
		}
		AIFJCMANGMG.KJKHOEOBEPE(JLDANEKNAAH: true);
		float num = Mathf.Clamp(DMLAAAJAFLL.BIOEKFGGNHH, 0f, DMLAAAJAFLL.PCDMMNCLNBO);
		if (HJBMDJCFMCO != null)
		{
			HJBMDJCFMCO.fillAmount = 1f;
		}
		if (LBKJENLMJIM != null)
		{
			LBKJENLMJIM.fillAmount = Mathf.Clamp01(DMLAAAJAFLL.PCDMMNCLNBO / DMLAAAJAFLL.BCCMLNFNJCE);
		}
		if (HBIICEPNCLH != null)
		{
			HBIICEPNCLH.fillAmount = Mathf.Clamp01(num / DMLAAAJAFLL.BCCMLNFNJCE);
		}
		if (DMLAAAJAFLL.BCCMLNFNJCE > num)
		{
			LBKILJOAJBJ.ACGHAMDANGJ(GCLAMIDCKEG, num, DMLAAAJAFLL.BCCMLNFNJCE);
			LBKILJOAJBJ.ACGHAMDANGJ(DCLHIBHKHKB, num, DMLAAAJAFLL.BCCMLNFNJCE);
			LBKILJOAJBJ.ACGHAMDANGJ(GAPBBEOBNKF, num, DMLAAAJAFLL.BCCMLNFNJCE);
			LBKILJOAJBJ.ACGHAMDANGJ(DLOHGCHCJOH, num, DMLAAAJAFLL.BCCMLNFNJCE);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DLOHGCHCJOH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Condition");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		HJBMDJCFMCO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MaxBar");
		LBKJENLMJIM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NowMaxBar");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		AIFJCMANGMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpConditionBar");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
	}

	public MBDGCAAIDFH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}
}
