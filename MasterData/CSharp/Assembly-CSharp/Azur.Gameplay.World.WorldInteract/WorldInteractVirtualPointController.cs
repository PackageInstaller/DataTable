using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

internal sealed class WorldInteractVirtualPointController : IWorldInteractOwner
{
	private readonly Dictionary<int, WorldInteractVirtualPoint> m_VirtualPoints = new Dictionary<int, WorldInteractVirtualPoint>();

	private Action<WorldInteractObject> m_AddWorldInteract;

	private Func<int, WorldInteractObject> m_GetWorldInteract;

	public void Bind(Action<WorldInteractObject> addWorldInteract, Func<int, WorldInteractObject> getWorldInteract)
	{
		m_AddWorldInteract = addWorldInteract;
		m_GetWorldInteract = getWorldInteract;
	}

	public void Clear()
	{
		foreach (WorldInteractVirtualPoint value in m_VirtualPoints.Values)
		{
			WorldInteractFactory.ReleaseVirtualPoint(value);
		}
		m_VirtualPoints.Clear();
	}

	public WorldInteractObject AddVirtualPointWorldInteract(Vector3 worldPosition, int configId, string param = null, CommonArgs customData = null)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(configId);
		if (null == data)
		{
			return null;
		}
		WorldInteractVirtualPoint vp = WorldInteractFactory.CreateVirtualPoint(worldPosition, customData);
		WorldInteractObject worldInteractObject = AddVirtualPointWorldInteract(vp, configId, param);
		if (worldInteractObject == null)
		{
			WorldInteractFactory.ReleaseVirtualPoint(vp);
			return null;
		}
		return worldInteractObject;
	}

	public WorldInteractObject AddVirtualPointWorldInteract(WorldInteractVirtualPoint vp, int configId, string param = null, bool checkConflict = true)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(configId);
		if (null == data)
		{
			return null;
		}
		if (param == null)
		{
			param = string.Empty;
		}
		WorldInteractObject worldInteractObject = WorldInteractFactory.CreateWorldInteract(vp.ComponentSID, data, vp, param);
		if (worldInteractObject == null)
		{
			return null;
		}
		worldInteractObject.BindOwner(this);
		vp.AddInteractSID(worldInteractObject.GetSID());
		if (!m_VirtualPoints.ContainsKey(worldInteractObject.GetSID()))
		{
			m_VirtualPoints.Add(worldInteractObject.GetSID(), vp);
		}
		m_AddWorldInteract(worldInteractObject);
		return worldInteractObject;
	}

	public void RemoveVirtualPointWorldInteract(int sId)
	{
		if (m_VirtualPoints.TryGetValue(sId, out var value))
		{
			RemoveInteractBySId(value, sId);
		}
	}

	public void ModifyVirtualPointPosition(int sId, Vector3 worldPosition)
	{
		if (m_VirtualPoints.TryGetValue(sId, out var value))
		{
			value.ModifyPosition(worldPosition);
			WorldInteractObject worldInteractObject = m_GetWorldInteract(sId);
			worldInteractObject?.UpdateCheckRange(worldInteractObject.GetData().Range);
		}
	}

	public void RemoveInteractBySId(IClass host, int sId)
	{
		if (host is WorldInteractVirtualPoint worldInteractVirtualPoint)
		{
			worldInteractVirtualPoint.RemoveInteractBySId(sId);
		}
	}

	public void RemoveInteractByConfigId(IClass host, int configId)
	{
		if (host is WorldInteractVirtualPoint worldInteractVirtualPoint)
		{
			worldInteractVirtualPoint.RemoveInteractByConfigId(configId);
		}
	}

	public void TryRemoveWorldInteractComponent(IClass host)
	{
		if (host is WorldInteractVirtualPoint worldInteractVirtualPoint)
		{
			worldInteractVirtualPoint.RemoveInteractByConfigId(-1);
		}
	}

	public void OnWorldInteractRemoved(int sid)
	{
		if (m_VirtualPoints.Remove(sid, out var value))
		{
			value.ClearInteractSID(sid);
		}
	}
}
