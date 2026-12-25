using System.Diagnostics;

namespace BlackJack.ProjectU;

public static class ClientProfiler
{
	[Conditional("UNITY_EDITOR123")]
	public static void BeginSample(string p1)
	{
	}

	[Conditional("UNITY_EDITOR123")]
	public static void EndSample()
	{
	}

	[Conditional("UNITY_EDITOR123")]
	public static void BeginSampleS(string p1)
	{
	}

	[Conditional("UNITY_EDITOR123")]
	public static void EndSampleS()
	{
	}

	[Conditional("UNITY_EDITOR123")]
	public static void BeginSampleOuyx(string p1)
	{
	}

	[Conditional("UNITY_EDITOR123")]
	public static void EndSampleOuyx()
	{
	}
}
