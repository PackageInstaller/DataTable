using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Azur.Gameplay.Log;
using UnityEngine;

namespace AzurEngine.Streamix;

public static class StreamixLogger
{
	private sealed class ModuleLogger : IStreamixLogger
	{
		private readonly string m_ModuleName;

		public bool IsDebugEnabled => Level <= StreamixLogLevel.Debug;

		public bool IsInfoEnabled => Level <= StreamixLogLevel.Info;

		public bool IsWarningEnabled => Level <= StreamixLogLevel.Warning;

		public bool IsErrorEnabled => Level <= StreamixLogLevel.Error;

		public ModuleLogger(string moduleName)
		{
			m_ModuleName = moduleName;
		}

		[MethodImpl((MethodImplOptions)256)]
		public string BuildMsg(string message)
		{
			return $"[F{CurrentFrame:D4}] [{m_ModuleName}] {message}";
		}

		[MethodImpl((MethodImplOptions)256)]
		private void Emit(StreamixLogLevel level, string message)
		{
			string text = BuildMsg(message);
			StreamixLogBuffer.Record(level, m_ModuleName, text);
			if (level != StreamixLogLevel.Warning && level == StreamixLogLevel.Error)
			{
				MJLog.LogError(text, ELogModule.World);
			}
		}

		public void Debug(string message)
		{
			if (IsDebugEnabled)
			{
				Emit(StreamixLogLevel.Debug, message);
			}
		}

		public void Info(string message)
		{
			if (IsInfoEnabled)
			{
				Emit(StreamixLogLevel.Info, message);
			}
		}

		public void Warn(string message)
		{
			if (IsWarningEnabled)
			{
				Emit(StreamixLogLevel.Warning, message);
			}
		}

		public void Error(string message)
		{
			if (IsErrorEnabled)
			{
				Emit(StreamixLogLevel.Error, message);
			}
		}

		public void Debug<T1>(string format, T1 arg1)
		{
			if (IsDebugEnabled)
			{
				string message = string.Format(format, arg1);
				Emit(StreamixLogLevel.Debug, message);
			}
		}

		public void Debug<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			if (IsDebugEnabled)
			{
				string message = string.Format(format, arg1, arg2);
				Emit(StreamixLogLevel.Debug, message);
			}
		}

		public void Debug<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			if (IsDebugEnabled)
			{
				string message = string.Format(format, arg1, arg2, arg3);
				Emit(StreamixLogLevel.Debug, message);
			}
		}

		public void Debug<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			if (IsDebugEnabled)
			{
				string message = string.Format(format, arg1, arg2, arg3, arg4);
				Emit(StreamixLogLevel.Debug, message);
			}
		}

		public void Info<T1>(string format, T1 arg1)
		{
			if (IsInfoEnabled)
			{
				string message = string.Format(format, arg1);
				Emit(StreamixLogLevel.Info, message);
			}
		}

		public void Info<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			if (IsInfoEnabled)
			{
				string message = string.Format(format, arg1, arg2);
				Emit(StreamixLogLevel.Info, message);
			}
		}

		public void Info<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			if (IsInfoEnabled)
			{
				string message = string.Format(format, arg1, arg2, arg3);
				Emit(StreamixLogLevel.Info, message);
			}
		}

		public void Info<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			if (IsInfoEnabled)
			{
				string message = string.Format(format, arg1, arg2, arg3, arg4);
				Emit(StreamixLogLevel.Info, message);
			}
		}

		public void Warn<T1>(string format, T1 arg1)
		{
			if (IsWarningEnabled)
			{
				string message = string.Format(format, arg1);
				Emit(StreamixLogLevel.Warning, message);
			}
		}

		public void Warn<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			if (IsWarningEnabled)
			{
				string message = string.Format(format, arg1, arg2);
				Emit(StreamixLogLevel.Warning, message);
			}
		}

		public void Warn<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			if (IsWarningEnabled)
			{
				string message = string.Format(format, arg1, arg2, arg3);
				Emit(StreamixLogLevel.Warning, message);
			}
		}

		public void Warn<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			if (IsWarningEnabled)
			{
				string message = string.Format(format, arg1, arg2, arg3, arg4);
				Emit(StreamixLogLevel.Warning, message);
			}
		}

		public void Error<T1>(string format, T1 arg1)
		{
			if (IsErrorEnabled)
			{
				string message = string.Format(format, arg1);
				Emit(StreamixLogLevel.Error, message);
			}
		}

		public void Error<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			if (IsErrorEnabled)
			{
				string message = string.Format(format, arg1, arg2);
				Emit(StreamixLogLevel.Error, message);
			}
		}

		public void Error<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			if (IsErrorEnabled)
			{
				string message = string.Format(format, arg1, arg2, arg3);
				Emit(StreamixLogLevel.Error, message);
			}
		}

		public void Error<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			if (IsErrorEnabled)
			{
				string message = string.Format(format, arg1, arg2, arg3, arg4);
				Emit(StreamixLogLevel.Error, message);
			}
		}
	}

	private sealed class NullLogger : IStreamixLogger
	{
		public bool IsDebugEnabled => false;

		public bool IsInfoEnabled => false;

		public bool IsWarningEnabled => false;

		public bool IsErrorEnabled => false;

		public void Debug(string message)
		{
		}

		public void Info(string message)
		{
		}

		public void Warn(string message)
		{
		}

		public void Error(string message)
		{
		}

		public void Debug<T1>(string format, T1 arg1)
		{
		}

		public void Debug<T1, T2>(string format, T1 arg1, T2 arg2)
		{
		}

		public void Debug<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
		}

		public void Debug<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
		}

		public void Info<T1>(string format, T1 arg1)
		{
		}

		public void Info<T1, T2>(string format, T1 arg1, T2 arg2)
		{
		}

		public void Info<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
		}

		public void Info<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
		}

		public void Warn<T1>(string format, T1 arg1)
		{
		}

		public void Warn<T1, T2>(string format, T1 arg1, T2 arg2)
		{
		}

		public void Warn<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
		}

		public void Warn<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
		}

		public void Error<T1>(string format, T1 arg1)
		{
		}

		public void Error<T1, T2>(string format, T1 arg1, T2 arg2)
		{
		}

		public void Error<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
		}

		public void Error<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
		}
	}

	private static StreamixLogLevel s_Level = StreamixLogLevel.Warning;

	internal static int CurrentFrame = 0;

	private static readonly Dictionary<string, IStreamixLogger> s_ModuleLoggers = new Dictionary<string, IStreamixLogger>();

	public static StreamixLogLevel Level
	{
		get
		{
			return s_Level;
		}
		set
		{
			s_Level = value;
		}
	}

	public static IStreamixLogger Register(string moduleName)
	{
		if (string.IsNullOrEmpty(moduleName))
		{
			UnityEngine.Debug.LogError("[StreamixLogger] Register: moduleName is null or empty");
			return new NullLogger();
		}
		if (!s_ModuleLoggers.TryGetValue(moduleName, out var value))
		{
			value = new ModuleLogger(moduleName);
			s_ModuleLoggers.set_Item(moduleName, value);
		}
		return value;
	}
}
