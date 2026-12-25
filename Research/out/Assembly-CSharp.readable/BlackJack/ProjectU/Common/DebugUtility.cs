namespace BlackJack.ProjectU.Common;

public class DebugUtility
{
	public static void _0024VDb(string p1, params object[] p2)
	{
		Debug.Log(string.Format(p1, p2));
	}

	public static void _0024wDb(string p1, params object[] p2)
	{
		Debug.LogWarningFormat(p1, p2);
	}

	public static void _0024WDb(string p1, params object[] p2)
	{
		Debug.LogErrorFormat(p1, p2);
	}
}
