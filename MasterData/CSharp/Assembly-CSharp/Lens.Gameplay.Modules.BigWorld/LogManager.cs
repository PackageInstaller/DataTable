using System;
using System.Collections.Generic;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class LogManager : Singleton<LogManager>
{
	public enum ELogType
	{
		Info,
		Warning,
		Error
	}

	public enum ELogInfo
	{
		Default,
		Element,
		Behavior,
		State,
		LuaDispatch
	}

	public delegate void LogHandler(ELogType type, string value, ELogInfo info);

	public LogHandler logHandler;

	private List<string> m_marks = new List<string>(1);

	public override void Dispose()
	{
		logHandler = null;
		base.Dispose();
	}

	public static void Register(LogHandler handler)
	{
		if (Singleton<LogManager>.p_instance != null)
		{
			Singleton<LogManager>.p_instance.logHandler = handler;
		}
	}

	public static void SetMarks(List<string> marks)
	{
		Singleton<LogManager>.p_instance.m_marks = marks;
	}

	public static void Filter(string value, string mark, ELogInfo type = ELogInfo.Default)
	{
		if (Macro.log && Singleton<LogManager>.p_instance.m_marks.Contains(mark))
		{
			Log(value, type);
		}
	}

	public static void Log(string value, ELogInfo info = ELogInfo.Default)
	{
		Singleton<LogManager>.p_instance?.logHandler?.Invoke(ELogType.Info, value, info);
	}

	public static void Warning(string value, ELogInfo info = ELogInfo.Default)
	{
		Singleton<LogManager>.p_instance?.logHandler?.Invoke(ELogType.Warning, value, info);
	}

	public static void LogError(string value, ELogInfo info = ELogInfo.Default)
	{
		Singleton<LogManager>.p_instance?.logHandler?.Invoke(ELogType.Error, value, info);
	}

	public static void LogException(string msg, Exception e)
	{
		if (!string.IsNullOrEmpty(msg))
		{
			Singleton<LogManager>.p_instance?.logHandler?.Invoke(ELogType.Error, msg, ELogInfo.Default);
		}
		Debug.LogException(e);
	}

	public static void Assert(bool result, string value = null)
	{
		if (!result)
		{
			LogError(value);
		}
	}
}
