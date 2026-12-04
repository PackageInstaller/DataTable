using System.Collections.Generic;

namespace CSnap.Core;

public static class EQSHelper
{
	public static T GetValueFromBBParam<T>(string name, Dictionary<string, FAIDynamicParam> nameValueDic)
	{
		if (nameValueDic.TryGetValue(name, out var value))
		{
			return (T)value.GetValue();
		}
		return default;
	}
}
