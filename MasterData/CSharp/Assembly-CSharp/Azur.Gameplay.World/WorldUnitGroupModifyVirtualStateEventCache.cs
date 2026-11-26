using System;
using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World;

public class WorldUnitGroupModifyVirtualStateEventCache : IWorldUnitGroupEventCache, IClass
{
	private readonly Dictionary<string, string> m_EventDataByControllerName = new Dictionary<string, string>(StringComparer.Ordinal);

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void AddEvent(string eventData)
	{
		if (EventDispatchDataBase.Create(EWorldUnitGroupEventType.ModifyVirtualStateEvent) is ModifyVirtualStateEventData modifyVirtualStateEventData)
		{
			modifyVirtualStateEventData.FromEventData(eventData);
			string key = (string.IsNullOrEmpty(modifyVirtualStateEventData.controllerName) ? "1" : modifyVirtualStateEventData.controllerName);
			m_EventDataByControllerName.set_Item(key, eventData);
		}
	}

	public bool ApplyEvent(WorldUnitEventGroupComponent component)
	{
		if (component == null)
		{
			return false;
		}
		foreach (string value in m_EventDataByControllerName.Values)
		{
			component.TriggerEvent(EWorldUnitGroupEventType.ModifyVirtualStateEvent, value);
		}
		return true;
	}

	public void Clear()
	{
		m_EventDataByControllerName.Clear();
	}

	public void OnReset()
	{
		Clear();
	}
}
