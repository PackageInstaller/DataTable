using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public class KLHIGJOCJJO : Singleton<KLHIGJOCJJO>
{
	private Dictionary<LOGGGLGALLJ, GODHPAIFJMC> HJLKNHENOOE = new Dictionary<LOGGGLGALLJ, GODHPAIFJMC>();

	private void KBCDLBBFJDC(APIPJAGOJNJ DCAPJGFNDFA)
	{
		HIEEPMPIBJD();
		for (int i = 0; i < DCAPJGFNDFA.IMEIBJMFAOI.Count; i++)
		{
			JNDFKOPLJAE gLJCEGGBFHC = DCAPJGFNDFA.IMEIBJMFAOI[i];
			MMOEPPMLJDP(gLJCEGGBFHC);
		}
	}

	public bool NGHNMOEKMHN(uint OAENJCJJELG)
	{
		CNAICAFNGGB dataById = LKPKEOCIFAI.AODIBOINMLA.GetDataById(OAENJCJJELG);
		if (dataById == null)
		{
			return false;
		}
		if (!HJLKNHENOOE.TryGetValue(dataById.AFCHFMMGABJ, out var value))
		{
			return false;
		}
		return value.NDHBJJADCAP(OAENJCJJELG);
	}

	protected override void AJDJGIBPJBJ()
	{
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<APIPJAGOJNJ>(AFKDMDMGOAJ.MsgScCyclePlan, KBCDLBBFJDC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AKILAHMAOBM>(AFKDMDMGOAJ.MsgScCyclePlanUpdate, NPOEJGFKNAN);
		foreach (KeyValuePair<LOGGGLGALLJ, GODHPAIFJMC> item in HJLKNHENOOE)
		{
			item.Value.HIEEPMPIBJD();
		}
	}

	private void MMOEPPMLJDP(JNDFKOPLJAE GLJCEGGBFHC, bool NKHPLGCMAEA = false)
	{
		CNAICAFNGGB dataById = LKPKEOCIFAI.AODIBOINMLA.GetDataById(GLJCEGGBFHC.GLKDHFFBLPE);
		GODHPAIFJMC value;
		if (dataById == null)
		{
			LoggerHelper.Error($"[CyclePlan]未找到id为{GLJCEGGBFHC.GLKDHFFBLPE}的配置，对应的数据将舍弃");
		}
		else if (HJLKNHENOOE.TryGetValue(dataById.AFCHFMMGABJ, out value))
		{
			if (!NKHPLGCMAEA)
			{
				value.FJLBKIHCDBA(GLJCEGGBFHC);
			}
			else
			{
				value.BKKPODDFFJA(GLJCEGGBFHC.GLKDHFFBLPE);
			}
		}
		else
		{
			LoggerHelper.Error($"[CyclePlan]类型为{dataById.AFCHFMMGABJ}的周期活动暂未支持");
		}
	}

	public void HIEEPMPIBJD()
	{
		foreach (KeyValuePair<LOGGGLGALLJ, GODHPAIFJMC> item in HJLKNHENOOE)
		{
			item.Value.HIEEPMPIBJD();
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<APIPJAGOJNJ>(AFKDMDMGOAJ.MsgScCyclePlan, KBCDLBBFJDC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AKILAHMAOBM>(AFKDMDMGOAJ.MsgScCyclePlanUpdate, NPOEJGFKNAN);
		foreach (KeyValuePair<LOGGGLGALLJ, GODHPAIFJMC> item in HJLKNHENOOE)
		{
			item.Value.LPGHBBNLIFA();
		}
	}

	private void NPOEJGFKNAN(AKILAHMAOBM DCAPJGFNDFA)
	{
		if (LKPKEOCIFAI.AODIBOINMLA.GetDataById(DCAPJGFNDFA.OMOPNANKOLE.GLKDHFFBLPE) == null)
		{
			LoggerHelper.Error($"[CyclePlan]未找到id为{DCAPJGFNDFA.OMOPNANKOLE.GLKDHFFBLPE}的配置，对用数据将舍弃不处理");
		}
		else
		{
			MMOEPPMLJDP(DCAPJGFNDFA.OMOPNANKOLE, DCAPJGFNDFA.ENGADFKMDHK);
		}
	}

	public void EHNPAPOJCIL()
	{
		foreach (KeyValuePair<LOGGGLGALLJ, GODHPAIFJMC> item in HJLKNHENOOE)
		{
			GDBPKAPLDHF gDBPKAPLDHF = new GDBPKAPLDHF();
			gDBPKAPLDHF.NLCEOGLCJCH = (uint)item.Key;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gDBPKAPLDHF);
		}
	}
}
