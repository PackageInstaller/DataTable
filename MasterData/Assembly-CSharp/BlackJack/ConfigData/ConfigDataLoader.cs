using System;

namespace BlackJack.ConfigData;

public class ConfigDataLoader
{
	public static IConfigDataLoader Instance { get; private set; }

	public static void Init(IConfigDataLoader p1)
	{
		if (Instance != null)
		{
			throw new Exception("ConfigDataLoader Already Init");
		}
		Instance = p1;
	}

	public static void ReplaceForDebug(IConfigDataLoader p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("dataLoader");
		}
		Instance = p1;
	}
}
