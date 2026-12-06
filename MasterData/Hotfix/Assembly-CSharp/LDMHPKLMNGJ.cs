using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LDMHPKLMNGJ
{
	[CompilerGenerated]
	private sealed class DHNPKPIMDBM
	{
		public Action<LDMHPKLMNGJ> onClickGroupType;

		public LDMHPKLMNGJ _003C_003E4__this;

		internal void IONALCKIEOG(GameObject go)
		{
			onClickGroupType?.Invoke(_003C_003E4__this);
		}

		public DHNPKPIMDBM()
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

	public int JFDBEBMJNEE;

	public IOFINNGBLAP DMLAAAJAFLL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image DLABECIBKKA;

	private Animator EOBHELMIIEL;

	private GFButton BHMBNPHKLKN;

	private RectTransform HDNOCBKKKCH;

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<Image>("mTrans_Icon");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public LDMHPKLMNGJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(IOFINNGBLAP DMLAAAJAFLL, Action<LDMHPKLMNGJ> OEJBMABIHFD, int JFDBEBMJNEE)
	{
		DHNPKPIMDBM CS_0024_003C_003E8__locals4 = new DHNPKPIMDBM();
		CS_0024_003C_003E8__locals4.onClickGroupType = OEJBMABIHFD;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		DLABECIBKKA.sprite = APCFNMEIDEM.HGJMPLEJCPI(DMLAAAJAFLL.DLCFPCGIAJA);
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		if (DMLAAAJAFLL.LAFAKKGLMGN == 0)
		{
			UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, string.Format("{0}/{1}", "FurnitureStoreRoot/Outfit", DMLAAAJAFLL.CJNMMFEDMHE));
		}
		else
		{
			UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, string.Format("{0}/{1}/{2}", "FurnitureStoreRoot/Outfit", DMLAAAJAFLL.CJNMMFEDMHE, DMLAAAJAFLL.MOCPBJJIDNB));
		}
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickGroupType?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GHFBIPNAGJM(bool LHAKAMMMCHM)
	{
		BHMBNPHKLKN.interactable = LHAKAMMMCHM;
	}
}
