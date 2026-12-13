using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class TeamHelper
{
	private static readonly List<GameFunctionType> _0024dtA = new List<GameFunctionType>
	{
		GameFunctionType.GameFunctionType_CreateLife,
		GameFunctionType.GameFunctionType_SpiritLight,
		GameFunctionType.GameFunctionType_ExpInstance,
		GameFunctionType.GameFunctionType_OldRegionTeamBattle
	};

	public static int _0024Rmb(GameFunctionType _1, int _1)
	{
		return _1 switch
		{
			GameFunctionType.GameFunctionType_CreateLife => ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(_1).TeamBattleSceneId, 
			GameFunctionType.GameFunctionType_SpiritLight => ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(_1).TeamBattleSceneId, 
			GameFunctionType.GameFunctionType_ExpInstance => ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(_1).TeamBattleSceneId, 
			GameFunctionType.GameFunctionType_OldRegionTeamBattle => ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1).TeamBattleSceneId, 
			_ => 0, 
		};
	}

	public static BattleType _0024smb(GameFunctionType _1)
	{
		return _1 switch
		{
			GameFunctionType.GameFunctionType_CreateLife => BattleType.BattleType_SecretsCreateLife, 
			GameFunctionType.GameFunctionType_SpiritLight => BattleType.BattleType_SecretsSpiritLight, 
			GameFunctionType.GameFunctionType_ArrestWarrant => BattleType.BattleType_SecretsArrestWarrant, 
			GameFunctionType.GameFunctionType_ExpInstance => BattleType.BattleType_ExpInstance, 
			GameFunctionType.GameFunctionType_OldRegionTeamBattle => BattleType.BattleType_OldRegionTeam, 
			_ => BattleType.BattleType_None, 
		};
	}

	public static GameFunctionType _0024Smb(BattleType _1)
	{
		return _1 switch
		{
			BattleType.BattleType_SecretsCreateLife => GameFunctionType.GameFunctionType_CreateLife, 
			BattleType.BattleType_SecretsSpiritLight => GameFunctionType.GameFunctionType_SpiritLight, 
			BattleType.BattleType_SecretsArrestWarrant => GameFunctionType.GameFunctionType_ArrestWarrant, 
			BattleType.BattleType_ExpInstance => GameFunctionType.GameFunctionType_ExpInstance, 
			BattleType.BattleType_OldRegionTeam => GameFunctionType.GameFunctionType_OldRegionTeamBattle, 
			_ => GameFunctionType.GameFunctionType_None, 
		};
	}

	public static List<GameFunctionType> _0024tmb()
	{
		return _0024dtA;
	}
}
