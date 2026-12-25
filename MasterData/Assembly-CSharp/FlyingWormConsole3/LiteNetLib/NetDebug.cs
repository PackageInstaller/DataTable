using System.Diagnostics;
using UnityEngine;

namespace FlyingWormConsole3.LiteNetLib;

public static class NetDebug
{
	public static INetLogger Logger = null;

	private static readonly object DebugLogLock = new object();

	private static void WriteLogic(NetLogLevel p1, string p2, params object[] p3)
	{
		lock (DebugLogLock)
		{
			if (Logger == null)
			{
				UnityEngine.Debug.Log(string.Format(p2, p3));
			}
			else
			{
				Logger.WriteNet(p1, p2, p3);
			}
		}
	}

	[Conditional("DEBUG_MESSAGES")]
	internal static void Write(string p1, params object[] p2)
	{
		WriteLogic(NetLogLevel.Trace, p1, p2);
	}

	[Conditional("DEBUG_MESSAGES")]
	internal static void Write(NetLogLevel p1, string p2, params object[] p3)
	{
		WriteLogic(p1, p2, p3);
	}

	[Conditional("DEBUG_MESSAGES")]
	[Conditional("DEBUG")]
	internal static void WriteForce(string p1, params object[] p2)
	{
		WriteLogic(NetLogLevel.Trace, p1, p2);
	}

	[Conditional("DEBUG_MESSAGES")]
	[Conditional("DEBUG")]
	internal static void WriteForce(NetLogLevel p1, string p2, params object[] p3)
	{
		WriteLogic(p1, p2, p3);
	}

	internal static void WriteError(string p1, params object[] p2)
	{
		WriteLogic(NetLogLevel.Error, p1, p2);
	}
}
