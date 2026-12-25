using UnityEngine;

public static class ConsoleProDebug
{
	public static void Clear()
	{
	}

	public static void LogToFilter(string p1, string p2, Object p3 = null)
	{
		UnityEngine.Debug.Log(p1 + "\nCPAPI:{\"cmd\":\"Filter\", \"name\":\"" + p2 + "\"}", p3);
	}

	public static void LogAsType(string p1, string p2, Object p3 = null)
	{
		UnityEngine.Debug.Log(p1 + "\nCPAPI:{\"cmd\":\"LogType\", \"name\":\"" + p2 + "\"}", p3);
	}

	public static void Watch(string p1, string p2)
	{
		UnityEngine.Debug.Log(p1 + " : " + p2 + "\nCPAPI:{\"cmd\":\"Watch\", \"name\":\"" + p1 + "\"}");
	}

	public static void Search(string p1)
	{
		UnityEngine.Debug.Log("\nCPAPI:{\"cmd\":\"Search\", \"text\":\"" + p1 + "\"}");
	}
}
