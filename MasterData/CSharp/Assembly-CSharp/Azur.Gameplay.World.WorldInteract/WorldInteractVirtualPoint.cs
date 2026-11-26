using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldInteractVirtualPoint : IClass
{
	private Vector3 m_WorldPosition;

	private CommonArgs m_CustomData;

	private int m_WorldInteractId;

	private int m_ComponentSID;

	public CommonArgs CustomData => m_CustomData;

	public Vector3 WorldPosition
	{
		get
		{
			return m_WorldPosition;
		}
		private set
		{
			m_WorldPosition = value;
		}
	}

	public int WorldInteractId
	{
		get
		{
			return m_WorldInteractId;
		}
		private set
		{
			m_WorldInteractId = value;
		}
	}

	public int ComponentSID
	{
		get
		{
			return m_ComponentSID;
		}
		private set
		{
			m_ComponentSID = value;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		m_WorldPosition = default;
		m_ComponentSID = 0;
		m_WorldInteractId = 0;
		if (m_CustomData != null)
		{
			m_CustomData.Free();
			m_CustomData = null;
		}
	}

	public void AddInteractSID(int sid)
	{
		m_WorldInteractId = sid;
	}

	internal void ClearInteractSID(int sid)
	{
		if (m_WorldInteractId == sid)
		{
			m_WorldInteractId = 0;
		}
	}

	public void RemoveInteractBySId(int sId)
	{
		if (m_WorldInteractId == sId)
		{
			AzurWorld.InteractMgr.RemoveWorldInteract(sId);
		}
	}

	public void RemoveInteractByConfigId(int configId)
	{
		WorldInteractObject worldInteract = AzurWorld.InteractMgr.GetWorldInteract(m_WorldInteractId);
		if (m_WorldInteractId > 0 && (configId == -1 || (worldInteract != null && worldInteract.GetConfigId() == configId)))
		{
			AzurWorld.InteractMgr.RemoveWorldInteract(m_WorldInteractId);
		}
	}

	public void Init(Vector3 worldPosition, CommonArgs customData)
	{
		m_WorldPosition = worldPosition;
		m_ComponentSID = WorldInteractFactory.GetComponentID();
		m_CustomData = customData;
	}

	public void ModifyPosition(Vector3 worldPosition)
	{
		m_WorldPosition = worldPosition;
	}
}
