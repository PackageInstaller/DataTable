using System;
using UnityEngine;

namespace UniRx.Diagnostics;

public class UnityDebugSink : IObserver<LogEntry>
{
	public void OnCompleted()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void OnError(Exception error)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void OnNext(LogEntry value)
	{
		object context = value.Context;
		switch (value.LogType)
		{
		case LogType.Error:
			if (context == null)
			{
				Debug.LogError(value.Message);
			}
			else
			{
				Debug.LogError(value.Message, value.Context);
			}
			break;
		case LogType.Exception:
			if (context == null)
			{
				Debug.LogException(value.Exception);
			}
			else
			{
				Debug.LogException(value.Exception, value.Context);
			}
			break;
		case LogType.Log:
			if (context == null)
			{
				Debug.Log(value.Message);
			}
			else
			{
				Debug.Log(value.Message, value.Context);
			}
			break;
		case LogType.Warning:
			if (context == null)
			{
				Debug.LogWarning(value.Message);
			}
			else
			{
				Debug.LogWarning(value.Message, value.Context);
			}
			break;
		case LogType.Assert:
			break;
		}
	}
}
