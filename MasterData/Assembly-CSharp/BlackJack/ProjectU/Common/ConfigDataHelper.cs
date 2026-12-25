using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ConfigDataHelper
{
	public static IConfigDataLoader ConfigDataLoader;

	public static IStringTableProvider StringTableProvider;

	public static void _0024shb(IConfigDataLoader p1, IStringTableProvider p2)
	{
		ConfigDataLoader = p1;
		StringTableProvider = p2;
	}
}
