using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CFGFPEDFLMB
{
	[CompilerGenerated]
	private sealed class PCPFHBKCKGC
	{
		public CFGFPEDFLMB _003C_003E4__this;

		public ALPIPCJHNHH state;

		public bool isFinishing;

		public PCPFHBKCKGC()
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

		internal void CPDADNFMFMI(object o)
		{
			_003C_003E4__this.GMGBFDPMBLE(state, isFinishing);
		}
	}

	private static readonly int IGCFMDGKKEH = Animator.StringToHash("isSelect");

	private Action<CFGFPEDFLMB> DCOAMOPHAIN;

	public uint LPALHNGBKAF;

	public uint FMKFMEAFALO;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private int IKOAHPEELKB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text JDHONFBEKIM;

	private GFButton FFMKONOGMHJ;

	private ScrollListChild PNKPEMJINNA;

	private Animator KNLOEPNJDIK;

	private void HBACGGGLJHI()
	{
		FFMKONOGMHJ.ABKMCKCGHPF(LKEBJHHIOLG);
	}

	private void LKEBJHHIOLG()
	{
		DCOAMOPHAIN?.Invoke(this);
	}

	private void GMGBFDPMBLE(ALPIPCJHNHH DCNCKLOKFJM, bool LDMAHGKDBHK = false)
	{
		switch (DCNCKLOKFJM)
		{
		case ALPIPCJHNHH.Lock:
			KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, 0);
			IKOAHPEELKB = 0;
			break;
		case ALPIPCJHNHH.UnLock:
			KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, 1);
			IKOAHPEELKB = 1;
			break;
		case ALPIPCJHNHH.Finish:
			if (LDMAHGKDBHK)
			{
				if (IKOAHPEELKB != 3 && IKOAHPEELKB != 2)
				{
					KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, 3);
					IKOAHPEELKB = 3;
				}
			}
			else
			{
				KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, 2);
				IKOAHPEELKB = 2;
			}
			break;
		}
	}

	public void NHMPLNAGCBG(Dictionary<MFIBNDNAIKP, uint> ELPCHDDGFPI, uint KCNFEPHPKNN, ALPIPCJHNHH DCNCKLOKFJM, Action<CFGFPEDFLMB> NJDAGJHMCED, bool LDMAHGKDBHK = false)
	{
		PCPFHBKCKGC CS_0024_003C_003E8__locals8 = new PCPFHBKCKGC();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.state = DCNCKLOKFJM;
		CS_0024_003C_003E8__locals8.isFinishing = LDMAHGKDBHK;
		LKABKKBJFDM dataById = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(KCNFEPHPKNN);
		LPALHNGBKAF = KCNFEPHPKNN;
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		if (JDHONFBEKIM != null)
		{
			JDHONFBEKIM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(398056), dataById.JGICGAIJKKI);
		}
		PNKPEMJINNA.KJKHOEOBEPE(CS_0024_003C_003E8__locals8.state != ALPIPCJHNHH.Lock);
		PNKPEMJINNA.PNIJEOPHBEE();
		DCOAMOPHAIN = NJDAGJHMCED;
		ONMLNDAMDLL.JMJCFAAHFLG(ELPCHDDGFPI, KCNFEPHPKNN, PNKPEMJINNA, CS_0024_003C_003E8__locals8.state);
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.GMGBFDPMBLE(CS_0024_003C_003E8__locals8.state, CS_0024_003C_003E8__locals8.isFinishing);
		});
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		PNKPEMJINNA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpProfessionalList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public CFGFPEDFLMB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (FFMKONOGMHJ != null)
		{
			HBACGGGLJHI();
		}
	}

	public void DLJNLGFJHMH(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}
}
