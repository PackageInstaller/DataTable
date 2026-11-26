using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemBehaviorBase : MonoBehaviour, IItemCtrl, IItemPlayer
{
	[SerializeField]
	protected string m_PlayerName;

	public virtual void Reset()
	{
	}

	public virtual void Init()
	{
	}

	public virtual void Pause()
	{
	}

	public virtual void Resume()
	{
	}

	public virtual void Play(string stateName)
	{
	}

	public virtual void Stop(string stateName)
	{
	}

	public virtual void StopAll()
	{
	}

	public virtual bool HasState(string stateName)
	{
		return false;
	}

	public virtual string GetCurrentState()
	{
		return string.Empty;
	}

	public virtual void SetSpeed(float speed)
	{
	}

	public virtual void SetTimeByRatio(string stateName, float ratio)
	{
	}

	public void RegisterItemPlayerEvent(string stateName, EWorldItemPlayerEventType eventType, IEventDispatcher<EWorldItemPlayerEventType>.Listener callback)
	{
	}

	public void UnRegisterItemPlayerEvent(string stateName, EWorldItemPlayerEventType eventType, IEventDispatcher<EWorldItemPlayerEventType>.Listener callback)
	{
	}

	public void ClearItemPlayerEvent(string stateName)
	{
	}

	public string GetPlayerName()
	{
		return m_PlayerName;
	}

	public virtual IEnumerable<string> GetAllStateName()
	{
		yield return null;
	}
}
