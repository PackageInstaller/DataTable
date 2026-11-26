using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldInteractComponentLogic : IClass, IWorldInteractOwner
{
	private HashSet<int> m_WorldInteractIds;

	private int m_SID;

	private bool m_Visible = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetSID(int sId)
	{
		m_SID = sId;
		if (m_WorldInteractIds == null)
		{
			m_WorldInteractIds = new HashSet<int>();
		}
	}

	private bool IsConflict(TDWorldInteract td)
	{
		foreach (int worldInteractId in m_WorldInteractIds)
		{
			if (AzurWorld.InteractMgr.GetWorldInteract(worldInteractId)?.GetConfigId() == td.id)
			{
				return true;
			}
		}
		return false;
	}

	public WorldInteractObject RegisterWorldInteract(TDWorldInteract td, IClass host, string param, bool checkConflict = false)
	{
		if (checkConflict && IsConflict(td))
		{
			return null;
		}
		WorldInteractObject worldInteractObject = WorldInteractFactory.CreateWorldInteract(m_SID, td, host, param);
		InnerAddWorldInteract(worldInteractObject);
		return worldInteractObject;
	}

	public WorldInteractObject RegisterWorldInteract(TDWorldInteract td, EntityHandle handle, string param, bool checkConflict = false)
	{
		if (checkConflict && IsConflict(td))
		{
			return null;
		}
		WorldInteractObject worldInteractObject = WorldInteractFactory.CreateWorldInteract(m_SID, td, handle, param);
		InnerAddWorldInteract(worldInteractObject);
		return worldInteractObject;
	}

	public WorldInteractObject RegisterMonoWorldInteract(Transform transform, TDWorldInteract td, IClass host, string param, bool checkConflict = false)
	{
		if (checkConflict && IsConflict(td))
		{
			return null;
		}
		WorldInteractObject worldInteractObject = WorldInteractFactory.CreateWorldInteractMono(m_SID, td, transform.gameObject, host, param);
		worldInteractObject.UpdateCheckRange(td.interactRange, transform);
		InnerAddWorldInteract(worldInteractObject);
		return worldInteractObject;
	}

	public WorldInteractObject RegisterMonoWorldInteract(Transform transform, TDWorldInteract td, EntityHandle handle, string param, bool checkConflict = false)
	{
		if (checkConflict && IsConflict(td))
		{
			return null;
		}
		WorldInteractObject worldInteractObject = WorldInteractFactory.CreateWorldInteractMono(m_SID, td, transform.gameObject, handle, param);
		worldInteractObject.UpdateCheckRange(td.interactRange, transform);
		InnerAddWorldInteract(worldInteractObject);
		return worldInteractObject;
	}

	private void InnerAddWorldInteract(WorldInteractObject interact)
	{
		int sID = interact.GetSID();
		interact.BindOwner(this);
		m_WorldInteractIds.Add(sID);
		AzurWorld.InteractMgr.AddWorldInteract(interact);
		AzurWorld.InteractMgr.SetWorldInteractEnabled(sID, m_Visible);
	}

	public void SetWorldInteractsActive(bool active)
	{
		foreach (int worldInteractId in m_WorldInteractIds)
		{
			AzurWorld.InteractMgr.SetWorldInteractActive(worldInteractId, active);
		}
	}

	public void SetWorldInteractsVisible(bool visible)
	{
		m_Visible = visible;
		foreach (int worldInteractId in m_WorldInteractIds)
		{
			AzurWorld.InteractMgr.SetWorldInteractEnabled(worldInteractId, visible);
		}
	}

	public int GetInteractSidWithConfigId(int configId)
	{
		foreach (int worldInteractId in m_WorldInteractIds)
		{
			WorldInteractObject worldInteract = AzurWorld.InteractMgr.GetWorldInteract(worldInteractId);
			if (worldInteract != null && worldInteract.GetConfigId() == configId)
			{
				return worldInteractId;
			}
		}
		return 0;
	}

	public void RemoveInteractByConfigId(int configId)
	{
		int num = 0;
		foreach (int worldInteractId in m_WorldInteractIds)
		{
			WorldInteractObject worldInteract = AzurWorld.InteractMgr.GetWorldInteract(worldInteractId);
			if (worldInteract != null && worldInteract.GetConfigId() == configId)
			{
				AzurWorld.InteractMgr.RemoveWorldInteract(worldInteractId);
				num = worldInteractId;
				break;
			}
		}
		if (num != 0)
		{
			m_WorldInteractIds.Remove(num);
		}
	}

	public void RemoveAllInteractByConfigId(int configId)
	{
		if (m_WorldInteractIds == null || m_WorldInteractIds.Count == 0)
		{
			return;
		}
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			foreach (int worldInteractId in m_WorldInteractIds)
			{
				WorldInteractObject worldInteract = AzurWorld.InteractMgr.GetWorldInteract(worldInteractId);
				if (worldInteract != null && worldInteract.GetConfigId() == configId)
				{
					value.Add(worldInteractId);
				}
			}
			if (value.Count != 0)
			{
				for (int i = 0; i < value.Count; i++)
				{
					int sId = value.get_Item(i);
					RemoveInteractBySId(sId);
				}
			}
		}
	}

	public void RemoveInteractBySId(int sId)
	{
		int num = 0;
		if (m_WorldInteractIds.Contains(sId))
		{
			AzurWorld.InteractMgr.RemoveWorldInteract(sId);
			num = sId;
		}
		if (num != 0)
		{
			m_WorldInteractIds.Remove(num);
		}
	}

	public void ClearInteract()
	{
		m_WorldInteractIds.Clear();
	}

	public void UnregisterWorldInteract(int sId)
	{
		if (m_WorldInteractIds.Remove(sId))
		{
			AzurWorld.InteractMgr.RemoveWorldInteract(sId);
		}
	}

	public void UnregisterWorldInteracts()
	{
		if (m_WorldInteractIds == null || m_WorldInteractIds.Count == 0)
		{
			return;
		}
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			value.AddRange(m_WorldInteractIds);
			m_WorldInteractIds.Clear();
			foreach (int item in value)
			{
				AzurWorld.InteractMgr.RemoveWorldInteract(item);
			}
		}
	}

	public void OnWorldInteractRemoved(int sid)
	{
		m_WorldInteractIds?.Remove(sid);
	}

	public void OnReset()
	{
		m_WorldInteractIds = null;
		m_SID = 0;
		m_Visible = true;
	}
}
