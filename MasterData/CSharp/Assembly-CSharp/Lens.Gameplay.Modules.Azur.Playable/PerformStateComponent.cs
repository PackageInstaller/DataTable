using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class PerformStateComponent : BaseObjectComponent
{
	private Dictionary<string, PerformStateHandler> m_HandlerDict = new Dictionary<string, PerformStateHandler>();

	protected override void OnEntityCreated(PlayableObject playableObject)
	{
		foreach (PerformStateHandler value in m_HandlerDict.Values)
		{
			value.Apply();
		}
	}

	public void ChangePerformState(string playerName, string performState, Action onComplete = null)
	{
		_ = BelongObject.entity;
		if (!m_HandlerDict.TryGetValue(playerName, out var value))
		{
			value = ClassManager.Get<PerformStateHandler>();
			value.Bind(this, playerName);
			m_HandlerDict.Add(playerName, value);
		}
		value.Init(performState, onComplete);
		if (BelongObject.entity != null)
		{
			value.Apply();
		}
	}

	public string GetCurrentPerformState(string playerName)
	{
		if (!m_HandlerDict.TryGetValue(playerName, out var value))
		{
			value = ClassManager.Get<PerformStateHandler>();
			value.Bind(this, playerName);
			m_HandlerDict.Add(playerName, value);
		}
		return value.GetCurrentState();
	}
}
