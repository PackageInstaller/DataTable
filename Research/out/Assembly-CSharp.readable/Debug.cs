using System.Diagnostics;
using System.Text;
using System.Threading;
using BlackJack.BJFramework.Runtime.Log;
using UnityEngine;

public static class Debug
{
	public static bool m_disableLog;

	public static bool s_enableOptimizeLogParams;

	public static bool s_enableEngineLogErrorReceive;

	public static Thread m_mainThread;

	[Conditional("UNITY_EDITOR")]
	public static void DisableLogInEditor(bool p1)
	{
		DisableLog(p1);
	}

	public static void DisableLog(bool p1)
	{
		m_disableLog = p1;
	}

	[Conditional("UNITY_EDITOR")]
	public static void LogHotReload(string p1)
	{
		Log("HotReload " + p1);
	}

	public static void Log(string p1)
	{
		if (!m_disableLog && !string.IsNullOrEmpty(p1) && m_mainThread != null && LogManager.Instance != null)
		{
			LogManager.Instance.WriteFileLog(p1);
		}
	}

	public static void Log(params object[] p1)
	{
		if (!m_disableLog)
		{
			if (!s_enableOptimizeLogParams)
			{
				Log(ParamListToString(p1));
			}
			else if (LogManager.Instance != null)
			{
				LogManager.Instance.WriteFileLog(";\t", p1);
			}
		}
	}

	public static void LogWarning(string p1)
	{
		if (!m_disableLog && !string.IsNullOrEmpty(p1) && m_mainThread != null && LogManager.Instance != null)
		{
			LogManager.Instance.WriteFileLogWarning(p1);
		}
	}

	public static void LogWarning(params object[] p1)
	{
		LogWarning(ParamListToString(p1));
	}

	public static void LogWarningFormat(string p1, params object[] p2)
	{
		LogWarning(string.Format(p1, p2));
	}

	public static void LogError(string p1)
	{
		if (m_disableLog || string.IsNullOrEmpty(p1))
		{
			return;
		}
		if (m_mainThread == null || LogManager.Instance == null)
		{
			UnityEngine.Debug.LogError(p1);
		}
		else if (s_enableEngineLogErrorReceive)
		{
			if (LogManager.Instance.NeedEngineLog && Thread.CurrentThread == m_mainThread)
			{
				UnityEngine.Debug.LogError(p1);
			}
			else
			{
				LogManager.Instance.WriteFileLogError(p1);
			}
		}
		else
		{
			LogManager.Instance.WriteFileLogError(p1);
		}
	}

	public static void LogError(params object[] p1)
	{
		LogError(ParamListToString(p1));
	}

	public static void LogErrorFormat(string p1, params object[] p2)
	{
		LogError(string.Format(p1, p2));
	}

	public static void Assert(bool p1, string p2)
	{
		if (!p1 && (m_mainThread == null || Thread.CurrentThread == m_mainThread))
		{
			LogError(p2);
		}
	}

	public static void Assert(bool p1, params object[] p2)
	{
		if (!p1 && (m_mainThread == null || Thread.CurrentThread == m_mainThread))
		{
			LogError(p2);
		}
	}

	public static void WriteLine(string p1)
	{
		Log(p1);
	}

	public static void WriteLine(params object[] p1)
	{
		Log(p1);
	}

	public static void SystemLogException(params object[] p1)
	{
		LogError(p1);
	}

	public static void Break()
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.Break();
		}
	}

	private static string ParamListToString(object[] p1)
	{
		if (p1 == null || p1.Length == 0)
		{
			return "";
		}
		if (p1.Length == 1)
		{
			return p1[0].ToString();
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < p1.Length; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(";\t");
			}
			if (p1[i] != null)
			{
				stringBuilder.Append(p1[i]);
			}
			else
			{
				stringBuilder.Append("NULL_PARAM");
			}
		}
		return stringBuilder.ToString();
	}

	public static void DrawLine(Vector3 p1, Vector3 p2, Color p3, float p4, bool p5)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawLine(p1, p2, p3, p4, p5);
		}
	}

	public static void DrawLine(Vector3 p1, Vector3 p2, Color p3, float p4)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawLine(p1, p2, p3, p4);
		}
	}

	public static void DrawLine(Vector3 p1, Vector3 p2, Color p3)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawLine(p1, p2, p3);
		}
	}

	public static void DrawLine(Vector3 p1, Vector3 p2)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawLine(p1, p2);
		}
	}

	public static void DrawRay(Vector3 p1, Vector3 p2, Color p3, float p4, bool p5)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawRay(p1, p2, p3, p4, p5);
		}
	}

	public static void DrawRay(Vector3 p1, Vector3 p2, Color p3)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawRay(p1, p2, p3);
		}
	}

	public static void DrawRay(Vector3 p1, Vector3 p2)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawRay(p1, p2);
		}
	}

	public static void DrawRay(Vector3 p1, Vector3 p2, Color p3, float p4)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawRay(p1, p2, p3);
		}
	}
}
