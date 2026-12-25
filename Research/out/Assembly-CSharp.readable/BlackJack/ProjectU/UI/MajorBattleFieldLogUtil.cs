using System.Diagnostics;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class MajorBattleFieldLogUtil
{
	public static void LogRelease(string p1, LogType p2 = LogType.Log)
	{
		WriteLog(p1, p2);
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogDebug(string p1, LogType p2 = LogType.Log)
	{
	}

	private static void WriteLog(string p1, LogType p2)
	{
		switch (p2)
		{
		case LogType.Error:
			Debug.LogError(p1);
			break;
		case LogType.Warning:
			Debug.LogWarning(p1);
			break;
		default:
			Debug.Log(p1);
			break;
		}
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogScrollStarted(string p1, Vector2 p2, Vector2 p3, bool p4)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogScrollSkipped(string p1)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogScrollCompleted(string p1, Vector2 p2)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogEnemyEnter(int p1, int p2)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogBubbleMissing(int p1, int p2, int p3, int p4, MajorBattleFieldPresentationEvaluation p5)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogPresentation(MajorBattleFieldPresentationEvaluation p1, int p2, int p3, bool p4, bool p5, int p6)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogBubbleQueued(int p1, ConfigDataMajorBattleFieldPresentationInfo p2, int p3, int p4, int p5, float p6)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogBubbleDequeued(int p1, int p2, int p3)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogBubbleCleared(int p1, Task.TaskState p2, int p3)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogBubbleSelection(int p1, int p2, int p3, int p4, bool p5)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogBubbleShown(ConfigDataMajorBattleFieldPresentationInfo p1, int p2, Transform p3, Text p4, Image p5)
	{
	}
}
