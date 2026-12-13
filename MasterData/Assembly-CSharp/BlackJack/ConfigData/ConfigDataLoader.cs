using System;

namespace BlackJack.ConfigData;

public class ConfigDataLoader
{
	public static IConfigDataLoader Instance { get; private set; }

	public static void Init(IConfigDataLoader _1)
	{
		if (Instance != null)
		{
			throw new Exception("ConfigDataLoader Already Init");
		}
		Instance = _1;
	}

	public static void ReplaceForDebug(IConfigDataLoader _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("dataLoader");
		}
		Instance = _1;
	}
}
