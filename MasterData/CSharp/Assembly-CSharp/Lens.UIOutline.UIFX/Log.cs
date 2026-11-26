using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Lens.UIOutline.UIFX;

internal static class Log
{
	private static int _lastFrameLog = -1;

	private static string _lastCaller;

	private static string _lastMessage;

	[MethodImpl((MethodImplOptions)8)]
	[Conditional("UIFX_LOG")]
	internal static void LOG(string message, UnityEngine.Object obj = null, LogType type = LogType.Log, [CallerMemberName] string callerName = "")
	{
		if (Time.frameCount != _lastFrameLog)
		{
			_lastFrameLog = Time.frameCount;
			_lastCaller = string.Empty;
			_lastMessage = string.Empty;
		}
		if (obj == null)
		{
			StackTrace stackTrace = new StackTrace(1, fNeedFileInfo: false);
			if (stackTrace != null)
			{
				StackFrame frame = stackTrace.GetFrame(0);
				if (frame != null)
				{
					Type declaringType = frame.GetMethod().DeclaringType;
					if (declaringType != null)
					{
						callerName = declaringType.Name + "::" + callerName;
					}
				}
			}
		}
		else
		{
			callerName = obj.GetType().Name + "::" + callerName;
		}
		callerName += "()";
		if (callerName == _lastCaller)
		{
			callerName = string.Empty;
		}
		else
		{
			_lastCaller = callerName;
		}
		_lastMessage = message;
		callerName = callerName.PadRight(48).Substring(0, 48);
		_ = $"{callerName} <color=white>{message}</color>";
	}
}
