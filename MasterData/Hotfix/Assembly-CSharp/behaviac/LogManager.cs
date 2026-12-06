using System;
using System.IO;

namespace behaviac;

public class LogManager : IDisposable
{
	private static LogManager ms_instance;

	public static LogManager Instance
	{
		get
		{
			if (ms_instance == null)
			{
				new LogManager();
			}
			return ms_instance;
		}
	}

	public LogManager()
	{
		ms_instance = this;
	}

	public void Dispose()
	{
		ms_instance = null;
	}

	public void SetLogFilePath(string logFilePath)
	{
	}

	public void Log(Agent pAgent, string btMsg, EActionResult actionResult, LogMode mode)
	{
	}

	public void PLanningClearCache()
	{
	}

	public void Log(Agent pAgent, string typeName, string varName, string value)
	{
	}

	public void Log(Agent pAgent, string btMsg, long time)
	{
	}

	public void Log(LogMode mode, string filterString, string format, params object[] args)
	{
	}

	public void Log(string format, params object[] args)
	{
	}

	public void LogWorkspace(string format, params object[] args)
	{
	}

	public void LogVarValue(Agent pAgent, string name, object value)
	{
	}

	public void Warning(string format, params object[] args)
	{
		Log(LogMode.ELM_log, "warning", format, args);
	}

	public void Error(string format, params object[] args)
	{
		Log(LogMode.ELM_log, "error", format, args);
	}

	public void Flush(Agent pAgent)
	{
	}

	public void Close()
	{
	}

	protected virtual StreamWriter GetFile(Agent pAgent)
	{
		return null;
	}

	private void Output(Agent pAgent, string msg)
	{
	}
}
