using System;
using Darkov.Runtime;

public sealed class OCJFGEHOECA
{
	private readonly KBCLJHDKIED PIDHGGOMHGJ;

	private readonly Func<DEADNLFFIOM, DEADNLFFIOM> EEDKLIACOOG;

	public DEADNLFFIOM HPMPLCIELMA(DarkovInteractiveObjectRuntimeData OODGHJHLMFL)
	{
		if (PIDHGGOMHGJ == null || EEDKLIACOOG == null || OODGHJHLMFL == null)
		{
			return default;
		}
		return EEDKLIACOOG(PIDHGGOMHGJ.LFOMGJEEDMB(OODGHJHLMFL));
	}

	public DEADNLFFIOM HJCKBFPMAIA(DarkovMonsterSpawnResult AOJBIEHBMAN)
	{
		if (PIDHGGOMHGJ == null || EEDKLIACOOG == null || AOJBIEHBMAN == null)
		{
			return default;
		}
		return EEDKLIACOOG(PIDHGGOMHGJ.PDCAJCBDDCF(AOJBIEHBMAN));
	}

	public void KFILNFMMAKM(BKMDJICAOOE EBGLBEIEJBG)
	{
		if (PIDHGGOMHGJ == null || EEDKLIACOOG == null || EBGLBEIEJBG == null)
		{
			return;
		}
		foreach (DarkovMonsterSpawnResult item in EBGLBEIEJBG.AACKOHIJEHO())
		{
			HJCKBFPMAIA(item);
		}
		foreach (DarkovInteractiveObjectRuntimeData item2 in EBGLBEIEJBG.EMKLINHILAL())
		{
			HPMPLCIELMA(item2);
		}
	}

	public OCJFGEHOECA(KBCLJHDKIED DCJFJOAAIHB, Func<DEADNLFFIOM, DEADNLFFIOM> CDAPOPBOBJD)
	{
		PIDHGGOMHGJ = DCJFJOAAIHB;
		EEDKLIACOOG = CDAPOPBOBJD;
	}
}
