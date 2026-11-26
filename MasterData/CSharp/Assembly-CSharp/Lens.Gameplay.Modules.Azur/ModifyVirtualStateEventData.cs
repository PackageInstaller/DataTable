using System;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class ModifyVirtualStateEventData : EventDispatchDataBase
{
	public string stateName = string.Empty;

	public string controllerName = "1";

	public override string ToEventData()
	{
		return stateName + ":" + controllerName;
	}

	public override void FromEventData(string eventData)
	{
		if (!string.IsNullOrEmpty(eventData))
		{
			string[] array = eventData.Split(":");
			stateName = array[0];
			controllerName = ((array.Length >= 2) ? array[1] : "1");
		}
	}
}
