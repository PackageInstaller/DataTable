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

	public bool Initlize(bool p1, bool p2, string p3, string p4, Action<string, string> p5 = null)
	{
		if (m_inited)
		{
			return true;
		}
		NeedEngineLog = p1;
		NeedFileLog = p2;
		if (p2)
		{
			FileLogger = new FileLogger(p3, p4);
			if (p5 != null)
			{
				FileLogger.EventOnLog += p5;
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

	private void OnEngineLog(string p1, string p2, LogType p3)
	{
		if (DisableEngineLogCallback)
		{
			return;
		}
		switch (p3)
		{
		case LogType.Error:
		case LogType.Assert:
		case LogType.Exception:
			WriteFileLogError(p1, p3 == LogType.Exception);
			if (!string.IsNullOrEmpty(p2))
			{
				WriteFileLogError(p2, p3 == LogType.Exception);
			}
			break;
		case LogType.Log:
			WriteFileLog(p1);
			if (!string.IsNullOrEmpty(p2))
			{
				WriteFileLog(p2);
			}
			break;
		case LogType.Warning:
			WriteFileLogWarning(p1);
			if (!string.IsNullOrEmpty(p2))
			{
				WriteFileLogWarning(p2);
			}
			break;
		}
	}

	public void WriteFileLogError(string p1, bool p2 = false)
	{
		if ((NeedFileLog | p2) && FileLogger != null)
		{
			FileLogger.WriteLog(p1, "ERROR");
		}
	}

	public void WriteFileLogWarning(string p1)
	{
		if (NeedFileLog && FileLogger != null)
		{
			FileLogger.WriteLog(p1, "WARNING");
		}
	}

	public void WriteFileLog(string p1)
	{
		if (NeedFileLog && FileLogger != null)
		{
			FileLogger.WriteLog(p1, "DEBUG");
		}
	}

	public void WriteFileLog(string p1, params object[] p2)
	{
		if (NeedFileLog && FileLogger != null)
		{
			FileLogger.WriteLog("DEBUG", p1, p2);
		}
	}
}
