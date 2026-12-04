using System.IO;

namespace CSnap.Client;

public static class AIClientUtility
{
	private const string GameResSubString = "Battle/Avatar/Monster";

	public static string GameResPrefix = "Assets/GameRes/GameResMobile/";

	public static string ResPath = Path.Combine(GameResPrefix, "Battle/Avatar/Monster");

	public static string OldResPath2NewResPath(string oldPath)
	{
		if (string.IsNullOrEmpty(oldPath))
		{
			return string.Empty;
		}
		int num = oldPath.IndexOf("Battle");
		if (num < 0)
		{
			return oldPath;
		}
		return Path.Combine(GameResPrefix, oldPath.Substring(num, oldPath.Length - num));
	}
}
