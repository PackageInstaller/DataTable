namespace BlackJack.ProjectU.Common;

public class DebugUtility
{
	public static void _0024qdb(string _1, params object[] _1)
	{
		Debug.Log(string.Format(_1, _1));
	}

	public static void _0024Qdb(string _1, params object[] _1)
	{
		Debug.LogWarningFormat(_1, _1);
	}

	public static void _0024rdb(string _1, params object[] _1)
	{
		Debug.LogErrorFormat(_1, _1);
	}
}
