using LogEngine;

public static class BODAKJJOPLD
{
	public static PCEPNDJDGOD KNBPIGBPJNC(uint FLAGOKDGNPL)
	{
		CCIMOKNGOOC dataById = LKPKEOCIFAI.JGHDGJBLDNA.GetDataById(FLAGOKDGNPL);
		if (dataById == null)
		{
			return null;
		}
		switch (dataById.PAPJDGEPNMB)
		{
		case 1u:
		{
			if (int.TryParse(dataById.BGHNGDJOPPC, out var result6))
			{
				OJBLNCBFLFJ oJBLNCBFLFJ = new OJBLNCBFLFJ();
				oJBLNCBFLFJ.LPGHBBNLIFA(FLAGOKDGNPL, result6);
				return oJBLNCBFLFJ;
			}
			LoggerHelper.Error($"[LobbyTutorial] Condition配置不正确(conditionId: {FLAGOKDGNPL})，无法从参数{dataById.BGHNGDJOPPC}转化为uiType");
			return null;
		}
		case 2u:
		{
			if (uint.TryParse(dataById.BGHNGDJOPPC, out var result4))
			{
				ELOJHBJHMIF eLOJHBJHMIF = new ELOJHBJHMIF();
				eLOJHBJHMIF.LPGHBBNLIFA(FLAGOKDGNPL, result4);
				return eLOJHBJHMIF;
			}
			LoggerHelper.Error($"[LobbyTutorial] Condition配置不正确(conditionId: {FLAGOKDGNPL})，无法从参数{dataById.BGHNGDJOPPC}转化为spotId");
			return null;
		}
		case 3u:
		{
			if (uint.TryParse(dataById.BGHNGDJOPPC, out var result7))
			{
				PODIIKDNHJO pODIIKDNHJO = new PODIIKDNHJO();
				pODIIKDNHJO.LPGHBBNLIFA(FLAGOKDGNPL, result7);
				return pODIIKDNHJO;
			}
			LoggerHelper.Error($"[LobbyTutorial] Condition配置不正确(conditionId: {FLAGOKDGNPL})，无法从参数{dataById.BGHNGDJOPPC}转化为level");
			return null;
		}
		case 5u:
		case 7u:
		{
			if (uint.TryParse(dataById.BGHNGDJOPPC, out var result2) && uint.TryParse(dataById.MLFAICGELIL, out var result3))
			{
				MEDOCNALCHF mEDOCNALCHF = new MEDOCNALCHF();
				mEDOCNALCHF.LPGHBBNLIFA(FLAGOKDGNPL, result2, result3);
				return mEDOCNALCHF;
			}
			LoggerHelper.Error($"[LobbyTutorial] Condition配置不正确(conditionId: {FLAGOKDGNPL})，无法解析param1/param2");
			return null;
		}
		case 6u:
		{
			if (uint.TryParse(dataById.BGHNGDJOPPC, out var result5))
			{
				DBHCMKDMGCM dBHCMKDMGCM = new DBHCMKDMGCM();
				dBHCMKDMGCM.LPGHBBNLIFA(FLAGOKDGNPL, result5);
				return dBHCMKDMGCM;
			}
			LoggerHelper.Error($"[LobbyTutorial] Condition配置不正确(conditionId: {FLAGOKDGNPL})，无法从参数{dataById.BGHNGDJOPPC}转化为eventId");
			return null;
		}
		case 8u:
		{
			if (uint.TryParse(dataById.BGHNGDJOPPC, out var result))
			{
				CPKMIAHEELO cPKMIAHEELO = new CPKMIAHEELO();
				cPKMIAHEELO.LPGHBBNLIFA(FLAGOKDGNPL, result);
				return cPKMIAHEELO;
			}
			LoggerHelper.Error($"[LobbyTutorial] Condition配置不正确(conditionId: {FLAGOKDGNPL})，无法从参数{dataById.BGHNGDJOPPC}转化为furnitureId");
			return null;
		}
		default:
			LoggerHelper.Error($"[LobbyTutorial] 类型{dataById.PAPJDGEPNMB}的触发器未实现。");
			return null;
		}
	}
}
