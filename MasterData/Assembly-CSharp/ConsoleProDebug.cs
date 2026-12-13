using UnityEngine;

public static class ConsoleProDebug
{
	public static void Clear()
	{
	}

	public static void LogToFilter(string _1, string _1, Object _1 = null)
	{
		UnityEngine.Debug.Log(_1 + "\nCPAPI:{\"cmd\":\"Filter\", \"name\":\"" + _1 + "\"}", _1);
	}

	public static void LogAsType(string _1, string _1, Object _1 = null)
	{
		UnityEngine.Debug.Log(_1 + "\nCPAPI:{\"cmd\":\"LogType\", \"name\":\"" + _1 + "\"}", _1);
	}

	public static void Watch(string _1, string _1)
	{
		UnityEngine.Debug.Log(_1 + " : " + _1 + "\nCPAPI:{\"cmd\":\"Watch\", \"name\":\"" + _1 + "\"}");
	}

	public static void Search(string _1)
	{
		UnityEngine.Debug.Log("\nCPAPI:{\"cmd\":\"Search\", \"text\":\"" + _1 + "\"}");
	}
}
