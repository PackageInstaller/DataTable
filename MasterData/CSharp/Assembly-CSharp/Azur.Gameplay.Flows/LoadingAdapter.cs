using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.Flows;

public class LoadingAdapter
{
	private static LuaFunction m_SetLoadingUIVisible;

	private static LuaFunction m_SyncLoadingProgress;

	private static Dictionary<string, Action<float>> m_ProgressEvents = new Dictionary<string, Action<float>>();

	private static int m_SuppressShowCount;

	private const int DiagnosticHistoryCapacity = 16;

	private static readonly Queue<string> m_DiagnosticHistory = new Queue<string>(16);

	private static bool m_LastRequestedVisible;

	private static int m_LastRequestedType;

	private static float m_LastRequestTime;

	internal static bool DiagnosticLastRequestedVisible => m_LastRequestedVisible;

	internal static int DiagnosticLastRequestedType => m_LastRequestedType;

	internal static float DiagnosticLastRequestAge => Mathf.Max(0f, Time.realtimeSinceStartup - m_LastRequestTime);

	internal static string[] GetDiagnosticHistory()
	{
		return m_DiagnosticHistory.ToArray();
	}

	public static void SetLuaMediator(LuaTable mediator)
	{
		m_SetLoadingUIVisible = mediator.Get<LuaFunction>("setLoadingUIVisible");
		m_SyncLoadingProgress = mediator.Get<LuaFunction>("syncLoadingProgress");
	}

	public static void SetLoadingUIVisible(bool visible, int type = 0)
	{
		RecordDiagnosticRequest(visible, type);
		if ((!visible || m_SuppressShowCount <= 0) && (!visible || type != 4))
		{
			m_SetLoadingUIVisible.Action(visible, type);
		}
	}

	private static void RecordDiagnosticRequest(bool visible, int type)
	{
		m_LastRequestedVisible = visible;
		m_LastRequestedType = type;
		m_LastRequestTime = Time.realtimeSinceStartup;
		if (m_DiagnosticHistory.Count >= 16)
		{
			m_DiagnosticHistory.Dequeue();
		}
		m_DiagnosticHistory.Enqueue($"{DateTime.Now:HH:mm:ss.fff} request visible={visible}, type={type}, suppress={m_SuppressShowCount}");
	}

	private static async UniTaskVoid TimeoutFallback(UniTaskCompletionSource tcs, float timeoutSeconds)
	{
		await UniTask.Delay((int)(timeoutSeconds * 1000f));
		tcs.TrySetResult();
	}

	public static void PushSuppressLoadingShow()
	{
		m_SuppressShowCount++;
	}

	public static void PopSuppressLoadingShow()
	{
		m_SuppressShowCount--;
		if (m_SuppressShowCount < 0)
		{
			m_SuppressShowCount = 0;
		}
	}

	public static void AddLoadingProgressEvent(string name, Action<float> action)
	{
		if (m_ProgressEvents.TryGetValue(name, out var _))
		{
			m_ProgressEvents.set_Item(name, action);
		}
		else
		{
			m_ProgressEvents.Add(name, action);
		}
	}

	public static void RemoveLoadingProgressEvent(string name, Action<float> action)
	{
		if (m_ProgressEvents.TryGetValue(name, out var _))
		{
			m_ProgressEvents.Remove(name);
		}
	}

	public static void SyncLoadingProgress(float progress)
	{
		m_SyncLoadingProgress.Action(progress);
		foreach (KeyValuePair<string, Action<float>> progressEvent in m_ProgressEvents)
		{
			progressEvent.Value(progress);
		}
	}
}
