using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KBCDEIPJDJJ
{
	[CompilerGenerated]
	private sealed class OKGKADGFJMG
	{
		public Action<int> clickCallback;

		public int attributeId;

		internal void IONALCKIEOG()
		{
			clickCallback?.Invoke(attributeId);
		}

		public OKGKADGFJMG()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private Image HBIICEPNCLH;

	private Image INKMBEIBJHN;

	private Image GCLAMIDCKEG;

	private GFButton NIEFHGPDOCN;

	private RectTransform NGJJFAAJFAD;

	private RectTransform ODDAPEMABAE;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		INKMBEIBJHN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BarBg");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		NIEFHGPDOCN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Attribute");
		NGJJFAAJFAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBar");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	internal void PKBKGFGNFBL(GKOGKIDJBAP DMLAAAJAFLL, Action<int> OBCBPFPFOEO = null)
	{
		OKGKADGFJMG CS_0024_003C_003E8__locals4 = new OKGKADGFJMG();
		CS_0024_003C_003E8__locals4.clickCallback = OBCBPFPFOEO;
		if (DMLAAAJAFLL == null)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = DMLAAAJAFLL.MOLMKCBPIAH ?? string.Empty;
		}
		string lOFOELMBDBM = LKPKEOCIFAI.AMBEFNHMANE.GetDataById((uint)DMLAAAJAFLL.DAMAFFHJCHG)?.GPCAEFFCAME;
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.GPGMEIDMOBK(lOFOELMBDBM));
		CS_0024_003C_003E8__locals4.attributeId = (int)DMLAAAJAFLL.DAMAFFHJCHG;
		NIEFHGPDOCN.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals4.clickCallback?.Invoke(CS_0024_003C_003E8__locals4.attributeId);
		});
		if (PGNJGOFEKHH != null)
		{
			PGNJGOFEKHH.text = DMLAAAJAFLL.KCPECHFCGDA;
		}
		if (CACFOENHGOB != null)
		{
			CACFOENHGOB.text = DMLAAAJAFLL.HCMGNFFOOIB;
		}
		NGJJFAAJFAD.KJKHOEOBEPE(JLDANEKNAAH: true);
		ODDAPEMABAE.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (HBIICEPNCLH != null)
		{
			HBIICEPNCLH.fillAmount = OIKKCBJGPPP(DMLAAAJAFLL.CPBCCELOMJJ, DMLAAAJAFLL.ECFJNJHLJDG);
			LBKILJOAJBJ.BDOLMIDFENA(HBIICEPNCLH, DMLAAAJAFLL);
		}
		LBKILJOAJBJ.LHLNOGLOMJO(DCLHIBHKHKB, (DMLAAAJAFLL.CPBCCELOMJJ == 0f) ? 1 : 0);
		LBKILJOAJBJ.LHLNOGLOMJO(INKMBEIBJHN, (DMLAAAJAFLL.CPBCCELOMJJ == 0f) ? 1 : 0);
		GCLAMIDCKEG.color = DCLHIBHKHKB.color;
		LBKILJOAJBJ.JBKADKGOBEP(PGNJGOFEKHH, CACFOENHGOB, DMLAAAJAFLL);
	}

	public KBCDEIPJDJJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private static float OIKKCBJGPPP(float JOCLPKEJGPM, float HIDMHKCBMGC)
	{
		if (!(HIDMHKCBMGC <= 0f))
		{
			return Mathf.Clamp01(JOCLPKEJGPM / HIDMHKCBMGC);
		}
		return 0f;
	}
}
