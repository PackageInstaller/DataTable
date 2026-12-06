using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GPDEBDJPBAK
{
	[CompilerGenerated]
	private sealed class BEGKCCOIKEG
	{
		public Action callback;

		internal void IONALCKIEOG(GameObject o)
		{
			callback?.Invoke();
		}

		public BEGKCCOIKEG()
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

	private GGCJNLGIJMO NEEBPPIPBBP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform GNJMGPEPKGP;

	private Text MDPHBEDHNFI;

	private Image EFEGNMHMMLE;

	private Animator KNLOEPNJDIK;

	private GFButton FFMKONOGMHJ;

	private RectTransform LMKLFHINLBG;

	private RectTransform NFMKOPCEOEN;

	private RectTransform MKLLFHOCHEB;

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GNJMGPEPKGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NowProgress");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		LMKLFHINLBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NowProgressHunt");
		NFMKOPCEOEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NowProgressEnd");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
	}

	public void LIGEKHLIBHL(bool JGOFOKFGDKI)
	{
		FFMKONOGMHJ.interactable = !JGOFOKFGDKI;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OOBMAFNFHCM()
	{
		KNLOEPNJDIK.SetBool("Bool", DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= NEEBPPIPBBP.ACFFDNHHDGH);
		bool flag = NEEBPPIPBBP.IHCHOJFOAAJ == Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK()?.IHCHOJFOAAJ;
		bool flag2 = NEEBPPIPBBP.BJIPADJCAAE == 4;
		bool flag3 = NEEBPPIPBBP.BJIPADJCAAE == 5;
		GNJMGPEPKGP.KJKHOEOBEPE(flag && !flag2 && !flag3);
		LMKLFHINLBG.KJKHOEOBEPE(flag & flag2);
		NFMKOPCEOEN.KJKHOEOBEPE(flag & flag3);
	}

	public GGCJNLGIJMO GHMPEKMPECH()
	{
		return NEEBPPIPBBP;
	}

	public void PKBKGFGNFBL(GGCJNLGIJMO DMLAAAJAFLL, bool JNDKFFBEPID, Action JJKNCOLEFOO)
	{
		BEGKCCOIKEG CS_0024_003C_003E8__locals2 = new BEGKCCOIKEG();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		NEEBPPIPBBP = DMLAAAJAFLL;
		MDPHBEDHNFI.text = NEEBPPIPBBP.OFMPDOCELNF.EFBNCCHMFCE;
		EFEGNMHMMLE.sprite = APCFNMEIDEM.GNJPECGNGKP(NEEBPPIPBBP.HJANMMINPGN);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
		MKLLFHOCHEB.KJKHOEOBEPE(JNDKFFBEPID);
		OOBMAFNFHCM();
	}

	public GPDEBDJPBAK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
		LIGEKHLIBHL(JGOFOKFGDKI: false);
	}
}
