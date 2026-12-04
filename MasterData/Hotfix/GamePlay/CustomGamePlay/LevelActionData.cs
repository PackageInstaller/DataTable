using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class LevelActionData
{
	protected string eventName;

	[Header("是否需要第一次延迟")]
	public bool FirstDelay;

	private bool FistActive = true;

	public void SetFirstActive(bool bFistActive)
	{
		FistActive = bFistActive;
	}

	public bool GetFirstActive()
	{
		return FistActive;
	}

	public void SetEventName(string _eventName)
	{
		eventName = _eventName;
	}

	public string GetEventName()
	{
		return eventName;
	}
}
