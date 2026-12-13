using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class SecretsCopyTypeExtensions
{
	public static GameFunctionType _0024jKb(this SecretsCopyType _1)
	{
		return _1 switch
		{
			SecretsCopyType.SecretsCopyType_CreateLife => GameFunctionType.GameFunctionType_CreateLife, 
			SecretsCopyType.SecretsCopyType_SpiritLight => GameFunctionType.GameFunctionType_SpiritLight, 
			SecretsCopyType.SecretsCopyType_ArrestWarrant => GameFunctionType.GameFunctionType_ArrestWarrant, 
			SecretsCopyType.SecretsCopyType_ExpInstance => GameFunctionType.GameFunctionType_ExpInstance, 
			_ => GameFunctionType.GameFunctionType_None, 
		};
	}

	public static BattleType _0024JKb(this SecretsCopyType _1)
	{
		return _1 switch
		{
			SecretsCopyType.SecretsCopyType_CreateLife => BattleType.BattleType_SecretsCreateLife, 
			SecretsCopyType.SecretsCopyType_SpiritLight => BattleType.BattleType_SecretsSpiritLight, 
			SecretsCopyType.SecretsCopyType_ArrestWarrant => BattleType.BattleType_SecretsArrestWarrant, 
			SecretsCopyType.SecretsCopyType_ExpInstance => BattleType.BattleType_ExpInstance, 
			_ => BattleType.BattleType_None, 
		};
	}

	public static SecretsCopyType _0024kKb(BattleType _1)
	{
		return _1 switch
		{
			BattleType.BattleType_SecretsCreateLife => SecretsCopyType.SecretsCopyType_CreateLife, 
			BattleType.BattleType_SecretsSpiritLight => SecretsCopyType.SecretsCopyType_SpiritLight, 
			BattleType.BattleType_ExpInstance => SecretsCopyType.SecretsCopyType_ExpInstance, 
			BattleType.BattleType_SecretsArrestWarrant => SecretsCopyType.SecretsCopyType_ArrestWarrant, 
			_ => SecretsCopyType.SecretsCopyType_None, 
		};
	}

	public static SecretsCopyType _0024KKb(GameFunctionType _1)
	{
		return _1 switch
		{
			GameFunctionType.GameFunctionType_CreateLife => SecretsCopyType.SecretsCopyType_CreateLife, 
			GameFunctionType.GameFunctionType_SpiritLight => SecretsCopyType.SecretsCopyType_SpiritLight, 
			GameFunctionType.GameFunctionType_ExpInstance => SecretsCopyType.SecretsCopyType_ExpInstance, 
			GameFunctionType.GameFunctionType_ArrestWarrant => SecretsCopyType.SecretsCopyType_ArrestWarrant, 
			_ => SecretsCopyType.SecretsCopyType_None, 
		};
	}
}
