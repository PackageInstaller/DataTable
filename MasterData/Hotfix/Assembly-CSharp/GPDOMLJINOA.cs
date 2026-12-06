using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class GPDOMLJINOA : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301073u, HPJAEKPABAB);
	}

	public override bool LCNHONFJENJ(NKLPIPAEHCL LHKIBIICEFP)
	{
		uint num = (uint)BarrackHelper.JNODPEICECO.AOGLCINKCFP;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		if (!eOICOPLMKAL.GOOJKACKHMK.ENELGEOAMJP())
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"尝试在不可武器突破的情况下, 进行引导突破!    GunId:{num}");
			return false;
		}
		return true;
	}

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301073u, HPJAEKPABAB);
	}

	private void HPJAEKPABAB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (HFHHKHIGFJG.NOEIMFAHLLL != 0 && HFHHKHIGFJG.NOEIMFAHLLL != num)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] [策划Bug] weaponId不匹配! 当前:{num}   等待:{HFHHKHIGFJG.NOEIMFAHLLL}   {HFHHKHIGFJG}</color>");
		}
		else
		{
			OMAIPODKIIE();
		}
	}
}
