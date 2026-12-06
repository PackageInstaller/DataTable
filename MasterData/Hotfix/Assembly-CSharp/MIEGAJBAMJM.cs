using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MIEGAJBAMJM
{
	[CompilerGenerated]
	private sealed class ENOECMDOEBB
	{
		public Action<MIEGAJBAMJM> callBack;

		public MIEGAJBAMJM _003C_003E4__this;

		internal void IONALCKIEOG(GameObject go)
		{
			if (callBack != null)
			{
				callBack.OIGDDKFNLFK(_003C_003E4__this);
			}
		}

		public ENOECMDOEBB()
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

	public uint CHHCILOJGKF;

	public int LEBLNKIAIOG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Image CKGMOEGALKN;

	private Animator ECGHONOLNHH;

	private AnimationKeyFrameEvent NLNBABOHAEC;

	private CanvasGroup PAFEGIPLCBN;

	private RectTransform NJONEGKHIBC;

	private RectTransform DHFBODKIKHC;

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint MCIINMAPGGK, Action<MIEGAJBAMJM> LBMGENDDBAI = null)
	{
		ENOECMDOEBB CS_0024_003C_003E8__locals5 = new ENOECMDOEBB();
		CS_0024_003C_003E8__locals5.callBack = LBMGENDDBAI;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		LEBLNKIAIOG = JFDBEBMJNEE;
		CHHCILOJGKF = MCIINMAPGGK;
		PLLDEKBIMMH dataById = LKPKEOCIFAI.DNLIBCMOBHI.GetDataById(CHHCILOJGKF);
		HCPMEFFIMNA dataById2 = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(dataById.AIGDKNCFJMJ[0]);
		CKGMOEGALKN.sprite = APCFNMEIDEM.IIJIOGDLGDF(dataById2.GPCAEFFCAME);
		bool flag = Singleton<HNODGCDADKL>.Instance.FFNMEONPMHE(CHHCILOJGKF);
		bool flag2 = Singleton<HNODGCDADKL>.Instance.AGEHAEGLIKC(CHHCILOJGKF, out var _);
		DHFBODKIKHC.KJKHOEOBEPE(!flag && !flag2);
		FPJAMOLLBHO();
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals5.callBack != null)
			{
				CS_0024_003C_003E8__locals5.callBack.OIGDDKFNLFK(CS_0024_003C_003E8__locals5._003C_003E4__this);
			}
		});
		AGHHMENBCAK(IDJOLHPECMD: true);
	}

	public void DFIDBCJBPLO(bool IDJOLHPECMD)
	{
		FFMKONOGMHJ.interactable = !IDJOLHPECMD;
	}

	public void FPJAMOLLBHO()
	{
		bool jLDANEKNAAH = Singleton<HNODGCDADKL>.Instance.BJDNBECLFDJ(CHHCILOJGKF);
		NJONEGKHIBC.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OOBMAFNFHCM()
	{
		bool flag = Singleton<HNODGCDADKL>.Instance.FFNMEONPMHE(CHHCILOJGKF);
		bool flag2 = Singleton<HNODGCDADKL>.Instance.AGEHAEGLIKC(CHHCILOJGKF, out var _);
		DHFBODKIKHC.KJKHOEOBEPE(!flag && !flag2);
		FPJAMOLLBHO();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		CKGMOEGALKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Icon");
		ECGHONOLNHH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Root");
		NLNBABOHAEC = EBPOFLJGDIC.GMBACJEEACH<AnimationKeyFrameEvent>("mAKE_Root");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		NJONEGKHIBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLight");
		DHFBODKIKHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpForbid");
	}

	public void MHEEICBDOEE()
	{
		FFMKONOGMHJ.HNHNMLLJGOI(null);
	}

	public MIEGAJBAMJM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
