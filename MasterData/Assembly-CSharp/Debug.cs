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
	public static void DisableLogInEditor(bool _1)
	{
		DisableLog(_1);
	}

	public static void DisableLog(bool _1)
	{
		m_disableLog = _1;
	}

	[Conditional("UNITY_EDITOR")]
	public static void LogHotReload(string _1)
	{
		Log("HotReload " + _1);
	}

	public static void Log(string _1)
	{
		if (!m_disableLog && !string.IsNullOrEmpty(_1) && m_mainThread != null && LogManager.Instance != null)
		{
			LogManager.Instance.WriteFileLog(_1);
		}
	}

	public static void Log(params object[] _1)
	{
		if (!m_disableLog)
		{
			if (!s_enableOptimizeLogParams)
			{
				Log(ParamListToString(_1));
			}
			else if (LogManager.Instance != null)
			{
				LogManager.Instance.WriteFileLog(";\t", _1);
			}
		}
	}

	public static void LogWarning(string _1)
	{
		if (!m_disableLog && !string.IsNullOrEmpty(_1) && m_mainThread != null && LogManager.Instance != null)
		{
			LogManager.Instance.WriteFileLogWarning(_1);
		}
	}

	public static void LogWarning(params object[] _1)
	{
		LogWarning(ParamListToString(_1));
	}

	public static void LogWarningFormat(string _1, params object[] _1)
	{
		LogWarning(string.Format(_1, _1));
	}

	public static void LogError(string _1)
	{
		if (m_disableLog || string.IsNullOrEmpty(_1))
		{
			return;
		}
		if (m_mainThread == null || LogManager.Instance == null)
		{
			UnityEngine.Debug.LogError(_1);
		}
		else if (s_enableEngineLogErrorReceive)
		{
			if (LogManager.Instance.NeedEngineLog && Thread.CurrentThread == m_mainThread)
			{
				UnityEngine.Debug.LogError(_1);
			}
			else
			{
				LogManager.Instance.WriteFileLogError(_1);
			}
		}
		else
		{
			LogManager.Instance.WriteFileLogError(_1);
		}
	}

	public static void LogError(params object[] _1)
	{
		LogError(ParamListToString(_1));
	}

	public static void LogErrorFormat(string _1, params object[] _1)
	{
		LogError(string.Format(_1, _1));
	}

	public static void Assert(bool _1, string _1)
	{
		if (!_1 && (m_mainThread == null || Thread.CurrentThread == m_mainThread))
		{
			LogError(_1);
		}
	}

	public static void Assert(bool _1, params object[] _1)
	{
		if (!_1 && (m_mainThread == null || Thread.CurrentThread == m_mainThread))
		{
			LogError(_1);
		}
	}

	public static void WriteLine(string _1)
	{
		Log(_1);
	}

	public static void WriteLine(params object[] _1)
	{
		Log(_1);
	}

	public static void SystemLogException(params object[] _1)
	{
		LogError(_1);
	}

	public static void Break()
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.Break();
		}
	}

	private static string ParamListToString(object[] _1)
	{
		if (_1 == null || _1.Length == 0)
		{
			return "";
		}
		if (_1.Length == 1)
		{
			return _1[0].ToString();
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < _1.Length; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(";\t");
			}
			if (_1[i] != null)
			{
				stringBuilder.Append(_1[i]);
			}
			else
			{
				stringBuilder.Append("NULL_PARAM");
			}
		}
		return stringBuilder.ToString();
	}

	public static void DrawLine(Vector3 _1, Vector3 _1, Color _1, float _1, bool _1)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawLine(_1, _1, _1, _1, _1);
		}
	}

	public static void DrawLine(Vector3 _1, Vector3 _1, Color _1, float _1)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawLine(_1, _1, _1, _1);
		}
	}

	public static void DrawLine(Vector3 _1, Vector3 _1, Color _1)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawLine(_1, _1, _1);
		}
	}

	public static void DrawLine(Vector3 _1, Vector3 _1)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawLine(_1, _1);
		}
	}

	public static void DrawRay(Vector3 _1, Vector3 _1, Color _1, float _1, bool _1)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawRay(_1, _1, _1, _1, _1);
		}
	}

	public static void DrawRay(Vector3 _1, Vector3 _1, Color _1)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawRay(_1, _1, _1);
		}
	}

	public static void DrawRay(Vector3 _1, Vector3 _1)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawRay(_1, _1);
		}
	}

	public static void DrawRay(Vector3 _1, Vector3 _1, Color _1, float _1)
	{
		if (m_mainThread == null || Thread.CurrentThread == m_mainThread)
		{
			UnityEngine.Debug.DrawRay(_1, _1, _1);
		}
	}
}
