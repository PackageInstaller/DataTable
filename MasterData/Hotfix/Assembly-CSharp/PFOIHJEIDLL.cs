using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PFOIHJEIDLL
{
	[CompilerGenerated]
	private sealed class KOPFOHBOGBF
	{
		public Action<PFOIHJEIDLL, KNAGGAJEDNP.EENGJJEDLEF> onClickWeaponPartsItem;

		public PFOIHJEIDLL _003C_003E4__this;

		public KNAGGAJEDNP.EENGJJEDLEF data;

		internal void NHNBPBDCBCM(GameObject go)
		{
			onClickWeaponPartsItem?.Invoke(_003C_003E4__this, data);
		}

		public KOPFOHBOGBF()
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

	public MNBCNOONEKO PLDKNIKPHPP;

	private static readonly int HPFJHMHEOMB = Animator.StringToHash("Bool");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private Image GCLAMIDCKEG;

	private CanvasGroup DFGBAKLFBFI;

	private Animator KNLOEPNJDIK;

	private RectTransform JHDCMNKNMNF;

	private RectTransform DLKGNKNFGEA;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DFGBAKLFBFI = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_RepositoryUnlockWeaponPartsItem");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		JHDCMNKNMNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_State");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
	}

	public void IFJOJDKCDHK(KNAGGAJEDNP.EENGJJEDLEF DMLAAAJAFLL, Action<PFOIHJEIDLL, KNAGGAJEDNP.EENGJJEDLEF> ONJIAGCPLIM)
	{
		KOPFOHBOGBF CS_0024_003C_003E8__locals12 = new KOPFOHBOGBF();
		CS_0024_003C_003E8__locals12.onClickWeaponPartsItem = ONJIAGCPLIM;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.data = DMLAAAJAFLL;
		PLDKNIKPHPP = CS_0024_003C_003E8__locals12.data.PLDKNIKPHPP;
		if (PLDKNIKPHPP == null || PLDKNIKPHPP.IHCHOJFOAAJ == 0)
		{
			PLDKNIKPHPP = new MNBCNOONEKO();
			DCLHIBHKHKB.text = Singleton<PCJKIFLOMPO>.Instance.BAMPINFEDAC.LOFOELMBDBM.EFBNCCHMFCE;
			GCLAMIDCKEG.sprite = APCFNMEIDEM.FBMOGCADFJD(Singleton<PCJKIFLOMPO>.Instance.BAMPINFEDAC.HOLIGFLIEDK, LEMLBJJJKHP: false);
		}
		else
		{
			DCLHIBHKHKB.text = PLDKNIKPHPP.LOFOELMBDBM.EFBNCCHMFCE;
			GCLAMIDCKEG.sprite = APCFNMEIDEM.FBMOGCADFJD(PLDKNIKPHPP.HOLIGFLIEDK, LEMLBJJJKHP: false);
		}
		ALECGJNLLNK.text = CS_0024_003C_003E8__locals12.data.KDJDMBKPEJE.ToString();
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals12.onClickWeaponPartsItem?.Invoke(CS_0024_003C_003E8__locals12._003C_003E4__this, CS_0024_003C_003E8__locals12.data);
		};
		FFMKONOGMHJ.enabled = CS_0024_003C_003E8__locals12.data.KDJDMBKPEJE > 0;
		JHDCMNKNMNF.KJKHOEOBEPE(CS_0024_003C_003E8__locals12.data.KDJDMBKPEJE > 0);
		DLKGNKNFGEA.KJKHOEOBEPE(CS_0024_003C_003E8__locals12.data.KDJDMBKPEJE == 0);
		OCJHPGDFPFE(CS_0024_003C_003E8__locals12.data.MOMJPJODJGC);
	}

	public PFOIHJEIDLL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		KNLOEPNJDIK.SetBool(HPFJHMHEOMB, !AEGBDPPNNHC);
		EBPOFLJGDIC.PKIGGPEMOPA(FFMKONOGMHJ.transform, AEGBDPPNNHC ? 710079 : 710078);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
