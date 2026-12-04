using System.Diagnostics;

public static class TesterEntry
{
	[Conditional("UNITY_EDITOR")]
	public static void TestRun1()
	{
	}

	[Conditional("UNITY_EDITOR")]
	public static void TestRun2()
	{
	}

	[Conditional("UNITY_EDITOR")]
	public static void TestRun3()
	{
	}
}
