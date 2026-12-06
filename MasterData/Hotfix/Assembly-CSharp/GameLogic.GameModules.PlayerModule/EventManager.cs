using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class EventManager : IDisposable
{
	private static readonly float CLICK_INTERVAL = 0.2f;

	private float nextEventClickTime;

	private float nextClickActionTime;

	private EventManager()
	{
	}

	public void TryExecuteClickAction(List<EventDelegate> onClick)
	{
		if (nextEventClickTime < Time.time)
		{
			nextEventClickTime = Time.time + CLICK_INTERVAL;
			EventDelegate.Execute(onClick);
		}
	}

	public void TryExecuteClickAction(Action action)
	{
		if (nextClickActionTime < Time.time)
		{
			nextClickActionTime = Time.time + CLICK_INTERVAL;
			action?.Invoke();
		}
	}

	public void Dispose()
	{
	}
}
