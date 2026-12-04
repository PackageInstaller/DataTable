using System.Collections.Generic;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public struct DynCfgKey
{
	public bool isDynamic;

	public int fixedKey;

	public string dynamicKey;

	public bool TryGetValue(LevelEntity entity, out int actualValue)
	{
		if (!isDynamic)
		{
			actualValue = fixedKey;
			return true;
		}
		IReadOnlyDictionary<string, int> readOnlyDictionary = entity?.entityConfig.serviceDynamicParam;
		if (readOnlyDictionary != null && readOnlyDictionary.TryGetValue(dynamicKey, out var value))
		{
			actualValue = value;
			return true;
		}
		actualValue = 0;
		return false;
	}

	public override string ToString()
	{
		return $"isDynamic: {isDynamic}, fixedKey: {fixedKey}, dynamicKey: {dynamicKey}";
	}
}
