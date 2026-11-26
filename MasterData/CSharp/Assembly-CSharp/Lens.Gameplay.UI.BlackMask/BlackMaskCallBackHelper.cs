using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.UI.BlackMask;

public class BlackMaskCallBackHelper
{
	public enum Stage
	{
		PlayRequested,
		Activated,
		FadeInComplete,
		LoadComplete,
		CloseRequested,
		Closed,
		Interrupted,
		ChainExpected,
		ChainTimeout,
		ForceCloseAll,
		Count
	}

	private static readonly List<Action<BlackMaskRecord>>[] s_Listeners;

	private static readonly List<Action<BlackMaskRecord>>[] s_OnceListeners;

	private static readonly List<Action<BlackMaskRecord>> s_InvokeBuffer;

	static BlackMaskCallBackHelper()
	{
		s_InvokeBuffer = new List<Action<BlackMaskRecord>>();
		int num = 10;
		s_Listeners = new List<Action<BlackMaskRecord>>[num];
		s_OnceListeners = new List<Action<BlackMaskRecord>>[num];
		for (int i = 0; i < num; i++)
		{
			s_Listeners[i] = new List<Action<BlackMaskRecord>>();
			s_OnceListeners[i] = new List<Action<BlackMaskRecord>>();
		}
	}

	public static void Register(Stage stage, Action<BlackMaskRecord> callback)
	{
		s_Listeners[(int)stage].Add(callback);
	}

	public static void RegisterOnce(Stage stage, Action<BlackMaskRecord> callback)
	{
		s_OnceListeners[(int)stage].Add(callback);
	}

	public static void Unregister(Stage stage, Action<BlackMaskRecord> callback)
	{
		s_Listeners[(int)stage].Remove(callback);
	}

	public static void Invoke(Stage stage, BlackMaskRecord record)
	{
		if (record == null)
		{
			return;
		}
		List<Action<BlackMaskRecord>> list = s_Listeners[(int)stage];
		if (list.Count > 0)
		{
			s_InvokeBuffer.AddRange(list);
			for (int i = 0; i < s_InvokeBuffer.Count; i++)
			{
				try
				{
					s_InvokeBuffer.get_Item(i)?.Invoke(record);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
			s_InvokeBuffer.Clear();
		}
		List<Action<BlackMaskRecord>> list2 = s_OnceListeners[(int)stage];
		if (list2.Count <= 0)
		{
			return;
		}
		s_InvokeBuffer.AddRange(list2);
		list2.Clear();
		for (int j = 0; j < s_InvokeBuffer.Count; j++)
		{
			try
			{
				s_InvokeBuffer.get_Item(j)?.Invoke(record);
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
		}
		s_InvokeBuffer.Clear();
	}

	public static void Clear(Stage stage)
	{
		s_Listeners[(int)stage].Clear();
		s_OnceListeners[(int)stage].Clear();
	}

	public static void ClearAll()
	{
		for (int i = 0; i < 10; i++)
		{
			s_Listeners[i].Clear();
			s_OnceListeners[i].Clear();
		}
	}
}
