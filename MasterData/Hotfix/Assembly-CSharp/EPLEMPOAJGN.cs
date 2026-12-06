using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov.AVG;
using GF2.Message;
using UnityEngine;

public sealed class EPLEMPOAJGN : NNOCOMOKKFG, EBJHONHIIDB
{
	private NOJMKNNJBHN EGFKNPCBIEC;

	private bool FGJFCNBEHMM;

	private bool LCMADAMODND;

	private object LPIIGLKJJGJ;

	public static EPLEMPOAJGN IMEHFOJFKKB
	{
		get
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ != -101)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: ldloca 31 (out-of-bounds)*/;
			/*Error: End of method reached without returning.*/;
		}
	}

	private void MNFJNAKAJMM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NOJMKNNJBHN eGFKNPCBIEC = EGFKNPCBIEC;
		if (eGFKNPCBIEC != null && eGFKNPCBIEC.EHMAGDIPOEF && LPIIGLKJJGJ != Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB)
		{
			KLHCJCNOCMH();
		}
	}

	public LNBFEPOACDO HFIIKLOKECD()
	{
		return EGFKNPCBIEC?.AOKHNOKFMIC ?? default(LNBFEPOACDO);
	}

	public void PADJHECFOCO(uint KANBFHACCCK, Action<DarKovAVGFinishResult> FDMJBOPBBKA = null, string HIJCLIPIHLO = null)
	{
		if (!FGJFCNBEHMM || LCMADAMODND || !LPCOIPPACDF(out var _))
		{
			NOJMKNNJBHN.AIBANLGPMHI(FDMJBOPBBKA, new DarKovAVGFinishResult(JOLFJKEJHFD.Error, string.Empty, "当前无法播放局外 AVG：管理器不可用、正在切换场景或不在局外。"));
			return;
		}
		if (KANBFHACCCK == 0)
		{
			NOJMKNNJBHN.AIBANLGPMHI(FDMJBOPBBKA, new DarKovAVGFinishResult(JOLFJKEJHFD.Error, string.Empty, "avgId 不能为 0"));
			return;
		}
		if (!EGFKNPCBIEC.EHMAGDIPOEF)
		{
			LPIIGLKJJGJ = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
		}
		EGFKNPCBIEC.KGCAKNEOCGF(KANBFHACCCK, FDMJBOPBBKA, HIJCLIPIHLO);
	}

	private void KLHCJCNOCMH()
	{
		if (LCMADAMODND)
		{
			return;
		}
		LCMADAMODND = true;
		try
		{
			OFCHJEBIIKP();
		}
		finally
		{
			LCMADAMODND = false;
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (EGFKNPCBIEC != null && EGFKNPCBIEC.EHMAGDIPOEF)
		{
			if (!LPCOIPPACDF(out var _) || LPIIGLKJJGJ != Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB)
			{
				KLHCJCNOCMH();
			}
			else
			{
				EGFKNPCBIEC.OKLKJLAPMGP(Time.unscaledDeltaTime);
			}
		}
	}

	private void LDOFCLIIFFP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public void BIAFEHHDHEF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public void HFDIIEGCJFF()
	{
	}

	public override void IJPODGDABOP()
	{
		FGJFCNBEHMM = true;
	}

	public void OFCHJEBIIKP()
	{
		EGFKNPCBIEC?.OFCHJEBIIKP();
	}

	[CompilerGenerated]
	private IKFNHNKFFBA BCCJPFICBNH()
	{
		return new MOFKGNHPGEI(OFCHJEBIIKP);
	}

	protected override void OONPKLNIDAK()
	{
		FGJFCNBEHMM = false;
		KLHCJCNOCMH();
		Singleton<MessageSystemEx>.Instance.RemoveListener(4005u, LDOFCLIIFFP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1026u, MNFJNAKAJMM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(33008u, AFFIHOGGFNA);
		EGFKNPCBIEC = null;
	}

	public void DMACILDKJIL()
	{
	}

	public override void FAGHHFMMNLH()
	{
		EGFKNPCBIEC = new NOJMKNNJBHN(() => new MOFKGNHPGEI(OFCHJEBIIKP));
		FGJFCNBEHMM = true;
		Singleton<MessageSystemEx>.Instance.AddListener(4005u, LDOFCLIIFFP);
		Singleton<MessageSystemEx>.Instance.AddListener(1026u, MNFJNAKAJMM);
		Singleton<MessageSystemEx>.Instance.AddListener(33008u, AFFIHOGGFNA);
	}

	public override void HALGMFLBNEP()
	{
		AFFIHOGGFNA(null);
	}

	public static bool LPCOIPPACDF(out string PGJKIKKCAPJ)
	{
		FBMILMFLJFI fBMILMFLJFI = Singleton<FBMILMFLJFI>.Instance;
		HEJDGEOKFMC hEJDGEOKFMC = DMAIBPDOCDD.MHCICDPBNPD;
		if (fBMILMFLJFI == null || fBMILMFLJFI.LOADBBADNNB == null || fBMILMFLJFI.KJOAHIMOBKN || fBMILMFLJFI.KNBPDFINHAD || fBMILMFLJFI.KDPEOLDOFIM == OPAIOHOAACK.Login || fBMILMFLJFI.KDPEOLDOFIM == OPAIOHOAACK.Loading || fBMILMFLJFI.LOADBBADNNB is JDLIKLIDHNC || (hEJDGEOKFMC != null && hEJDGEOKFMC.MLKLIBDEEHN) || (hEJDGEOKFMC != null && hEJDGEOKFMC.FPIOIHDBDNE.IJPBNGKKNBN(OKBKKKGMBLL.InDarKovGame)) || Singleton<KOOODOBOGBA>.Instance == null || Singleton<KOOODOBOGBA>.Instance.NHBKFPJPKDB())
		{
			PGJKIKKCAPJ = "请等待游戏进入稳定的局外界面。";
			return false;
		}
		PGJKIKKCAPJ = string.Empty;
		return true;
	}

	private void AFFIHOGGFNA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FGJFCNBEHMM = false;
		KLHCJCNOCMH();
	}
}
