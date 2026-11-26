using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.World.PerformAction;

public class BasePerformAction : IClass
{
	protected float m_PassTime;

	protected WorldEntity m_WorldEntity;

	protected Action<int, bool> m_EndCall;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int ID { get; set; }

	public int EntityId { get; set; }

	public virtual bool UseRootMotion => false;

	public virtual bool NeedHideHud => false;

	public bool IsInited { get; private set; }

	public bool IsEnd { get; private set; }

	public bool IsRunning { get; private set; }

	public virtual void OnReset()
	{
		Stop();
		DoEndCall(success: false);
		m_WorldEntity = null;
		IsEnd = false;
		IsRunning = false;
		IsInited = false;
		m_PassTime = 0f;
	}

	public void Init(WorldEntity owner)
	{
		m_WorldEntity = owner;
		IsInited = true;
		OnInit();
	}

	public void SetEndCall(Action<int, bool> endCall)
	{
		m_EndCall = endCall;
	}

	public void Start()
	{
		m_PassTime = 0f;
		IsRunning = true;
		OnStart();
	}

	public void Update(float deltaTime)
	{
		if (IsRunning && !IsEnd)
		{
			m_PassTime += deltaTime;
			OnUpdate(deltaTime);
		}
	}

	public void Stop()
	{
		End(success: false);
	}

	public void End(bool success = true)
	{
		if (IsRunning && !IsEnd)
		{
			IsEnd = true;
			OnEnd(success);
			DoEndCall(success);
		}
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnEnd(bool success = true)
	{
	}

	protected void DoEndCall(bool success)
	{
		if (m_EndCall != null)
		{
			Action<int, bool> endCall = m_EndCall;
			m_EndCall = null;
			if (m_WorldEntity != null)
			{
				endCall?.Invoke(m_WorldEntity.data.entityId, success);
			}
		}
	}
}
