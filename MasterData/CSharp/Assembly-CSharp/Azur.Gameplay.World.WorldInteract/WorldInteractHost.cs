using System;
using Azur.Gameplay.Flows;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldInteractHost : IClass, IWorldInteractHost
{
	protected EHostType m_HostType;

	protected EntityHandle m_EntityHandle;

	protected HostHandle m_HostHandle;

	protected GameObject m_Go;

	protected Func<bool> m_CheckValidFunc;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		m_HostType = EHostType.None;
		m_EntityHandle = null;
		m_HostHandle = null;
		m_Go = null;
		m_CheckValidFunc = null;
	}

	public void Init(IClass host)
	{
		if (m_HostHandle == null)
		{
			m_HostHandle = new HostHandle();
		}
		if (host is WorldInteractVirtualPoint realHost)
		{
			m_HostHandle.realHost = realHost;
			m_HostType = EHostType.VirtualPoint;
		}
		else
		{
			m_HostType = EHostType.None;
		}
	}

	public void Init(EntityHandle handle)
	{
		if (handle.GetEntity<WorldEntity>() != null)
		{
			m_HostType = EHostType.WorldEntity;
			m_EntityHandle = handle;
		}
	}

	public void Init(GameObject go, IClass host = null)
	{
		m_HostType = EHostType.GameObject;
		m_Go = go;
		if (host != null)
		{
			Init(host);
		}
	}

	public void Init(GameObject go, EntityHandle handle = null)
	{
		m_HostType = EHostType.GameObject;
		m_Go = go;
		if (handle != null)
		{
			Init(handle);
		}
	}

	public void SetCheckValidFunc(Func<bool> checkValidFunc)
	{
		m_CheckValidFunc = checkValidFunc;
	}

	public Vector3 GetWorldPosition()
	{
		switch (m_HostType)
		{
		case EHostType.WorldEntity:
		{
			WorldEntity worldEntity = GetWorldEntity();
			if (worldEntity != null && worldEntity.IsValid())
			{
				return worldEntity.data.GetPosition();
			}
			break;
		}
		case EHostType.GameObject:
			if (m_Go != null)
			{
				return m_Go.transform.position;
			}
			break;
		case EHostType.VirtualPoint:
		{
			WorldInteractVirtualPoint virtualPoint = GetVirtualPoint();
			if (virtualPoint != null)
			{
				return virtualPoint.WorldPosition;
			}
			break;
		}
		}
		return Vector3.zero;
	}

	public EHostType GetHostType()
	{
		return m_HostType;
	}

	public bool IsHostValid()
	{
		if (!IsCustomValid())
		{
			return false;
		}
		if (GameFlow.CurRunningFlow == EFlowType.SameSceneTransfer)
		{
			return false;
		}
		switch (m_HostType)
		{
		case EHostType.WorldEntity:
		{
			WorldEntity worldEntity2 = GetWorldEntity();
			if (worldEntity2 == null || !worldEntity2.IsValid())
			{
				return false;
			}
			return worldEntity2.data.active;
		}
		case EHostType.GameObject:
		{
			WorldEntity worldEntity = GetWorldEntity();
			if (worldEntity != null)
			{
				if (!worldEntity.IsValid())
				{
					return false;
				}
				return worldEntity.data.active;
			}
			return m_Go.activeSelf;
		}
		default:
			return true;
		}
	}

	public string GetHostName()
	{
		WorldEntity worldEntity = GetWorldEntity();
		if (worldEntity != null && worldEntity.IsValid())
		{
			RelativeTransform transform = worldEntity.data.transform;
			if (transform != null && (bool)transform.gameObject)
			{
				return transform.gameObject.name;
			}
		}
		if (m_Go != null)
		{
			return m_Go.name;
		}
		WorldInteractVirtualPoint virtualPoint = GetVirtualPoint();
		if (virtualPoint != null)
		{
			return $"虚拟点 {virtualPoint.WorldPosition}";
		}
		return string.Empty;
	}

	public WorldEntity GetWorldEntity()
	{
		return m_EntityHandle?.GetEntity<WorldEntity>();
	}

	public EntityHandle GetEntityHandle()
	{
		return m_EntityHandle;
	}

	public WorldInteractVirtualPoint GetVirtualPoint()
	{
		return m_HostHandle?.GetRealHost() as WorldInteractVirtualPoint;
	}

	protected virtual bool IsCustomValid()
	{
		if (m_CheckValidFunc != null)
		{
			return m_CheckValidFunc();
		}
		return true;
	}
}
