using System;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.Log;

public class LogManager
{
	private static LogManager m_instance;

	private bool m_inited;

	public bool NeedFileLog;

	public bool NeedEngineLog = true;

	public bool DisableEngineLogCallback;

	public static LogManager Instance => m_instance;

	public FileLogger FileLogger { get; private set; }

	private LogManager()
	{
	}

	public static LogManager CreateLogManager()
	{
		if (m_instance == null)
		{
			m_instance = new LogManager();
		}
		return m_instance;
	}

	public bool Initlize(bool _1, bool _1, string _1, string _1, Action<string, string> _1 = null)
	{
		if (m_inited)
		{
			return true;
		}
		NeedEngineLog = _1;
		NeedFileLog = _1;
		if (_1)
		{
			FileLogger = new FileLogger(_1, _1);
			if (_1 != null)
			{
				FileLogger.EventOnLog += _1;
			}
		}
		Application.logMessageReceived += OnEngineLog;
		m_inited = true;
		return true;
	}

	public void Uninitlize()
	{
		Application.logMessageReceived -= OnEngineLog;
		if (FileLogger != null)
		{
			FileLogger.Close();
			FileLogger = null;
		}
		m_instance = null;
	}

	public void Tick()
	{
		if (FileLogger != null)
		{
			FileLogger.FlushLogToStream();
		}
	}

	private void OnEngineLog(string _1, string _1, LogType _1)
	{
		if (DisableEngineLogCallback)
		{
			return;
		}
		switch (_1)
		{
		case LogType.Error:
		case LogType.Assert:
		case LogType.Exception:
			WriteFileLogError(_1, _1 == LogType.Exception);
			if (!string.IsNullOrEmpty(_1))
			{
				WriteFileLogError(_1, _1 == LogType.Exception);
			}
			break;
		case LogType.Log:
			WriteFileLog(_1);
			if (!string.IsNullOrEmpty(_1))
			{
				WriteFileLog(_1);
			}
			break;
		case LogType.Warning:
			WriteFileLogWarning(_1);
			if (!string.IsNullOrEmpty(_1))
			{
				WriteFileLogWarning(_1);
			}
			break;
		}
	}

	public void WriteFileLogError(string _1, bool _1 = false)
	{
		if ((NeedFileLog | _1) && FileLogger != null)
		{
			FileLogger.WriteLog(_1, "ERROR");
		}
	}

	public void WriteFileLogWarning(string _1)
	{
		if (NeedFileLog && FileLogger != null)
		{
			FileLogger.WriteLog(_1, "WARNING");
		}
	}

	public void WriteFileLog(string _1)
	{
		if (NeedFileLog && FileLogger != null)
		{
			FileLogger.WriteLog(_1, "DEBUG");
		}
	}

	public void WriteFileLog(string _1, params object[] _1)
	{
		if (NeedFileLog && FileLogger != null)
		{
			FileLogger.WriteLog("DEBUG", _1, _1);
		}
	}
}
