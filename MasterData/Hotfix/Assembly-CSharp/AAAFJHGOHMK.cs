using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AAAFJHGOHMK
{
	[CompilerGenerated]
	private sealed class DJMDPGAKDKF
	{
		public Action<AAAFJHGOHMK> callBack;

		public AAAFJHGOHMK _003C_003E4__this;

		internal void IONALCKIEOG(GameObject go)
		{
			callBack?.Invoke(_003C_003E4__this);
		}

		public DJMDPGAKDKF()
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

	private static readonly int HPFJHMHEOMB = Animator.StringToHash("Bool");

	public int OIICIOBFDIN;

	public uint CIELNHAOMNP;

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

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(int KAJCKBJBJPD, uint FAMHNPEIEFP, Action<AAAFJHGOHMK> LBMGENDDBAI)
	{
		DJMDPGAKDKF CS_0024_003C_003E8__locals4 = new DJMDPGAKDKF();
		CS_0024_003C_003E8__locals4.callBack = LBMGENDDBAI;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		switch (KAJCKBJBJPD)
		{
		case 1:
		{
			LFAMKCIBPJF dataById2 = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(FAMHNPEIEFP);
			if (dataById2 != null)
			{
				DCLHIBHKHKB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			}
			List<CCACJCMPLPE> list2 = Singleton<CDKEAIBCBLG>.Instance.GBEJJHCGDCB(FAMHNPEIEFP);
			FFMKONOGMHJ.enabled = list2.Count > 0;
			JHDCMNKNMNF.EJIOKCJNFOL(list2.Count > 0);
			DLKGNKNFGEA.EJIOKCJNFOL(list2.Count == 0);
			ALECGJNLLNK.text = list2.Count.ToString();
			break;
		}
		case 2:
		{
			HJEALBJGIIN dataById = LKPKEOCIFAI.IHHCANLBKJC.GetDataById(FAMHNPEIEFP);
			if (dataById != null)
			{
				DCLHIBHKHKB.text = dataById.DPFGPFKGCJO.EFBNCCHMFCE;
			}
			List<GFPDJEOLCMC> list = Singleton<CDKEAIBCBLG>.Instance.JKOBLLPIHGN(FAMHNPEIEFP);
			FFMKONOGMHJ.enabled = list.Count > 0;
			JHDCMNKNMNF.EJIOKCJNFOL(list.Count > 0);
			DLKGNKNFGEA.EJIOKCJNFOL(list.Count == 0);
			ALECGJNLLNK.text = list.Count.ToString();
			break;
		}
		}
		OIICIOBFDIN = KAJCKBJBJPD;
		CIELNHAOMNP = FAMHNPEIEFP;
		Transform parent = GCLAMIDCKEG.transform.parent;
		if ((object)parent != null)
		{
			parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.callBack?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}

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

	public AAAFJHGOHMK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		KNLOEPNJDIK.SetBool(HPFJHMHEOMB, !AEGBDPPNNHC);
		EBPOFLJGDIC.PKIGGPEMOPA(FFMKONOGMHJ.transform, AEGBDPPNNHC ? 710079 : 710078);
	}
}
