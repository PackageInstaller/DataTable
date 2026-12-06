using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CFDAELKBPEF
{
	[CompilerGenerated]
	private sealed class LPNIHJOFDNF
	{
		public Action<CFDAELKBPEF, IJKOKPEGAGH.AJHFGBHEEPJ> onClickRemouldChipItem;

		public CFDAELKBPEF _003C_003E4__this;

		public IJKOKPEGAGH.AJHFGBHEEPJ data;

		public LPNIHJOFDNF()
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

		internal void HGNGEEODBOF(GameObject go)
		{
			onClickRemouldChipItem?.Invoke(_003C_003E4__this, data);
		}
	}

	public uint LPONIGMCBGN;

	private static readonly int HPFJHMHEOMB = Animator.StringToHash("Bool");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private Image GCLAMIDCKEG;

	private CanvasGroup BIPFDECDPAJ;

	private Animator KNLOEPNJDIK;

	private RectTransform JHDCMNKNMNF;

	private RectTransform DLKGNKNFGEA;

	public void PBGKCMLIODG(IJKOKPEGAGH.AJHFGBHEEPJ DMLAAAJAFLL, Action<CFDAELKBPEF, IJKOKPEGAGH.AJHFGBHEEPJ> HIOGOPEBNAC)
	{
		LPNIHJOFDNF CS_0024_003C_003E8__locals13 = new LPNIHJOFDNF();
		CS_0024_003C_003E8__locals13.onClickRemouldChipItem = HIOGOPEBNAC;
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.data = DMLAAAJAFLL;
		LPONIGMCBGN = CS_0024_003C_003E8__locals13.data.LPONIGMCBGN;
		NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(CS_0024_003C_003E8__locals13.data.LPONIGMCBGN);
		DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.LHADNHFKEGP(dataById.HJANMMINPGN + "_W"));
		ALECGJNLLNK.text = CS_0024_003C_003E8__locals13.data.KDJDMBKPEJE.ToString();
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals13.onClickRemouldChipItem?.Invoke(CS_0024_003C_003E8__locals13._003C_003E4__this, CS_0024_003C_003E8__locals13.data);
		};
		FFMKONOGMHJ.enabled = CS_0024_003C_003E8__locals13.data.KDJDMBKPEJE > 0;
		JHDCMNKNMNF.KJKHOEOBEPE(CS_0024_003C_003E8__locals13.data.KDJDMBKPEJE > 0);
		DLKGNKNFGEA.KJKHOEOBEPE(CS_0024_003C_003E8__locals13.data.KDJDMBKPEJE == 0);
		OCJHPGDFPFE(CS_0024_003C_003E8__locals13.data.MOMJPJODJGC);
	}

	public CFDAELKBPEF(Transform IIHMKDNGOAA)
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

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		BIPFDECDPAJ = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_RepositoryUnlockRemouldChipItem");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		JHDCMNKNMNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_State");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
	}

	public void MHEEICBDOEE()
	{
	}
}
