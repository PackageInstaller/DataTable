using CommonFrameWork;
using LogEngine;

internal abstract class FEFMLDCIBJL : KPBFDANOODK
{
	public readonly uint MCEJNNKAPCH;

	protected FEFMLDCIBJL(uint BKKFAHBKMGN, uint JDCCNFNLBIP)
		: base(BKKFAHBKMGN)
	{
		MCEJNNKAPCH = JDCCNFNLBIP;
	}

	public override bool BKOOEELFODE()
	{
		return DOBBDFNCPJP();
	}

	private bool DOBBDFNCPJP()
	{
		if (MCEJNNKAPCH == 0)
		{
			LoggerHelper.Info($"[Tutorial] 目标uiType为0   不判断最上层ui   条件类型：{GetType()}");
			return true;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.DKCPHICJHPE(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.DKCPHICJHPE();
		if (mCCHHLJGDBF == null)
		{
			LoggerHelper.Error("[Tutorial] 不可触发引导, top ui is null!");
			return false;
		}
		if (mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != MCEJNNKAPCH)
		{
			KOOODOBOGBA.GMLPMNKCHCO arg = Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG((int)MCEJNNKAPCH);
			LoggerHelper.Info($"[Tutorial] 最上层ui不是目标ui!      目标:{arg}      当前:{mCCHHLJGDBF}      条件类型：{GetType()}");
			return false;
		}
		return true;
	}

	public override bool BKOOEELFODE(object LDEKBANOCEF)
	{
		if (BKOOEELFODE())
		{
			return DOBBDFNCPJP();
		}
		return false;
	}

	public override bool BKOOEELFODE(object LDEKBANOCEF, params uint[] OJNHCEHPAFK)
	{
		if (BKOOEELFODE(LDEKBANOCEF))
		{
			return DOBBDFNCPJP();
		}
		return false;
	}
}
