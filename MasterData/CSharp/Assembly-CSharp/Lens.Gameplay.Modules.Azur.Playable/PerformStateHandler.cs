using System;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class PerformStateHandler : IClass
{
	private PerformStateComponent m_Owner;

	private string m_PlayerName;

	private string m_StateName;

	private Action m_OnComplete;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public PerformStateComponent Owner => m_Owner;

	public WorldEntity Entity => Owner.BelongObject.entity;

	public virtual void OnReset()
	{
		m_Owner = null;
	}

	public void Bind(PerformStateComponent owner, string playerName)
	{
		m_Owner = owner;
		m_PlayerName = playerName;
	}

	public void Init(string stateName, Action onEnd)
	{
		m_StateName = stateName;
		m_OnComplete = onEnd;
	}

	public void Apply()
	{
		WorldEntity entity = Entity;
		if (entity == null)
		{
			MJLog.LogError("[PerformStateComponent] Apply Error  entity is null.", ELogModule.Playable);
			return;
		}
		IItemPlayer itemPlayer = entity.worldData.WorldItemContrl.GetItemPlayer(m_PlayerName);
		if (itemPlayer != null)
		{
			itemPlayer.StopAll();
			itemPlayer.Play(m_StateName);
		}
	}

	public string GetCurrentState()
	{
		WorldEntity entity = Entity;
		if (entity == null)
		{
			return string.Empty;
		}
		IItemPlayer itemPlayer = entity.worldData.WorldItemContrl.GetItemPlayer(m_PlayerName);
		if (itemPlayer == null)
		{
			return string.Empty;
		}
		return itemPlayer.GetCurrentState();
	}
}
