using System;
using System.Collections.Generic;
using CommonFrameWork;

public static class JHHAMJHEILC
{
	public static bool LFADEGHMJCH(uint ACOMAGONNML, out KPJONADJMLO LPKBAELNKLH, out string PGJKIKKCAPJ)
	{
		LPKBAELNKLH = null;
		PGJKIKKCAPJ = null;
		BGKPBIPLNAN dataById = LKPKEOCIFAI.IPJACOGDCJK.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null)
		{
			PGJKIKKCAPJ = $"LobbyDarkovSeasonData is missing season {ACOMAGONNML}.";
			return false;
		}
		KNCFLJNFOGE dataById2 = LKPKEOCIFAI.ENGNLAKEMKN.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (dataById2 == null)
		{
			PGJKIKKCAPJ = $"LobbyDarkovLootBySeasonIdData is missing season {ACOMAGONNML}.";
			return false;
		}
		checked
		{
			try
			{
				List<NECCJBFEJEF> list = new List<NECCJBFEJEF>(dataById2.DDJBFOIOGCC.Count);
				foreach (uint item in dataById2.DDJBFOIOGCC)
				{
					CBAHADHLOLO dataById3 = LKPKEOCIFAI.AJOECPFIAEO.GetDataById(item, ignoreEmpty: true);
					if (dataById3 == null || dataById3.NEHAAJCANMG != ACOMAGONNML)
					{
						PGJKIKKCAPJ = $"LobbyDarkovLootData is missing or belongs to another season: loot {item}, season {ACOMAGONNML}.";
						return false;
					}
					list.Add(new NECCJBFEJEF(dataById3.DDJBFOIOGCC, dataById3.HFECNFHCGGM, (int)dataById3.DMPHBCMIKDG, dataById3.FEICOPKBHHI));
				}
				LPKBAELNKLH = new KPJONADJMLO(dataById.NEHAAJCANMG, (int)dataById.IEHIOEDNFAH, dataById.HFECNFHCGGM, dataById.LMJFHAFHPHL, dataById.HCPJEAAKHGL, dataById.LKMBFLAJNBB, list);
				return true;
			}
			catch (Exception ex)
			{
				PGJKIKKCAPJ = $"Invalid Darkov loot configuration for season {ACOMAGONNML}: {ex.Message}";
				return false;
			}
		}
	}

	public static bool DKHBFNCBGMF(out uint ACOMAGONNML, out string PGJKIKKCAPJ)
	{
		ACOMAGONNML = Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML;
		if (ACOMAGONNML == 0)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			NBKJEELCDOO nBKJEELCDOO = null;
			LKPKEOCIFAI.EOKMMELMKFM.ForcePreLoadAll();
			foreach (NBKJEELCDOO item in LKPKEOCIFAI.EOKMMELMKFM.GetList())
			{
				if (num >= item.ACFFDNHHDGH && (nBKJEELCDOO == null || item.ACFFDNHHDGH > nBKJEELCDOO.ACFFDNHHDGH || (item.ACFFDNHHDGH == nBKJEELCDOO.ACFFDNHHDGH && item.IHCHOJFOAAJ > nBKJEELCDOO.IHCHOJFOAAJ)))
				{
					nBKJEELCDOO = item;
				}
			}
			ACOMAGONNML = nBKJEELCDOO?.IHCHOJFOAAJ ?? 0;
		}
		if (ACOMAGONNML == 0)
		{
			PGJKIKKCAPJ = "No started ES season is available for the default showcase.";
			return false;
		}
		if (LKPKEOCIFAI.IPJACOGDCJK.GetDataById(ACOMAGONNML, ignoreEmpty: true) == null)
		{
			PGJKIKKCAPJ = $"LobbyDarkovSeasonData is missing default season {ACOMAGONNML}.";
			return false;
		}
		PGJKIKKCAPJ = null;
		return true;
	}
}
