namespace IQIGame.Onigao.GamePlay;

public static class LevelModuleConfigExtends
{
	public static bool IsIgnoreGroundAdjust(this LevelEntityConfig config)
	{
		if (!config.paramMap.ContainsKey(EntityDynamicParamType.Area))
		{
			return config.paramMap.ContainsKey(EntityDynamicParamType.House);
		}
		return true;
	}
}
