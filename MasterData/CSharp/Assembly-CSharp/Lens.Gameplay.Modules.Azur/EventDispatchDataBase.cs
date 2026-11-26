using System;
using System.Collections.Generic;
using Azur.Gameplay.World;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public abstract class EventDispatchDataBase
{
	private static readonly Dictionary<EWorldUnitGroupEventType, Type> s_TypeMap = new Dictionary<EWorldUnitGroupEventType, Type> { 
	{
		EWorldUnitGroupEventType.ModifyVirtualStateEvent,
		typeof(ModifyVirtualStateEventData)
	} };

	public static EventDispatchDataBase Create(EWorldUnitGroupEventType eventType)
	{
		if (s_TypeMap.TryGetValue(eventType, out var value))
		{
			return (EventDispatchDataBase)Activator.CreateInstance(value);
		}
		return null;
	}

	public abstract string ToEventData();

	public abstract void FromEventData(string eventData);
}
