namespace BlackJack.ConfigData;

public sealed class VersionHelper
{
	private static string Version;

	public static void Init(string _1)
	{
		Version = _1;
	}

	public static string GetVersion()
	{
		return Version;
	}
}
