using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LPIPHEACCNA
{
	[CompilerGenerated]
	private sealed class MLMPHKIGPCE
	{
		public Action<LPIPHEACCNA> onClickWeaponPartsItem;

		public LPIPHEACCNA _003C_003E4__this;

		public MLMPHKIGPCE()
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

		internal void NHNBPBDCBCM(GameObject go)
		{
			onClickWeaponPartsItem(_003C_003E4__this);
		}
	}

	private MNBCNOONEKO MCMNDDJLJKE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private Image GCLAMIDCKEG;

	private RectTransform IJOMEACFEBG;

	public MNBCNOONEKO PLDKNIKPHPP => MCMNDDJLJKE;

	public uint GKPBAFLMJDI => MCMNDDJLJKE.IHCHOJFOAAJ;

	public LPIPHEACCNA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void IFJOJDKCDHK(MNBCNOONEKO BPOEJJDOANE, int CCFNJIAIHMB, Action<LPIPHEACCNA> ONJIAGCPLIM)
	{
		MLMPHKIGPCE CS_0024_003C_003E8__locals4 = new MLMPHKIGPCE();
		CS_0024_003C_003E8__locals4.onClickWeaponPartsItem = ONJIAGCPLIM;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (BPOEJJDOANE != null && BPOEJJDOANE.IHCHOJFOAAJ != 0)
		{
			MCMNDDJLJKE = BPOEJJDOANE;
			DCLHIBHKHKB.text = BPOEJJDOANE.LOFOELMBDBM.EFBNCCHMFCE;
			GCLAMIDCKEG.sprite = APCFNMEIDEM.FBMOGCADFJD(BPOEJJDOANE.HOLIGFLIEDK, LEMLBJJJKHP: false);
		}
		else
		{
			MCMNDDJLJKE = new MNBCNOONEKO();
			DGJDJNKONNH dGJDJNKONNH = Singleton<PCJKIFLOMPO>.Instance.BAMPINFEDAC;
			DCLHIBHKHKB.text = dGJDJNKONNH.LOFOELMBDBM.EFBNCCHMFCE;
			GCLAMIDCKEG.sprite = APCFNMEIDEM.FBMOGCADFJD(dGJDJNKONNH.HOLIGFLIEDK, LEMLBJJJKHP: false);
		}
		ALECGJNLLNK.text = CCFNJIAIHMB.ToString();
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickWeaponPartsItem(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
		MAIFJPCNBGP();
	}

	private void MAIFJPCNBGP()
	{
		bool jLDANEKNAAH = Singleton<PCJKIFLOMPO>.Instance.BBOBDLBKEAG(MCMNDDJLJKE.IHCHOJFOAAJ);
		IJOMEACFEBG.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		FFMKONOGMHJ.interactable = !JGOFOKFGDKI;
	}

	public void MHEEICBDOEE()
	{
	}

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
}
