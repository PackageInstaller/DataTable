using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ConfigDataHelper
{
	public static IConfigDataLoader ConfigDataLoader;

	public static IStringTableProvider StringTableProvider;

	public static void _0024mGb(IConfigDataLoader _1, IStringTableProvider _1)
	{
		ConfigDataLoader = _1;
		StringTableProvider = _1;
	}
}
