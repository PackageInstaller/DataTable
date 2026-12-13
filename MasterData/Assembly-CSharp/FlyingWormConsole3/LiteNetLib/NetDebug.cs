using System.Diagnostics;
using UnityEngine;

namespace FlyingWormConsole3.LiteNetLib;

public static class NetDebug
{
	public static INetLogger Logger = null;

	private static readonly object DebugLogLock = new object();

	private static void WriteLogic(NetLogLevel _1, string _1, params object[] _1)
	{
		lock (DebugLogLock)
		{
			if (Logger == null)
			{
				UnityEngine.Debug.Log(string.Format(_1, _1));
			}
			else
			{
				Logger.WriteNet(_1, _1, _1);
			}
		}
	}

	[Conditional("DEBUG_MESSAGES")]
	internal static void Write(string _1, params object[] _1)
	{
		WriteLogic(NetLogLevel.Trace, _1, _1);
	}

	[Conditional("DEBUG_MESSAGES")]
	internal static void Write(NetLogLevel _1, string _1, params object[] _1)
	{
		WriteLogic(_1, _1, _1);
	}

	[Conditional("DEBUG_MESSAGES")]
	[Conditional("DEBUG")]
	internal static void WriteForce(string _1, params object[] _1)
	{
		WriteLogic(NetLogLevel.Trace, _1, _1);
	}

	[Conditional("DEBUG_MESSAGES")]
	[Conditional("DEBUG")]
	internal static void WriteForce(NetLogLevel _1, string _1, params object[] _1)
	{
		WriteLogic(_1, _1, _1);
	}

	internal static void WriteError(string _1, params object[] _1)
	{
		WriteLogic(NetLogLevel.Error, _1, _1);
	}
}
