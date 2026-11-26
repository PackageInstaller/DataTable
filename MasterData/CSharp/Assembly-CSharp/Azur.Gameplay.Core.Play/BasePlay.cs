using System;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.WorldElapse;
using Cysharp.Text;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Core.Play;

public abstract class BasePlay
{
	public string describe;

	private string m_SampleKeyUpdate;

	private string m_SampleKeyWorldUpdate;

	private string m_SampleKeyAzurPlayUpdateItem;

	private NetMsgDispatcher m_NetDispatcher;

	private float m_LastUpdateTime;

	private float m_LastWorldUpdateTime;

	internal string AzurPlayUpdateItemSampleKey => m_SampleKeyAzurPlayUpdateItem ?? (m_SampleKeyAzurPlayUpdateItem = StringTool.Concat(describe, " AzurPlay Update Item"));

	internal virtual void Create()
	{
		m_NetDispatcher = NetMsgDispatcher.Get();
		m_LastUpdateTime = 0f;
		m_LastWorldUpdateTime = 0f;
		OnCreate();
		if (Application.isPlaying)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, OnWorldPause);
		}
	}

	internal virtual void Init()
	{
		OnInit();
	}

	public void Update()
	{
		float deltaTime = Time.time - m_LastUpdateTime;
		if (m_LastUpdateTime == 0f)
		{
			deltaTime = Time.deltaTime;
		}
		OnUpdate(deltaTime);
		m_LastUpdateTime = Time.time;
	}

	public void WorldUpdate()
	{
		float deltaTime = Time.time - m_LastWorldUpdateTime;
		if (m_LastWorldUpdateTime == 0f)
		{
			deltaTime = Time.deltaTime;
		}
		OnWorldUpdate(deltaTime);
		m_LastWorldUpdateTime = Time.time;
	}

	internal virtual void Dispose()
	{
		m_LastUpdateTime = 0f;
		m_LastWorldUpdateTime = 0f;
		m_SampleKeyUpdate = null;
		m_SampleKeyWorldUpdate = null;
		m_SampleKeyAzurPlayUpdateItem = null;
		OnDispose();
		m_NetDispatcher.Dispose();
		m_NetDispatcher = null;
		if (Application.isPlaying)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, OnWorldPause);
		}
	}

	public void ListenNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		m_NetDispatcher.Listen(protoId, callback);
	}

	public void CancelNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		m_NetDispatcher.Cancel(protoId, callback);
	}

	private void OnWorldPause(EWorldEvent id, VarList args)
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			m_LastWorldUpdateTime = 0f;
		}
	}

	protected abstract void OnCreate();

	protected virtual void OnInit()
	{
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnWorldUpdate(float deltaTime)
	{
	}

	protected abstract void OnDispose();

	protected void RegisterPreUpdate()
	{
		if (this is IAzurPlayPreUpdate azurPlayPreUpdate)
		{
			UpdateSource.AddIndependentPreUpdate(azurPlayPreUpdate.GetPreUpdateAction(), ZString.Concat(describe, ".PreUpdate"));
		}
	}

	protected void DeregisterPreUpdate()
	{
		if (this is IAzurPlayPreUpdate azurPlayPreUpdate)
		{
			UpdateSource.RemovePreUpdateEventHandler(azurPlayPreUpdate.GetPreUpdateAction());
		}
	}

	protected void RegisterLateUpdate()
	{
		if (this is IAzurPlayLateUpdate azurPlayLateUpdate)
		{
			UpdateSource.AddIndependentLateUpdate(azurPlayLateUpdate.GetLateUpdateAction(), ZString.Concat(describe, ".LateUpdate"));
		}
	}

	protected void DeregisterLateUpdate()
	{
		if (this is IAzurPlayLateUpdate azurPlayLateUpdate)
		{
			UpdateSource.RemoveIndependentLateUpdate(azurPlayLateUpdate.GetLateUpdateAction());
		}
	}
}
public class BasePlay<T> : BasePlay, IEventDispatcher<T> where T : Enum
{
	private EventAdapter<T> _eventAdapter;

	internal override void Create()
	{
		_eventAdapter = EventAdapter<T>.CreateInstance();
		base.Create();
	}

	internal override void Init()
	{
		base.Init();
	}

	internal override void Dispose()
	{
		_eventAdapter.Clear();
		_eventAdapter = null;
		base.Dispose();
	}

	protected override void OnCreate()
	{
	}

	protected override void OnInit()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Dispatch(T eventEnum, VarList args = null)
	{
		DispatchEvent(eventEnum, args);
	}

	public void RegisterEvent(T eventEnum, IEventDispatcher<T>.Listener listener)
	{
		_eventAdapter?.RegisterEvent(eventEnum, listener);
	}

	public void UnregisterEvent(T eventEnum, IEventDispatcher<T>.Listener listener)
	{
		_eventAdapter?.UnregisterEvent(eventEnum, listener);
	}

	public void ClearEvents()
	{
		_eventAdapter.ClearEvents();
	}

	public void DispatchEvent(T eventEnum, VarList args = null)
	{
		_eventAdapter?.DispatchEvent(eventEnum, args);
	}
}
