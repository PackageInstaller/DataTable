using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.World.Service;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.ProtoID;

public abstract class BaseService : IService
{
	protected EntityService m_DataService;

	private Action<CSProtoIDType, OnNetMsgCallback> m_NetMsgRegister;

	private Dictionary<CSProtoIDType, OnNetMsgCallback> m_Listeners;

	protected void AddNetListener(CSProtoIDType protoId, OnNetMsgCallback call)
	{
		if (m_NetMsgRegister != null)
		{
			m_NetMsgRegister(protoId, call);
			return;
		}
		if (m_Listeners == null)
		{
			m_Listeners = new Dictionary<CSProtoIDType, OnNetMsgCallback>();
		}
		m_Listeners.set_Item(protoId, call);
		NetManager.AddListener(protoId, call);
	}

	public void CorrelateWithAzurWorld()
	{
		m_DataService = AzurWorld.service.entity;
		m_NetMsgRegister = AzurWorld.service.NetRegister;
	}

	public void DisCorrelateWithAzurWorld()
	{
		m_DataService = null;
		m_Listeners = null;
	}

	public virtual void InitService()
	{
	}

	public virtual void Dispose()
	{
		if (m_Listeners == null)
		{
			return;
		}
		foreach (KeyValuePair<CSProtoIDType, OnNetMsgCallback> listener in m_Listeners)
		{
			NetManager.RemoveListener(listener.Key, listener.Value);
		}
		m_Listeners.Clear();
	}

	protected static AliveEntity GetAliveEntityByUUID(ulong uuid)
	{
		return EntityManager.GetAliveEntityByUUIDFast(uuid)?.GetEntity<AliveEntity>();
	}

	public virtual void OnOnlineModeChange()
	{
	}
}
