using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CLBCNBIOMEG
{
	[CompilerGenerated]
	private sealed class FBGLLIEEDLE
	{
		public OFAPENHNKFF parent;

		public CLBCNBIOMEG _003C_003E4__this;

		public Action<string> _003C_003E9__2;

		public FBGLLIEEDLE()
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

		internal void BKCCEEPOPLL(GameObject o)
		{
			parent.EIPOHMEKCGC(_003C_003E4__this.FFEKBIMOLKK);
			parent.MCIEBGCODHC.OJGBGBJAKBO(DOPNDNCHIAB: false);
		}

		internal void JEPFEANFKMA(string name)
		{
			Singleton<CHBCOICEBKF>.Instance.OPIGOJIPLLJ((uint)_003C_003E4__this.FFEKBIMOLKK, name);
		}

		internal void HOEFKHLNKJP(GameObject o)
		{
			ALFOOBAFOFO gBHGCBDFLID = Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI(_003C_003E4__this.FFEKBIMOLKK);
			IIHFPFHDLIN lCHDHKPOFMB = new IIHFPFHDLIN
			{
				ELFGOJGEBLJ = LKPKEOCIFAI.NFHGNKKDPII.HDLLEJHKMPC,
				HPNJLGMHKAB = (string name) =>
				{
					Singleton<CHBCOICEBKF>.Instance.OPIGOJIPLLJ((uint)_003C_003E4__this.FFEKBIMOLKK, name);
				},
				FPPBIBCLBAP = gBHGCBDFLID.NFOHNMBCPAM(),
				KAJFPHKNEKM = HOMJKCMHFCE.OEFJKLGKDEC(620002),
				LOHCILLPBHG = false,
				JAFNBAJNEPD = false
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderNameModifyDialogV2, lCHDHKPOFMB);
		}
	}

	private OFAPENHNKFF FCCAIMEGIKH;

	private int FFEKBIMOLKK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CIKOHKIDGHI;

	private Animator LIMHNAMBNFB;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private RectTransform DLABECIBKKA;

	private GFButton JKNPJGMDFCJ;

	public void MHEEICBDOEE()
	{
	}

	public void OHFJMCBNFPN(int IHCHOJFOAAJ, bool GFDABLKFBKG)
	{
		ALFOOBAFOFO gBHGCBDFLID = Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI(IHCHOJFOAAJ);
		FFEKBIMOLKK = IHCHOJFOAAJ;
		DCLHIBHKHKB.text = gBHGCBDFLID.NFOHNMBCPAM();
		ALECGJNLLNK.text = "0" + IHCHOJFOAAJ;
		CIKOHKIDGHI.interactable = !GFDABLKFBKG;
		JKNPJGMDFCJ.KJKHOEOBEPE(GFDABLKFBKG);
		uint num = gBHGCBDFLID.EPHBNLKMEBI();
		LIMHNAMBNFB.SetBool("Empty", num == 0);
		DLABECIBKKA.KJKHOEOBEPE(IHCHOJFOAAJ == Singleton<CHBCOICEBKF>.Instance.LKMOLMMJKFB);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CIKOHKIDGHI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrSupportMain");
		LIMHNAMBNFB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChrSupportMain");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		JKNPJGMDFCJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Remark");
	}

	public CLBCNBIOMEG(Transform IIHMKDNGOAA, OFAPENHNKFF NMMILDIJDLE)
	{
		FBGLLIEEDLE CS_0024_003C_003E8__locals8 = new FBGLLIEEDLE();
		CS_0024_003C_003E8__locals8.parent = NMMILDIJDLE;
		base._002Ector();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CABFAEFNFJI(IIHMKDNGOAA);
		FCCAIMEGIKH = CS_0024_003C_003E8__locals8.parent;
		MHCKECCEIAH.DCCGIKDBLPO(CIKOHKIDGHI).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals8.parent.EIPOHMEKCGC(CS_0024_003C_003E8__locals8._003C_003E4__this.FFEKBIMOLKK);
			CS_0024_003C_003E8__locals8.parent.MCIEBGCODHC.OJGBGBJAKBO(DOPNDNCHIAB: false);
		};
		MHCKECCEIAH.DCCGIKDBLPO(JKNPJGMDFCJ).onClick = (GameObject o) =>
		{
			ALFOOBAFOFO gBHGCBDFLID = Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI(CS_0024_003C_003E8__locals8._003C_003E4__this.FFEKBIMOLKK);
			IIHFPFHDLIN lCHDHKPOFMB = new IIHFPFHDLIN
			{
				ELFGOJGEBLJ = LKPKEOCIFAI.NFHGNKKDPII.HDLLEJHKMPC,
				HPNJLGMHKAB = (string name) =>
				{
					Singleton<CHBCOICEBKF>.Instance.OPIGOJIPLLJ((uint)CS_0024_003C_003E8__locals8._003C_003E4__this.FFEKBIMOLKK, name);
				},
				FPPBIBCLBAP = gBHGCBDFLID.NFOHNMBCPAM(),
				KAJFPHKNEKM = HOMJKCMHFCE.OEFJKLGKDEC(620002),
				LOHCILLPBHG = false,
				JAFNBAJNEPD = false
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderNameModifyDialogV2, lCHDHKPOFMB);
		};
	}
}
