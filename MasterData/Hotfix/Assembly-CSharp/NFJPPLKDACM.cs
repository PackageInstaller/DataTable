using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class NFJPPLKDACM : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301071u, PIBKPDLAHDL);
	}

	private void PIBKPDLAHDL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (HFHHKHIGFJG.NOEIMFAHLLL != 0 && HFHHKHIGFJG.NOEIMFAHLLL != num)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] [策划Bug] itemId不匹配! 当前:{num}   等待:{HFHHKHIGFJG.NOEIMFAHLLL}   {HFHHKHIGFJG}</color>");
		}
		else
		{
			OMAIPODKIIE();
		}
	}

	public override bool LCNHONFJENJ(NKLPIPAEHCL LHKIBIICEFP)
	{
		uint num = (uint)BarrackHelper.JNODPEICECO.AOGLCINKCFP;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		if (!eOICOPLMKAL.GOOJKACKHMK.MAACMCFOFAD())
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"尝试在不可武器升级的情况下, 进行引导升级!    GunId:{num}");
			return false;
		}
		return true;
	}

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301071u, PIBKPDLAHDL);
	}
}
