using System;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class TimelineEventHelper : MonoBehaviour
{
	private Action<string> OnEventStartAction;

	private Action<string> OnEventEndAction;

	public void RegisterEventStart(Action<string> action)
	{
		OnEventStartAction = action;
	}

	public void RegisterEventEnd(Action<string> action)
	{
		OnEventEndAction = action;
	}

	public void ClearAllEvent()
	{
		OnEventStartAction = null;
		OnEventEndAction = null;
	}

	public void OnEventStart(string eventName)
	{
		OnEventStartAction?.Invoke(eventName);
	}

	public void OnEventEnd(string eventName)
	{
		OnEventEndAction?.Invoke(eventName);
	}
}
