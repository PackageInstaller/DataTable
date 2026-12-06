using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBOPJKKBMED
{
	[CompilerGenerated]
	private sealed class EJAGJINLAMN
	{
		public DBOPJKKBMED _003C_003E4__this;

		public Animation animation;

		public Action onCompleted;

		internal void HBDOHBAOFON(object _)
		{
			if (_003C_003E4__this.IFAIPOENGLF && (!(animation != null) || !animation.isActiveAndEnabled || !animation.isPlaying))
			{
				_003C_003E4__this.FJEBIHJCAPD();
				onCompleted?.Invoke();
			}
		}

		public EJAGJINLAMN()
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

	private const string PKDDGCGLDEL = "Bool";

	private JKEOKCKGDEF PEBDKPJFDOK;

	private AJKNCHEJGEA HMHADDOKBGD;

	private bool IFAIPOENGLF;

	private bool HJCLKCHBFLL;

	private bool KGHNJHLPGCO;

	private bool NEHMJIABHFN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform LPNDPAHDMDI;

	private RectTransform GKDDENBLEGI;

	private Animator NCJPDDDKGLJ;

	private Animator LDNCHNJFMJG;

	private Animator HHKPNGOKFPA;

	private ScrollListChild KAJIADBBMCL;

	private Text KCBFFLEKCKA;

	private Text MKMMDCJMNCA;

	public DBOPJKKBMED(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void KDEBDICFKIE(Action HNLPNIFPNNG)
	{
		EJAGJINLAMN CS_0024_003C_003E8__locals17 = new EJAGJINLAMN();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.onCompleted = HNLPNIFPNNG;
		FJEBIHJCAPD();
		CGBMGEDJEOK.GIHGGCIHBLK(9705018);
		LPNDPAHDMDI.KJKHOEOBEPE(JLDANEKNAAH: false);
		GKDDENBLEGI.KJKHOEOBEPE(JLDANEKNAAH: true);
		CS_0024_003C_003E8__locals17.animation = ((GKDDENBLEGI != null) ? GKDDENBLEGI.GetComponent<Animation>() : null);
		if (CS_0024_003C_003E8__locals17.animation == null || CS_0024_003C_003E8__locals17.animation.clip == null || CS_0024_003C_003E8__locals17.animation.clip.length <= 0f)
		{
			CS_0024_003C_003E8__locals17.onCompleted?.Invoke();
			return;
		}
		CS_0024_003C_003E8__locals17.animation.Stop();
		CS_0024_003C_003E8__locals17.animation.Rewind();
		if (!CS_0024_003C_003E8__locals17.animation.Play())
		{
			CS_0024_003C_003E8__locals17.onCompleted?.Invoke();
			return;
		}
		IFAIPOENGLF = true;
		HMHADDOKBGD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0f, (object _) =>
		{
			if (CS_0024_003C_003E8__locals17._003C_003E4__this.IFAIPOENGLF && (!(CS_0024_003C_003E8__locals17.animation != null) || !CS_0024_003C_003E8__locals17.animation.isActiveAndEnabled || !CS_0024_003C_003E8__locals17.animation.isPlaying))
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.FJEBIHJCAPD();
				CS_0024_003C_003E8__locals17.onCompleted?.Invoke();
			}
		}, null, -1);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK?.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		FJEBIHJCAPD();
		PEBDKPJFDOK = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LPNDPAHDMDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NoComplete");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		NCJPDDDKGLJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_TargetGrid");
		LDNCHNJFMJG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_TargetWeight");
		HHKPNGOKFPA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_FitWeight");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		KCBFFLEKCKA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TargetWeight");
		MKMMDCJMNCA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrentWeight");
	}

	private static string NBINNALDCNN(float DOKALDJOPDF)
	{
		return JKEOKCKGDEF.EPJOMFBOBCJ(DOKALDJOPDF).ToString("0.0", CultureInfo.InvariantCulture);
	}

	public void OKKCCPOEPCF(JKEOKCKGDEF EGDBNFCGDDA)
	{
		FJEBIHJCAPD();
		PEBDKPJFDOK = EGDBNFCGDDA;
		if (KCBFFLEKCKA != null)
		{
			KCBFFLEKCKA.text = ((EGDBNFCGDDA == null) ? "0.0 - 0.0" : (NBINNALDCNN(EGDBNFCGDDA.KLJGGGHONNB) + " - " + NBINNALDCNN(EGDBNFCGDDA.HNJJNHGKNFI)));
		}
		LPPAJJGAGKC(null);
	}

	public void LPPAJJGAGKC(MLJMBAEDINK MJCKAFAFJCH)
	{
		bool flag = MJCKAFAFJCH != null && MJCKAFAFJCH.LMCDLMLGMNE > 0 && MJCKAFAFJCH.NNDHJNFGJMG >= MJCKAFAFJCH.LMCDLMLGMNE;
		float dOKALDJOPDF = MJCKAFAFJCH?.AKNLJJCPCKP ?? 0f;
		bool flag2 = MJCKAFAFJCH != null && PEBDKPJFDOK != null && PEBDKPJFDOK.EOLLBGCNKEK(dOKALDJOPDF);
		bool flag3 = MJCKAFAFJCH?.JJOMGDBIABB ?? false;
		if (HJCLKCHBFLL && MJCKAFAFJCH != null)
		{
			if (flag && !KGHNJHLPGCO)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(9705017);
			}
			if (flag2 && !NEHMJIABHFN)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(9705017);
			}
		}
		HJCLKCHBFLL = MJCKAFAFJCH != null;
		KGHNJHLPGCO = flag;
		NEHMJIABHFN = flag2;
		NCJPDDDKGLJ?.SetBool("Bool", flag);
		LDNCHNJFMJG?.SetBool("Bool", flag2);
		HHKPNGOKFPA?.SetBool("Bool", flag2);
		LPNDPAHDMDI.KJKHOEOBEPE(!flag3);
		GKDDENBLEGI.KJKHOEOBEPE(flag3);
		if (MKMMDCJMNCA != null)
		{
			MKMMDCJMNCA.text = NBINNALDCNN(dOKALDJOPDF);
		}
	}

	internal OLGDMJNMKHL BCOAFJELMEE()
	{
		return new OLGDMJNMKHL(IIOABMACGMK, KAJIADBBMCL, IIOABMACGMK as RectTransform, PBHPHDAAODH: false);
	}

	public void FJEBIHJCAPD()
	{
		IFAIPOENGLF = false;
		if (HMHADDOKBGD != null)
		{
			Singleton<GIFAMAJJIJH>.Instance.LACFIFENPBK(HMHADDOKBGD);
			HMHADDOKBGD = null;
		}
	}
}
