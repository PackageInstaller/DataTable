#define LOG_PUBLISH
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public static class GameModeLogicSystemUtrl
{
	public static GameModeLogicSystemBase SpawnNew(World world, EGameModeLogicSystemType lsType)
	{
		int num = 0;
		if (lsType == EGameModeLogicSystemType.None || lsType == EGameModeLogicSystemType.Max)
		{
			Log.Error($"[GameModeLogicSystemBase]: don't config have EGameModeLogicSystemType:{lsType}");
			return null;
		}
		num = (int)lsType;
		TbGameModeLogicSystemConfig tbGameModeLogicSystemConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameModeLogicSystemConfig;
		if (!tbGameModeLogicSystemConfig.DataMap.ContainsKey(num))
		{
			Log.Error($"[GameModeLogicSystemBase]: don't have id:{num} by {lsType} cover ");
			return null;
		}
		TbGameModeLogicSystemCfg tbGameModeLogicSystemCfg = tbGameModeLogicSystemConfig.DataMap[num];
		GameModeLogicSystemCfg gameModeLogicSystemCfg = new GameModeLogicSystemCfg(num, lsType)
		{
			LifeTime = tbGameModeLogicSystemCfg.LifeTime,
			useAdditionalParams = tbGameModeLogicSystemCfg.UseAdditionalParams
		};
		gameModeLogicSystemCfg.ApplyModes.AddRange(tbGameModeLogicSystemCfg.ApplyMode);
		gameModeLogicSystemCfg.ParamA.AddRange(tbGameModeLogicSystemCfg.EventParamA);
		gameModeLogicSystemCfg.ParamB.AddRange(tbGameModeLogicSystemCfg.EventParamB);
		gameModeLogicSystemCfg.ParamC.AddRange(tbGameModeLogicSystemCfg.EventParamC);
		gameModeLogicSystemCfg.ParamD.AddRange(tbGameModeLogicSystemCfg.EventParamD);
		gameModeLogicSystemCfg.ParamE.AddRange(tbGameModeLogicSystemCfg.EventParamE);
		int useAdditionalParamsMode = tbGameModeLogicSystemCfg.UseAdditionalParamsMode;
		if (!gameModeLogicSystemCfg.useAdditionalParams || useAdditionalParamsMode == 0 || useAdditionalParamsMode >= 3)
		{
			gameModeLogicSystemCfg.OperationType = GameModeLogicSystemCfg.EAdditionalParamsOperationType.Invalid;
		}
		else
		{
			gameModeLogicSystemCfg.OperationType = (GameModeLogicSystemCfg.EAdditionalParamsOperationType)useAdditionalParamsMode;
		}
		return new GameModeLogicSystemBase
		{
			SystemCfg = gameModeLogicSystemCfg,
			LSType = lsType
		};
	}
}
