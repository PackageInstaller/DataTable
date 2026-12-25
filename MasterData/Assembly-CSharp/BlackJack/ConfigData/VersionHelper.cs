namespace BlackJack.ConfigData;

public sealed class VersionHelper
{
	private static string Version;

	public static void Init(string p1)
	{
		Version = p1;
	}

	public static string GetVersion()
	{
		return Version;
	}
}
