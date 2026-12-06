using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DMGLNDIBAIL
{
	[CompilerGenerated]
	private sealed class PKFMCAJAAAP
	{
		public Action<DMGLNDIBAIL> mOnClick;

		public DMGLNDIBAIL _003C_003E4__this;

		public PKFMCAJAAAP()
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

		internal void MCJOMMMFCEP(GameObject go)
		{
			mOnClick?.Invoke(_003C_003E4__this);
		}
	}

	[CompilerGenerated]
	private sealed class PCDPEDHOJCB
	{
		public Action<DMGLNDIBAIL> mOnClick;

		public DMGLNDIBAIL _003C_003E4__this;

		internal void LNLNJLDEOMF(GameObject go)
		{
			mOnClick?.Invoke(_003C_003E4__this);
		}

		public PCDPEDHOJCB()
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

	public LDLDDKKCPLH DMLAAAJAFLL;

	public CICEIHNEBKK LBKFJFPKLDN;

	public int JFDBEBMJNEE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private Image GBPKIOJKBPO;

	private RectTransform BPHOHGJFFDP;

	private Text HOCBFALEKIO;

	private RectTransform KPLMBLGFGHB;

	private Text MCKDIJJNMLD;

	private Component CAGNEEPNOLB;

	private Component BLMABJNOCHH;

	private RectTransform KCLJHJBGHGG;

	private Text DCLHIBHKHKB;

	private RectTransform ENMINDNPMPG;

	private Image GCLAMIDCKEG;

	private Image GNFGNIFLLDD;

	private RectTransform NDKDJMEBOGA;

	private RectTransform KGNABCECLOI;

	public void OKBNLFJFDDA(LDLDDKKCPLH JPCDKDEOKMG, int COACHGFPJNP, Action<DMGLNDIBAIL> ADMKKKHHHOK)
	{
		JOLEKIEIKNO(JPCDKDEOKMG, COACHGFPJNP, ADMKKKHHHOK);
		GBPKIOJKBPO.sprite = APCFNMEIDEM.KMHEEKBOPPO(LBKFJFPKLDN.PPNEEBPKPLD);
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(JPCDKDEOKMG.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		DCLHIBHKHKB.text = oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE;
		string jOKMLKMJMFD = DIMDDAKHCEB.OHHNIAJNPKG(LBKFJFPKLDN.EJAINCBCOHJ);
		UIRedPointWatcher.FNHOIPPPNIL(NDKDJMEBOGA, jOKMLKMJMFD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		KPLMBLGFGHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Discount");
		MCKDIJJNMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount");
		CAGNEEPNOLB = EBPOFLJGDIC.GMBACJEEACH<Component>("mImg_HintCard");
		BLMABJNOCHH = EBPOFLJGDIC.GMBACJEEACH<Component>("mImg_HintTime");
		KCLJHJBGHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSel");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ENMINDNPMPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpState");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		GNFGNIFLLDD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Color");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		KGNABCECLOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Color");
	}

	public void OJGAFBMJOON(LDLDDKKCPLH JPCDKDEOKMG, int COACHGFPJNP, Action<DMGLNDIBAIL> ADMKKKHHHOK)
	{
		PKFMCAJAAAP CS_0024_003C_003E8__locals5 = new PKFMCAJAAAP();
		CS_0024_003C_003E8__locals5.mOnClick = ADMKKKHHHOK;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (JPCDKDEOKMG.MLJBDOFEPOG.FIPMIFJAMLE == EDICJCDNKOF.LobbySuit)
		{
			OKBNLFJFDDA(JPCDKDEOKMG, COACHGFPJNP, CS_0024_003C_003E8__locals5.mOnClick);
			return;
		}
		DMLAAAJAFLL = JPCDKDEOKMG;
		JFDBEBMJNEE = COACHGFPJNP;
		LBKFJFPKLDN = null;
		string text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(109L).FCHEDIPLFHF);
		HOCBFALEKIO.text = text;
		DCLHIBHKHKB.text = DMLAAAJAFLL.LOFOELMBDBM;
		GBPKIOJKBPO.sprite = APCFNMEIDEM.KMHEEKBOPPO(JPCDKDEOKMG.MLJBDOFEPOG.HJANMMINPGN);
		GNFGNIFLLDD.color = APCFNMEIDEM.ONJGAEDNGAH(DMLAAAJAFLL.LLHOLOLDGHL);
		ENMINDNPMPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		UIRedPointWatcher.PHPOGLMNDIG(NDKDJMEBOGA);
		NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
		KGNABCECLOI.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals5.mOnClick?.Invoke(CS_0024_003C_003E8__locals5._003C_003E4__this);
		};
		string jOKMLKMJMFD = DIMDDAKHCEB.EGGFHEFNBHI(JPCDKDEOKMG.MLJBDOFEPOG.IHCHOJFOAAJ);
		UIRedPointWatcher.FNHOIPPPNIL(NDKDJMEBOGA, jOKMLKMJMFD);
	}

	public DMGLNDIBAIL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void JOLEKIEIKNO(LDLDDKKCPLH JPCDKDEOKMG, int COACHGFPJNP, Action<DMGLNDIBAIL> ADMKKKHHHOK)
	{
		PCDPEDHOJCB CS_0024_003C_003E8__locals4 = new PCDPEDHOJCB();
		CS_0024_003C_003E8__locals4.mOnClick = ADMKKKHHHOK;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		DMLAAAJAFLL = JPCDKDEOKMG;
		JFDBEBMJNEE = COACHGFPJNP;
		if (JPCDKDEOKMG != null && JPCDKDEOKMG.NDNLKANMBJF() != null)
		{
			LBKFJFPKLDN = Singleton<ELCLECKEIGP>.Instance.PMCFBPINLCN(JPCDKDEOKMG.NDNLKANMBJF().BJHIGAPDGBP);
			string text = "";
			if (LBKFJFPKLDN == null)
			{
				text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(109L).FCHEDIPLFHF);
				DCLHIBHKHKB.text = JPCDKDEOKMG.LOFOELMBDBM;
				GCLAMIDCKEG.sprite = APCFNMEIDEM.PCCIIJLMPLK(109u);
			}
			else
			{
				text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(LBKFJFPKLDN.FDDMBOMMIPI).FCHEDIPLFHF);
				DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(LBKFJFPKLDN.PDPCNIKKCKL);
				GCLAMIDCKEG.sprite = APCFNMEIDEM.PCCIIJLMPLK(LBKFJFPKLDN.FDDMBOMMIPI);
			}
			HOCBFALEKIO.text = text;
			GBPKIOJKBPO.sprite = APCFNMEIDEM.KMHEEKBOPPO(JPCDKDEOKMG.NDNLKANMBJF().HJANMMINPGN);
			GNFGNIFLLDD.color = APCFNMEIDEM.ONJGAEDNGAH(DMLAAAJAFLL.LLHOLOLDGHL);
			ENMINDNPMPG.KJKHOEOBEPE(JLDANEKNAAH: false);
			UIRedPointWatcher.PHPOGLMNDIG(NDKDJMEBOGA);
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			bool jLDANEKNAAH = Singleton<ELCLECKEIGP>.Instance.LEGMKGBFFJE(JPCDKDEOKMG.NDNLKANMBJF());
			KGNABCECLOI.KJKHOEOBEPE(jLDANEKNAAH);
			MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals4.mOnClick?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
			};
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MLOGMAKDOEA(bool BBIDFCCAKMM)
	{
		FFMKONOGMHJ.interactable = !BBIDFCCAKMM;
	}
}
