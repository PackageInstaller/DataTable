using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PEODCEEAPHH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class AOCOGMIMGKF
	{
		public float progressLast;

		public PEODCEEAPHH _003C_003E4__this;

		public uint lastShowTimes;

		public uint toValue;

		internal uint JDHBEKCMCKF()
		{
			return lastShowTimes;
		}

		public AOCOGMIMGKF()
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

		internal float DAONINIIIBL()
		{
			return 1f * progressLast;
		}

		internal void LMAKFEEMBJO(uint x)
		{
			_003C_003E4__this.ALECGJNLLNK.text = $"<color=#f26c1c>{x}</color>/{toValue}";
		}

		internal void IGIHCIANNGE(float x)
		{
			_003C_003E4__this.EAOJBOJCAGD.FillAmount = x;
		}
	}

	private uint JOGPKLPHMNO;

	private uint LBAKOEAOCPB;

	private AJKNCHEJGEA NNJFNFLHPEH;

	private Tweener AGDGDMMBBGN;

	private Tweener EGKLEMOMLPP;

	private bool ECHLOPOFGIJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text LDIMAGLOLCN;

	private Text ALECGJNLLNK;

	private SmoothMask EAOJBOJCAGD;

	private void GICBJJFNKFH(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		AOCOGMIMGKF CS_0024_003C_003E8__locals17 = new AOCOGMIMGKF();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		IEEDDEAPOIH();
		if (IHIJNGMLPPK != null && LBAKOEAOCPB != 0)
		{
			Singleton<HAICIEFCEOB>.Instance.LDMBECBMCIK(LBAKOEAOCPB);
		}
		uint num = Singleton<HAICIEFCEOB>.Instance.BKJEGCNLPED();
		uint num2 = Singleton<HAICIEFCEOB>.Instance.NPHOPELMIEJ();
		uint num3 = Singleton<HAICIEFCEOB>.Instance.IPOEECHHDKN();
		uint num4 = Singleton<HAICIEFCEOB>.Instance.MCEKCOGNDLO();
		if (num < num3)
		{
			num4 = num3;
		}
		if (num4 == num3)
		{
			num3 = Singleton<HAICIEFCEOB>.Instance.IPOEECHHDKN(num3, IFDJLIBOHFE: true);
		}
		if (num3 == num4)
		{
			num3 = Singleton<HAICIEFCEOB>.Instance.IPOEECHHDKN(num3, IFDJLIBOHFE: true);
		}
		CS_0024_003C_003E8__locals17.toValue = num4 - num3;
		uint num5 = num2 - num3;
		ALECGJNLLNK.text = $"<color=#f26c1c>{num5}</color>/{CS_0024_003C_003E8__locals17.toValue}";
		CS_0024_003C_003E8__locals17.lastShowTimes = num - num3;
		CS_0024_003C_003E8__locals17.lastShowTimes = Math.Min(CS_0024_003C_003E8__locals17.lastShowTimes, num5);
		float endValue = 1f * (float)num5 / (float)CS_0024_003C_003E8__locals17.toValue;
		CS_0024_003C_003E8__locals17.progressLast = 1f * (float)CS_0024_003C_003E8__locals17.lastShowTimes / (float)CS_0024_003C_003E8__locals17.toValue;
		EAOJBOJCAGD.FillAmount = CS_0024_003C_003E8__locals17.progressLast;
		JOGPKLPHMNO = CS_0024_003C_003E8__locals17.lastShowTimes;
		LBAKOEAOCPB = num2;
		float duration = 2f;
		AGDGDMMBBGN?.Pause();
		AGDGDMMBBGN = DOTween.To(() => 1f * CS_0024_003C_003E8__locals17.progressLast, (float x) =>
		{
			CS_0024_003C_003E8__locals17._003C_003E4__this.EAOJBOJCAGD.FillAmount = x;
		}, endValue, duration);
		EGKLEMOMLPP?.Pause();
		EGKLEMOMLPP = DOTween.To(() => CS_0024_003C_003E8__locals17.lastShowTimes, (uint x) =>
		{
			CS_0024_003C_003E8__locals17._003C_003E4__this.ALECGJNLLNK.text = $"<color=#f26c1c>{x}</color>/{CS_0024_003C_003E8__locals17.toValue}";
		}, num5, duration).OnComplete(ACNAIHDBDNP);
	}

	private void FNJAHCKONHH()
	{
		KNLOEPNJDIK.SetTrigger("FadeOut");
	}

	[CompilerGenerated]
	private void GEHBMEHAKGD(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public PEODCEEAPHH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EAOJBOJCAGD = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ImgMask");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		uint num = Singleton<HAICIEFCEOB>.Instance.MGPKEEGHDLB();
		APNFFNDDIIK dataById = LKPKEOCIFAI.JLKGPJGJDLH.GetDataById(num);
		LDIMAGLOLCN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260430), dataById?.FGEANDDHBBM?.EFBNCCHMFCE ?? "");
		MLMKNPCIAIB(42201u, GICBJJFNKFH);
		MLMKNPCIAIB(42204u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		GICBJJFNKFH();
	}

	private void IEEDDEAPOIH()
	{
		NNJFNFLHPEH?.OFCHJEBIIKP();
		NNJFNFLHPEH = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.35f, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
	}

	private void ACNAIHDBDNP()
	{
		if (!ECHLOPOFGIJ)
		{
			ECHLOPOFGIJ = true;
			uint aPJEAGOCGHJ = Singleton<HAICIEFCEOB>.Instance.NPHOPELMIEJ();
			Singleton<HAICIEFCEOB>.Instance.LDMBECBMCIK(aPJEAGOCGHJ);
			FNJAHCKONHH();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		ACNAIHDBDNP();
		AGDGDMMBBGN?.Pause();
		AGDGDMMBBGN = null;
		EGKLEMOMLPP?.Pause();
		EGKLEMOMLPP = null;
		NNJFNFLHPEH?.OFCHJEBIIKP();
		NNJFNFLHPEH = null;
	}

	[CompilerGenerated]
	private void LIOCFCAJGFG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
