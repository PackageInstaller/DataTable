using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IIDJOMEMKEK
{
	[CompilerGenerated]
	private sealed class ANAPHLGCHHP
	{
		public Action<IIDJOMEMKEK> onClickRemouldChipItem;

		public IIDJOMEMKEK _003C_003E4__this;

		public ANAPHLGCHHP()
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

		internal void EAFJPIAHAFA(GameObject go)
		{
			onClickRemouldChipItem(_003C_003E4__this);
		}
	}

	public NJEACMNLNFB GHAOPBBLLGE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private Image GCLAMIDCKEG;

	private RectTransform IJOMEACFEBG;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		IJOMEACFEBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconWarn");
	}

	public void ENBFKGJJBFM(uint NLICOIEBJDC, int CCFNJIAIHMB, Action<IIDJOMEMKEK> HIOGOPEBNAC)
	{
		ANAPHLGCHHP CS_0024_003C_003E8__locals4 = new ANAPHLGCHHP();
		CS_0024_003C_003E8__locals4.onClickRemouldChipItem = HIOGOPEBNAC;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		ALECGJNLLNK.text = CCFNJIAIHMB.ToString();
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickRemouldChipItem(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
		GHAOPBBLLGE = LKPKEOCIFAI.POFLOCECNIK.GetDataById(NLICOIEBJDC);
		DCLHIBHKHKB.text = GHAOPBBLLGE.MOLMKCBPIAH.EFBNCCHMFCE;
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.LHADNHFKEGP(GHAOPBBLLGE.HJANMMINPGN + "_W"));
	}

	public void MHEEICBDOEE()
	{
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		FFMKONOGMHJ.interactable = !JGOFOKFGDKI;
	}

	public IIDJOMEMKEK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
