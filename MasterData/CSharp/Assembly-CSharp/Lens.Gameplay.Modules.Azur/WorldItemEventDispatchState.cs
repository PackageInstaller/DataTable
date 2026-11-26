using System;
using Azur.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemEventDispatchState : WorldItemPerformanceBase
{
	public EWorldUnitGroupEventType eventType;

	[HideInInspector]
	public string eventData = string.Empty;

	private void OnEventTypeChanged()
	{
	}
}
