using System;
using System.Collections;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Framework.Helper;
using UnityEngine;

public class Debug
{
	public static bool ForceCloseLog = false;

	private const string ConditionalSymbol = "DEBUG_LOG";

	private const string ConditionalSymbolEditor = "UNITY_EDITOR";

	private const int LogMaxLength = 10000;

	private static Regex reg = new Regex("(System\\.|Collections\\.|Generic\\.|UnityEngine\\.|UnityEditor\\.|Reflection\\.|`\\d+)");

	public static bool developerConsoleVisible
	{
		get
		{
			return UnityEngine.Debug.developerConsoleVisible;
		}
		set
		{
			UnityEngine.Debug.developerConsoleVisible = value;
		}
	}

	public static bool isDebugBuild => UnityEngine.Debug.isDebugBuild;

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration, bool depthTest)
	{
		UnityEngine.Debug.DrawLine(start, end, color, duration, depthTest);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration)
	{
		UnityEngine.Debug.DrawLine(start, end, color, duration);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void DrawLine(Vector3 start, Vector3 end, Color color)
	{
		UnityEngine.Debug.DrawLine(start, end, color);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void DrawLine(Vector3 start, Vector3 end)
	{
		UnityEngine.Debug.DrawLine(start, end);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration)
	{
		UnityEngine.Debug.DrawRay(start, dir, color, duration);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void DrawRay(Vector3 start, Vector3 dir, Color color)
	{
		UnityEngine.Debug.DrawRay(start, dir, color);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void DrawRay(Vector3 start, Vector3 dir)
	{
		UnityEngine.Debug.DrawRay(start, dir);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration, bool depthTest)
	{
		UnityEngine.Debug.DrawRay(start, dir, color, duration, depthTest);
	}

	public static void Break()
	{
		UnityEngine.Debug.Break();
	}

	public static void DebugBreak()
	{
		UnityEngine.Debug.DebugBreak();
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void LogCritical(object message)
	{
		if (!ForceCloseLog)
		{
			UnityEngine.Debug.LogError(ToStringCutOff(message));
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void Log(object message)
	{
		if (!ForceCloseLog)
		{
			UnityEngine.Debug.Log(ToStringCutOff(message));
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void Log(object message, UnityEngine.Object context)
	{
		if (!ForceCloseLog)
		{
			UnityEngine.Debug.Log(ToStringCutOff(message), context);
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void LogFormat(string format, params object[] args)
	{
		UnityEngine.Debug.Log(ToStringCutOff(string.Format(format, args)));
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void LogFormat(UnityEngine.Object context, string format, params object[] args)
	{
		UnityEngine.Debug.Log(ToStringCutOff(string.Format(format, args)), context);
	}

	public static void LogError(object message)
	{
		if (!ForceCloseLog)
		{
			UnityEngine.Debug.LogError(ToStringCutOff(message));
		}
	}

	public static void LogError(object message, UnityEngine.Object context)
	{
		if (!ForceCloseLog)
		{
			UnityEngine.Debug.LogError(ToStringCutOff(message), context);
		}
	}

	public static void LogErrorFormat(string format, params object[] args)
	{
		UnityEngine.Debug.LogError(ToStringCutOff(string.Format(format, args)));
	}

	public static void LogErrorFormat(UnityEngine.Object context, string format, params object[] args)
	{
		UnityEngine.Debug.LogError(ToStringCutOff(string.Format(format, args)), context);
	}

	public static void ClearDeveloperConsole()
	{
		UnityEngine.Debug.ClearDeveloperConsole();
	}

	public static void LogException(Exception exception)
	{
		UnityEngine.Debug.LogException(exception);
	}

	public static void LogException(Exception exception, UnityEngine.Object context)
	{
		UnityEngine.Debug.LogException(exception, context);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void LogWarning(object message)
	{
		if (!ForceCloseLog)
		{
			UnityEngine.Debug.LogWarning(ToStringCutOff(message));
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void LogWarning(object message, UnityEngine.Object context)
	{
		if (!ForceCloseLog)
		{
			UnityEngine.Debug.LogWarning(ToStringCutOff(message), context);
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void LogWarningFormat(string format, params object[] args)
	{
		UnityEngine.Debug.LogWarning(ToStringCutOff(string.Format(format, args)));
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void LogWarningFormat(UnityEngine.Object context, string format, params object[] args)
	{
		UnityEngine.Debug.LogWarning(ToStringCutOff(string.Format(format, args)), context);
	}

	public static void Assert(bool condition)
	{
		if (!condition)
		{
			throw new UnityException("Assertion failed");
		}
	}

	public static void Assert(bool condition, UnityEngine.Object context)
	{
		if (!condition)
		{
			throw new UnityException("Assertion failed");
		}
	}

	public static void Assert(bool condition, object message)
	{
		if (!condition)
		{
			throw new UnityException(ToString(message));
		}
	}

	public static void Assert(bool condition, string message)
	{
		if (!condition)
		{
			throw new UnityException(message);
		}
	}

	public static void Assert(bool condition, object message, UnityEngine.Object context)
	{
		if (!condition)
		{
			throw new UnityException(ToString(message));
		}
	}

	public static void Assert(bool condition, string message, UnityEngine.Object context)
	{
		if (!condition)
		{
			throw new UnityException(message);
		}
	}

	public static void AssertFormat(bool condition, string format, params object[] args)
	{
		if (!condition)
		{
			throw new UnityException(string.Format(format, args));
		}
	}

	public static void AssertFormat(bool condition, UnityEngine.Object context, string format, params object[] args)
	{
		if (!condition)
		{
			throw new UnityException(string.Format(format, args));
		}
	}

	public static void LogAssertion(object message)
	{
		throw new UnityException(ToString(message));
	}

	public static void LogAssertion(object message, UnityEngine.Object context)
	{
		throw new UnityException(ToString(message));
	}

	public static void LogAssertionFormat(string format, params object[] args)
	{
		throw new UnityException(string.Format(format, args));
	}

	public static void LogAssertionFormat(UnityEngine.Object context, string format, params object[] args)
	{
		throw new UnityException(string.Format(format, args));
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void LogDump(object message)
	{
		UnityEngine.Debug.Log(ToLogDump(message));
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void Log(params object[] message)
	{
		if (!ForceCloseLog)
		{
			UnityEngine.Debug.Log(ToString(message));
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void CombatLog(params object[] message)
	{
		if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().showCombatLog)
		{
			UnityEngine.Debug.Log("<color=yellow><b>[COMBAT]</b></color><color=lime>" + ToString(message) + "</color>");
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG_LOG")]
	public static void LogWarning(params object[] message)
	{
		if (!ForceCloseLog)
		{
			UnityEngine.Debug.LogWarning(ToString(message));
		}
	}

	public static void LogError(params object[] message)
	{
		if (!ForceCloseLog)
		{
			UnityEngine.Debug.LogError(ToString(message));
		}
	}

	private static string ToStringCutOff(object obj)
	{
		StringBuilder stringBuilder = new StringBuilder(ToString(obj));
		if (10000 < stringBuilder.Length)
		{
			stringBuilder.Length = 10000;
		}
		return stringBuilder.ToString();
	}

	private static string ToString(object obj)
	{
		if (obj == null)
		{
			return "<color=red>null</color>";
		}
		return reg.Replace(obj.ToString(), string.Empty);
	}

	private static string ToString(params object[] objects)
	{
		if (objects.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2 = objects.Length;
		foreach (object obj in objects)
		{
			stringBuilder.Append(ToString(obj));
			if (++num < num2)
			{
				stringBuilder.Append((!(obj is string)) ? ", " : " ");
			}
		}
		if (10000 < stringBuilder.Length)
		{
			stringBuilder.Length = 10000;
		}
		return stringBuilder.ToString();
	}

	private static string ToLogDump(object obj)
	{
		StringBuilder stringBuilder = AppendLogDump(new StringBuilder(), obj);
		if (10000 < stringBuilder.Length)
		{
			stringBuilder.Length = 10000;
		}
		return stringBuilder.ToString();
	}

	private static StringBuilder AppendLogDump(StringBuilder sb, IDictionary objects, int depth = 0)
	{
		if (3 < depth)
		{
			sb.Append(ToString(objects));
			return sb;
		}
		sb.Append("{ ");
		int num = 0;
		int count = objects.Keys.Count;
		foreach (object key in objects.Keys)
		{
			sb.AppendFormat("\"{0}\": ", ToString(key));
			AppendLogDump(sb, objects.get_Item(key), depth + 1);
			if (++num < count)
			{
				sb.Append(", ");
			}
		}
		sb.Append(" }");
		return sb;
	}

	private static StringBuilder AppendLogDump(StringBuilder sb, ICollection objects, int depth = 0)
	{
		if (3 < depth)
		{
			sb.Append(ToString(objects));
			return sb;
		}
		int num = 0;
		int count = objects.Count;
		sb.Append("[ ");
		foreach (object @object in objects)
		{
			AppendLogDump(sb, @object, depth + 1);
			if (++num < count)
			{
				sb.Append(", ");
			}
		}
		sb.Append(" ]");
		return sb;
	}

	private static StringBuilder AppendLogDump(StringBuilder sb, object obj, int depth = 0)
	{
		if (obj == null)
		{
			sb.Append("<color=red>null</color>");
		}
		else if (obj is string)
		{
			sb.Append($"\"{obj}\"");
		}
		else if (depth <= 3 && obj is IDictionary)
		{
			AppendLogDump(sb, obj as IDictionary, depth);
		}
		else if (depth <= 3 && obj is ICollection)
		{
			AppendLogDump(sb, obj as ICollection, depth);
		}
		else
		{
			sb.Append(ToString(obj));
		}
		return sb;
	}
}
