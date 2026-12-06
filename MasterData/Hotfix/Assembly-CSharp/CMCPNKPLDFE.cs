using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CMCPNKPLDFE
{
	[CompilerGenerated]
	private sealed class NFBEGMIMBJM
	{
		public MCLOGLIHKEN record;

		internal bool IONALCKIEOG(MPHIDDEJKGE rule)
		{
			return rule.DDNHJMHGBNL == record.OJFCKKAHFIA;
		}

		public NFBEGMIMBJM()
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
	private PHOLGLFPJLJ IGFACIHNPMN__BackingField;

	private Action<CMCPNKPLDFE> BBOLIGLOAOC;

	private readonly Sprite HMDPMCBBMCF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	private Text DCLHIBHKHKB;

	private Text JAEEMNNEDDN;

	private RectTransform BNPNOFIMOKK;

	private Image GBMGGMDNHDK;

	private RectTransform JEKNLFAJNHM;

	private RectTransform HDNOCBKKKCH;

	public PHOLGLFPJLJ MDOEPDEILIN
	{
		[CompilerGenerated]
		get
		{
			return IGFACIHNPMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGFACIHNPMN__BackingField = value;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void MDEOPLJMOLO(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JAEEMNNEDDN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MapName");
		BNPNOFIMOKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MaxLvIcon");
		GBMGGMDNHDK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MaxLvIcon");
		JEKNLFAJNHM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MissingSupplies");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void PKBKGFGNFBL(PHOLGLFPJLJ DMLAAAJAFLL, Action<CMCPNKPLDFE> JJKNCOLEFOO)
	{
		NFBEGMIMBJM CS_0024_003C_003E8__locals6 = new NFBEGMIMBJM();
		MDOEPDEILIN = DMLAAAJAFLL;
		BBOLIGLOAOC = JJKNCOLEFOO;
		HADMJIALLOH hADMJIALLOH = ((DMLAAAJAFLL == null) ? null : LKPKEOCIFAI.KJPEADEJLAH.GetDataById(DMLAAAJAFLL.BJJDGJBHGNC));
		HLFHJEOKGDE hLFHJEOKGDE = ((DMLAAAJAFLL == null) ? null : LKPKEOCIFAI.DJINGMJOLJH.GetDataById(DMLAAAJAFLL.GICFPAGICGE));
		DCLHIBHKHKB.text = hADMJIALLOH?.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty;
		JAEEMNNEDDN.text = hLFHJEOKGDE?.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty;
		CS_0024_003C_003E8__locals6.record = ((DMLAAAJAFLL == null) ? null : Singleton<MHJIIPMGNOD>.Instance.LFDCPPBAELM(DMLAAAJAFLL.PLICOCCGIGE));
		MPHIDDEJKGE mPHIDDEJKGE = null;
		if (CS_0024_003C_003E8__locals6.record != null && CS_0024_003C_003E8__locals6.record.OJFCKKAHFIA != 0)
		{
			mPHIDDEJKGE = Singleton<MHJIIPMGNOD>.Instance.KNHKOEKDCBI().Find((MPHIDDEJKGE rule) => rule.DDNHJMHGBNL == CS_0024_003C_003E8__locals6.record.OJFCKKAHFIA);
		}
		bool jLDANEKNAAH = CS_0024_003C_003E8__locals6.record != null && CS_0024_003C_003E8__locals6.record.OJFCKKAHFIA != 0;
		BNPNOFIMOKK.KJKHOEOBEPE(jLDANEKNAAH);
		GBMGGMDNHDK.sprite = HMDPMCBBMCF;
		if (mPHIDDEJKGE != null && !string.IsNullOrEmpty(mPHIDDEJKGE.GPCAEFFCAME))
		{
			Sprite sprite = APCFNMEIDEM.CJNGONEAOEM("End", mPHIDDEJKGE.GPCAEFFCAME);
			if (sprite != null)
			{
				GBMGGMDNHDK.sprite = sprite;
			}
		}
		JEKNLFAJNHM.KJKHOEOBEPE(DMLAAAJAFLL != null && Singleton<MHJIIPMGNOD>.Instance.FKNIONPPBME(DMLAAAJAFLL.GICFPAGICGE));
		HDNOCBKKKCH.KJKHOEOBEPE(DMLAAAJAFLL != null && Singleton<MHJIIPMGNOD>.Instance.GOMGLAECLGF(DMLAAAJAFLL.OPDLOFANENP));
	}

	public void MHEEICBDOEE()
	{
		MDOEPDEILIN = null;
		BBOLIGLOAOC = null;
	}

	public CMCPNKPLDFE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HMDPMCBBMCF = GBMGGMDNHDK.sprite;
		BHMBNPHKLKN.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
		JEKNLFAJNHM.KJKHOEOBEPE(JLDANEKNAAH: false);
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void NKKEJDKGIKJ(bool AEGBDPPNNHC)
	{
		BHMBNPHKLKN.interactable = !AEGBDPPNNHC;
	}
}
